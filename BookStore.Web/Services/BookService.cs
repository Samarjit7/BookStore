using System;
using BookStore.Web.Data;
using BookStore.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Web.Services;

public class BookService(AppDbContext context) : IBookService
{
    private readonly AppDbContext _context = context;

    public async Task<IEnumerable<Book>> GetAllBooks()
    {
        var books = await _context.Books
                            .Include(b => b.Category)
                            .ToListAsync();
        return books;
    }

    public async Task<Book?> GetBookById(int id)
    {
        var book = await _context.Books
                            .Include(b => b.Category)
                            .FirstOrDefaultAsync(b => b.Id == id);
        return book;
    }

    public async Task AddBook(Book book)
    {
        await _context.AddAsync(book);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateBook(Book book)
    {
        _context.Books.Update(book);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteBook(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book != null)
        {
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<Book>> SearchBooks(string keyword)
    {
        keyword = keyword.ToLower();
        return await _context.Books
                    .Where(b => b.Title.ToLower().Contains(keyword) 
                            || b.Author.ToLower().Contains(keyword))
                    .ToListAsync();
    }

    public async Task<IEnumerable<Category>> GetAllCategories()
    {
        var categories = await _context.Categories
                                .OrderBy(c => c.Name)
                                .ToListAsync();
        return categories;
    }
}
