using GraphqlApi.Data; using GraphqlApi.GraphQL; using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlite("Data Source=books.db"), ServiceLifetime.Scoped);
builder.Services.AddGraphQLServer().AddQueryType<Query>().AddMutationType<Mutation>().AddProjections().AddFiltering().AddSorting();
var app = builder.Build();
using (var s = app.Services.CreateScope()) s.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreated();
app.MapGraphQL();
app.Run();
