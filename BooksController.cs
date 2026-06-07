using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using code.Data;
using code.Models;

namespace code.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BooksController : ControllerBase
{
    private readonly LibraryContext _context;

    public BooksController(LibraryContext context) => _context = context;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Book>>> GetBooks()
        => await _context.Books.Include(b => b.Author).Include(b => b.Categories).ToListAsync();

    [HttpGet("{id}")]
    public async Task<ActionResult<Book>> GetBook(int id)
    {
        var book = await _context.Books
            .Include(b => b.Author).Include(b => b.Categories)
            .FirstOrDefaultAsync(b => b.Id == id);
        if (book == null) return NotFound();
        return book;
    }

    [HttpPost]
    public async Task<ActionResult<Book>> CreateBook(BookDto dto)
    {
        var book = new Book { Title = dto.Title, AuthorId = dto.AuthorId, Categories = new List<Category>() };
        if (dto.CategoryIds != null)
        {
            var cats = await _context.Categories.Where(c => dto.CategoryIds.Contains(c.Id)).ToListAsync();
            book.Categories = cats;
        }
        _context.Books.Add(book);
        await _context.SaveChangesAsync();
        await _context.Entry(book).Reference(b => b.Author).LoadAsync();
        await _context.Entry(book).Collection(b => b.Categories).LoadAsync();
        return CreatedAtAction(nameof(GetBook), new { id = book.Id }, book);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateBook(int id, BookDto dto)
    {
        var book = await _context.Books.Include(b => b.Categories).FirstOrDefaultAsync(b => b.Id == id);
        if (book == null) return NotFound();
        book.Title = dto.Title;
        book.AuthorId = dto.AuthorId;
        book.Categories.Clear();
        if (dto.CategoryIds != null)
        {
            var cats = await _context.Categories.Where(c => dto.CategoryIds.Contains(c.Id)).ToListAsync();
            foreach (var c in cats) book.Categories.Add(c);
        }
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBook(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book == null) return NotFound();
        _context.Books.Remove(book);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}

public class BookDto
{
    public string Title { get; set; } = string.Empty;
    public int AuthorId { get; set; }
    public List<int>? CategoryIds { get; set; }
}