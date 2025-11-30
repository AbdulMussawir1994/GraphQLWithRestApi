using System.ComponentModel.DataAnnotations;

namespace GraphAndRestApi.Models;

public class Book
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    public int Pages { get; set; }
    public DateTime? PublishedOn { get; set; }

    public int AuthorId { get; set; }
    public Author? Author { get; set; }

    public int CategoryId { get; set; }
    public Category? Category { get; set; }
}

public class Author
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public List<Book> Books { get; set; } = new();
}

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public List<Book> Books { get; set; } = new();
}



public class BookDto
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    public int AuthorId { get; set; }
    public int CategoryId { get; set; }
    public int Pages { get; set; }
    public DateTime? PublishedOn { get; set; }
}

