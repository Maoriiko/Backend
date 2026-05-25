using Microsoft.EntityFrameworkCore;
using FluentValidation;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Demo API", Version = "v1" });
    c.SwaggerDoc("v2", new() { Title = "Demo API", Version = "v2" });
});
builder.Services.AddProblemDetails();
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
    c.SwaggerEndpoint("/swagger/v2/swagger.json", "v2");
});
app.UseExceptionHandler();
app.UseStatusCodePages();

var todos = new List<TodoItem>();
var nextId = 1;

// V1 endpoints
var v1 = app.MapGroup("/v1/todos").WithTags("Todos v1");
v1.MapGet("/", () => todos).WithSummary("List all todos");
v1.MapGet("/{id}", (int id) => todos.Find(t => t.Id == id) is { } todo ? Results.Ok(todo) : Results.NotFound());
v1.MapPost("/", (CreateTodoRequest req, IValidator<CreateTodoRequest> validator) =>
{
    var result = validator.Validate(req);
    if (!result.IsValid) return Results.ValidationProblem(result.ToDictionary());
    var todo = new TodoItem(nextId++, req.Title, req.Description, false, DateTime.UtcNow);
    todos.Add(todo);
    return Results.Created($"/v1/todos/{todo.Id}", todo);
}).WithSummary("Create a new todo").Produces<TodoItem>(201).ProducesValidationProblem();

v1.MapPut("/{id}", (int id, CreateTodoRequest req) =>
{
    var todo = todos.Find(t => t.Id == id);
    if (todo is null) return Results.NotFound();
    todos[todos.IndexOf(todo)] = todo with { Title = req.Title, Description = req.Description };
    return Results.Ok(todos.Find(t => t.Id == id));
});
v1.MapDelete("/{id}", (int id) =>
{
    var todo = todos.Find(t => t.Id == id);
    if (todo is null) return Results.NotFound();
    todos.Remove(todo);
    return Results.NoContent();
});

// V2 adds completion
var v2 = app.MapGroup("/v2/todos").WithTags("Todos v2");
v2.MapGet("/", (bool? completed) =>
    completed.HasValue ? todos.Where(t => t.Completed == completed) : todos.AsEnumerable());
v2.MapPatch("/{id}/complete", (int id) =>
{
    var todo = todos.Find(t => t.Id == id);
    if (todo is null) return Results.NotFound();
    todos[todos.IndexOf(todo)] = todo with { Completed = true };
    return Results.NoContent();
});

app.Run();

public record TodoItem(int Id, string Title, string? Description, bool Completed, DateTime CreatedAt);
public record CreateTodoRequest(string Title, string? Description);

public class TodoValidator : AbstractValidator<CreateTodoRequest>
{
    public TodoValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
    }
}
