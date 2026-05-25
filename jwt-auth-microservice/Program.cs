using BCrypt.Net;
using JwtAuthService.Data;
using JwtAuthService.Models;
using JwtAuthService.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlite("Data Source=auth.db"));
builder.Services.AddScoped<TokenService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var jwtKey = builder.Configuration["Jwt:Key"]!;
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o => o.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
    });
builder.Services.AddAuthorization();

var app = builder.Build();
app.UseSwagger(); app.UseSwaggerUI();
app.UseAuthentication(); app.UseAuthorization();

using (var scope = app.Services.CreateScope())
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreated();

app.MapPost("/auth/register", async (RegisterRequest req, AppDbContext db) =>
{
    if (await db.Users.AnyAsync(u => u.Email == req.Email))
        return Results.Conflict("Email already registered.");
    var user = new User { Email = req.Email, PasswordHash = BCrypt.HashPassword(req.Password), Role = req.Role };
    db.Users.Add(user);
    await db.SaveChangesAsync();
    return Results.Created($"/auth/users/{user.Id}", new { user.Id, user.Email, user.Role });
});

app.MapPost("/auth/login", async (LoginRequest req, AppDbContext db, TokenService svc) =>
{
    var user = await db.Users.FirstOrDefaultAsync(u => u.Email == req.Email);
    if (user is null || !BCrypt.Verify(req.Password, user.PasswordHash))
        return Results.Unauthorized();
    user.RefreshToken = svc.GenerateRefreshToken();
    user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
    await db.SaveChangesAsync();
    return Results.Ok(new TokenResponse(svc.GenerateAccessToken(user), user.RefreshToken, user.RefreshTokenExpiry.Value));
});

app.MapPost("/auth/refresh", async (RefreshRequest req, AppDbContext db, TokenService svc) =>
{
    var user = await db.Users.FirstOrDefaultAsync(u => u.RefreshToken == req.RefreshToken);
    if (user is null || user.RefreshTokenExpiry < DateTime.UtcNow) return Results.Unauthorized();
    user.RefreshToken = svc.GenerateRefreshToken();
    user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
    await db.SaveChangesAsync();
    return Results.Ok(new TokenResponse(svc.GenerateAccessToken(user), user.RefreshToken, user.RefreshTokenExpiry.Value));
});

app.MapPost("/auth/revoke", async (RefreshRequest req, AppDbContext db) =>
{
    var user = await db.Users.FirstOrDefaultAsync(u => u.RefreshToken == req.RefreshToken);
    if (user is null) return Results.NotFound();
    user.RefreshToken = null; user.RefreshTokenExpiry = null;
    await db.SaveChangesAsync();
    return Results.NoContent();
}).RequireAuthorization();

app.MapGet("/auth/me", (ClaimsPrincipal user) =>
    Results.Ok(new { Id = user.FindFirst(ClaimTypes.NameIdentifier)?.Value, Email = user.FindFirst(ClaimTypes.Email)?.Value, Role = user.FindFirst(ClaimTypes.Role)?.Value })
).RequireAuthorization();

app.Run();
