using LibraryManagement.Models;
using LibraryManagement.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers;

/// <summary>
/// API controller for managing books.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly IService<Book> _bookService;

    public BooksController(IService<Book> bookService)
    {
        _bookService = bookService;
    }

    /// <summary>
    /// Gets all books.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAllBooks()
    {
        var books = await _bookService.GetAllAsync();
        return Ok(books);
    }

    /// <summary>
    /// Gets a book by ID. Returns 404 if not found.
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetBookById(int id)
    {
        var book = await _bookService.GetByIdAsync(id);
        return Ok(book);
    }

    /// <summary>
    /// Adds a new book. Validates business rules.
    /// Returns 400 if validation fails, 201 if successful.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> AddBook([FromBody] Book book)
    {
        await _bookService.AddAsync(book);
        return CreatedAtAction(nameof(GetBookById), new { id = book.BookId }, book);
    }
}