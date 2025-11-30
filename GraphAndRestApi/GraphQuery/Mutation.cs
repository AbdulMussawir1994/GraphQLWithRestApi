using GraphAndRestApi.DataDbContext;
using GraphAndRestApi.Models;

namespace GraphAndRestApi.GraphQuery;

public class Mutation
{
    public async Task<Book> CreateBook([Service] ApplicationDbContext db, BookDto input)
    {
        var newBook = new Book
        {
            Title = input.Title,
            AuthorId = input.AuthorId,
            Pages = input.Pages,
            PublishedOn = input.PublishedOn,
            CategoryId = input.CategoryId
        };

        db.Books.Add(newBook);
        await db.SaveChangesAsync();
        return newBook;
    }

    public async Task<Book?> UpdateBook([Service] ApplicationDbContext db, Book input)
    {
        var exists = await db.Books.FindAsync(input.Id);
        if (exists == null) return null;
        exists.Title = input.Title;
        exists.Author = input.Author;
        exists.Pages = input.Pages;
        exists.PublishedOn = input.PublishedOn;
        await db.SaveChangesAsync();
        return exists;
    }

    public async Task<bool> DeleteBook([Service] ApplicationDbContext db, int id)
    {
        var exists = await db.Books.FindAsync(id);
        if (exists == null) return false;
        db.Books.Remove(exists);
        await db.SaveChangesAsync();
        return true;
    }
}

public class RootMutation
{
    // keep empty — required as the base mutation type
}

[ExtendObjectType(typeof(RootMutation))]
public class BookMutation
{
    public async Task<Book> CreateBook([Service] ApplicationDbContext db, Book input)
    {
        db.Books.Add(input);
        await db.SaveChangesAsync();
        return input;
    }
}

[ExtendObjectType(typeof(RootMutation))]
public class AuthorMutation
{
    public async Task<Author> CreateAuthor([Service] ApplicationDbContext db, Author input)
    {
        db.Authors.Add(input);
        await db.SaveChangesAsync();
        return input;
    }
}

[ExtendObjectType(typeof(RootMutation))]
public class CategoryMutation
{
    public async Task<Category> CreateCategory([Service] ApplicationDbContext db, Category input)
    {
        db.Categories.Add(input);
        await db.SaveChangesAsync();
        return input;
    }
}

