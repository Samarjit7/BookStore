using System.Threading.Tasks;
using BookStore.Web.Data;
using BookStore.Web.Models;
using BookStore.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BookStore.Web.Controllers;

[Authorize(Roles = "Admin")]
public class BooksController(IBookService bookService) : Controller
{
    private readonly IBookService _bookService = bookService;

    // GET: BooksController
    [AllowAnonymous]
    public async Task<IActionResult> Index(string search)
    {
        if (!string.IsNullOrEmpty(search))
        {
            var results = await _bookService.SearchBooks(search);
            return View(results);
        }

        var books = await _bookService.GetAllBooks();
        return View(books);
    }

    // GET: BooksController/Details/5
    [AllowAnonymous]
    public async Task<IActionResult> Details(int id)
    {
        var book = await _bookService.GetBookById(id);
        if (book == null)
        {
            return NotFound();
        }
        return View(book);
    }

    // GET: BooksController/Create
    public async Task<IActionResult> Create()
    {
        var categories = await _bookService.GetAllCategories();
        ViewData["CategoryId"] = new SelectList(categories, "Id", "Name", null);
        return View();
    }

    // POST: BooksController/Create/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Book book)
    {
        if (ModelState.IsValid)
        {
            await _bookService.AddBook(book);
            return RedirectToAction(nameof(Details), new { id = book.Id });
        }

        // Log validation errors
        // foreach (var state in ModelState)
        // {
        //     foreach (var error in state.Value.Errors)
        //     {
        //         Console.WriteLine($"Property: {state.Key}, Error: {error.ErrorMessage}");
        //     }
        // }

        var categories = await _bookService.GetAllCategories();
        ViewData["CategoryId"] = new SelectList(categories, "Id", "Name", book.Category);
        return View(book);
    }

    // GET: BooksController/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var book = await _bookService.GetBookById(id);
        if (book == null)
        {
            return NotFound();
        }

        var categories = await _bookService.GetAllCategories();
        ViewData["CategoryId"] = new SelectList(categories, "Id", "Name", book.Category);
        return View(book);
    }

    // POST: BooksController/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Book book)
    {
        if (id != book.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            await _bookService.UpdateBook(book);
            return RedirectToAction(nameof(Details), new { id = book.Id });
        }
        return View(book);
    }

    // GET: BooksController/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        var book = await _bookService.GetBookById(id);
        if (book == null)
        {
            return NotFound();
        }
        return View(book);
    }

    // POST: BooksController/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _bookService.DeleteBook(id);
        return RedirectToAction(nameof(Index));
    }
}
