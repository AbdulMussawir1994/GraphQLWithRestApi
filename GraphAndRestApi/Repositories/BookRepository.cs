using GraphAndRestApi.DataDbContext;
using GraphAndRestApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GraphAndRestApi.Repositories;

public class BookRepository : IBookRepository
{
    private readonly ApplicationDbContext _db;
    public BookRepository(ApplicationDbContext db) => _db = db;

    public async Task<List<Book>> GetAllAsync()
    => await _db.Books.OrderBy(b => b.Id).ToListAsync();

    public async Task<Book?> GetByIdAsync(int id)
    => await _db.Books.FindAsync(id);

    public async Task<Book> CreateAsync(Book book)
    {
        _db.Books.Add(book);
        await _db.SaveChangesAsync();
        return book;
    }

    public async Task<bool> UpdateAsync(Book book)
    {
        var exists = await _db.Books.AnyAsync(b => b.Id == book.Id);
        if (!exists) return false;
        _db.Books.Update(book);
        await _db.SaveChangesAsync();
        return true;
    }


    public async Task<bool> DeleteAsync(int id)
    {
        var book = await _db.Books.FindAsync(id);
        if (book == null) return false;
        _db.Books.Remove(book);
        await _db.SaveChangesAsync();
        return true;
    }
}
