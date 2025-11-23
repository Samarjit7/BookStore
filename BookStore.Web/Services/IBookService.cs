using System;
using BookStore.Web.Models;

namespace BookStore.Web.Services;

public interface IBookService
{
    Task<IEnumerable<Book>> GetAllBooks();
    Task<Book?> GetBookById(int id);
    Task AddBook(Book book);
    Task UpdateBook(Book book);
    Task DeleteBook(int id);
    Task<IEnumerable<Book>> SearchBooks(string keyword);
    Task<IEnumerable<Category>> GetAllCategories();
}
