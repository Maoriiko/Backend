namespace GraphqlApi.Models;
public class Book { public int Id { get; set; } public string Title { get; set; } = string.Empty; public string Author { get; set; } = string.Empty; public int Year { get; set; } public decimal Price { get; set; } }
public class Review { public int Id { get; set; } public int BookId { get; set; } public string Content { get; set; } = string.Empty; public int Rating { get; set; } public Book Book { get; set; } = null!; }
