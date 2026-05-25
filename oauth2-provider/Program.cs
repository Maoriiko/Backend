using System.IdentityModel.Tokens.Jwt; using System.Security.Claims; using System.Security.Cryptography; using System.Text; using Microsoft.IdentityModel.Tokens; using OAuth2Provider.Models;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer(); builder.Services.AddSwaggerGen();
var app = builder.Build();
app.UseSwagger(); app.UseSwaggerUI();

var clients = new List<OAuthClient> { new() { ClientId = "demo-client", ClientSecret = "secret", Name = "Demo App", RedirectUris = "http://localhost:3000/callback" } };
var authCodes = new List<AuthCode>();
var revokedTokens = new HashSet<string>();
var jwtKey = "supersecretkey-change-in-production-32c";

// Discovery endpoint (OpenID Connect)
app.MapGet("/.well-known/openid-configuration", (HttpContext ctx) => Results.Ok(new
{
    issuer = $"{ctx.Request.Scheme}://{ctx.Request.Host}",
    authorization_endpoint = $"{ctx.Request.Scheme}://{ctx.Request.Host}/oauth/authorize",
    token_endpoint = $"{ctx.Request.Scheme}://{ctx.Request.Host}/oauth/token",
    jwks_uri = $"{ctx.Request.Scheme}://{ctx.Request.Host}/.well-known/jwks",
    response_types_supported = new[] { "code" },
    grant_types_supported = new[] { "authorization_code", "refresh_token" },
    code_challenge_methods_supported = new[] { "S256" }
}));

// Authorization endpoint
app.MapGet("/oauth/authorize", (string client_id, string redirect_uri, string response_type, string scope, string state, string? code_challenge, string? code_challenge_method) =>
{
    var client = clients.FirstOrDefault(c => c.ClientId == client_id);
    if (client is null || !client.RedirectUris.Contains(redirect_uri)) return Results.BadRequest("Invalid client or redirect URI");
    var code = new AuthCode { Code = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)), ClientId = client_id, UserId = "user-1", Scope = scope, CodeChallenge = code_challenge ?? "" };
    authCodes.Add(code);
    return Results.Redirect($"{redirect_uri}?code={Uri.EscapeDataString(code.Code)}&state={state}");
});

// Token endpoint
app.MapPost("/oauth/token", async (HttpContext ctx) =>
{
    var form = await ctx.Request.ReadFormAsync();
    var grantType = form["grant_type"].ToString();
    var clientId = form["client_id"].ToString();
    var clientSecret = form["client_secret"].ToString();
    var client = clients.FirstOrDefault(c => c.ClientId == clientId && c.ClientSecret == clientSecret);
    if (client is null) return Results.Unauthorized();
    if (grantType == "authorization_code")
    {
        var code = form["code"].ToString();
        var authCode = authCodes.FirstOrDefault(c => c.Code == code && c.ClientId == clientId && c.ExpiresAt > DateTime.UtcNow);
        if (authCode is null) return Results.BadRequest(new { error = "invalid_grant" });
        authCodes.Remove(authCode);
        var (access, refresh) = GenerateTokens(authCode.UserId, authCode.Scope, jwtKey);
        return Results.Ok(new { access_token = access, refresh_token = refresh, token_type = "Bearer", expires_in = 3600, scope = authCode.Scope });
    }
    return Results.BadRequest(new { error = "unsupported_grant_type" });
});

static (string Access, string Refresh) GenerateTokens(string userId, string scope, string key)
{
    var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
    var creds = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
    var claims = new[] { new Claim(JwtRegisteredClaimNames.Sub, userId), new Claim("scope", scope), new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()) };
    var token = new JwtSecurityToken(claims: claims, expires: DateTime.UtcNow.AddHours(1), signingCredentials: creds);
    var access = new JwtSecurityTokenHandler().WriteToken(token);
    var refresh = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
    return (access, refresh);
}

app.Run();
