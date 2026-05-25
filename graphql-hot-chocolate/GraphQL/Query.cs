using GraphqlApi.Data; using GraphqlApi.Models; using HotChocolate.Data;
namespace GraphqlApi.GraphQL;
public class Query
{
    [UseDbContext(typeof(AppDbContext))] [UseProjection] [UseFiltering] [UseSorting]
    public IQueryable<Book> GetBooks([ScopedService] AppDbContext db) => db.Books;
    [UseDbContext(typeof(AppDbContext))]
    public async Task<Book?> GetBook(int id, [ScopedService] AppDbContext db) => await db.Books.FindAsync(id);
}
public class Mutation
{
    public async Task<Book> AddBook(string title, string author, int year, decimal price, [ScopedService] AppDbContext db)
    {
        var book = new Book { Title = title, Author = author, Year = year, Price = price };
        db.Books.Add(book); await db.SaveChangesAsync(); return book;
    }
}
