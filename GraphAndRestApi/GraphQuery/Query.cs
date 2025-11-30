using GraphAndRestApi.DataDbContext;
using GraphAndRestApi.Models;

namespace GraphAndRestApi.GraphQuery;

public class Query
{
    // Example: query books { books { id title author } }
    public IQueryable<Book> GetBooks([Service] ApplicationDbContext db) => db.Books;
    public Task<Book?> GetBookById([Service] ApplicationDbContext db, int id) => db.Books.FindAsync(id).AsTask();
}

[ExtendObjectType(typeof(RootQuery))]
public class BookQuery
{
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    public IQueryable<Book> GetBooks([Service] ApplicationDbContext db)
        => db.Books;

    public Task<Book?> GetBookById([Service] ApplicationDbContext db, int id)
        => db.Books.FindAsync(id).AsTask();
}

[ExtendObjectType(typeof(RootQuery))]
public class AuthorQuery
{
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    public IQueryable<Author> GetAuthors([Service] ApplicationDbContext db)
        => db.Authors;

    public Task<Author?> GetAuthorById([Service] ApplicationDbContext db, int id)
        => db.Authors.FindAsync(id).AsTask();
}

[ExtendObjectType(typeof(RootQuery))]
public class CategoryQuery
{
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    public IQueryable<Category> GetCategories([Service] ApplicationDbContext db)
        => db.Categories;

    public Task<Category?> GetCategoryById([Service] ApplicationDbContext db, int id)
        => db.Categories.FindAsync(id).AsTask();
}

public class RootQuery
{
}