using BibliotecaDigital.Data;
using BibliotecaDigital.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaDigital.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly AppDbContext _context;

    public BooksController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/books — Listar todos los libros
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Book>>> GetBooks()
    {
        return await _context.Books.Include(b => b.User).ToListAsync();
    }

    // GET: api/books/usuario/1 — Libros de un usuario específico
    [HttpGet("usuario/{userId}")]
    public async Task<ActionResult<IEnumerable<Book>>> GetBooksByUser(int userId)
    {
        return await _context.Books
            .Where(b => b.UserId == userId)
            .ToListAsync();
    }

    // GET: api/books/1 — Ver un libro por ID
    [HttpGet("{id}")]
    public async Task<ActionResult<Book>> GetBook(int id)
    {
        var book = await _context.Books.Include(b => b.User).FirstOrDefaultAsync(b => b.Id == id);
        if (book == null) return NotFound();
        return book;
    }

    // POST: api/books — Agregar libro
    [HttpPost]
    public async Task<ActionResult<Book>> CreateBook(Book book)
    {
        _context.Books.Add(book);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetBook), new { id = book.Id }, book);
    }

    // PUT: api/books/1 — Editar libro
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateBook(int id, Book book)
    {
        if (id != book.Id) return BadRequest();

        _context.Entry(book).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    // PUT: api/books/1/calificar — Calificar y reseñar
    [HttpPut("{id}/calificar")]
    public async Task<IActionResult> CalificarLibro(int id, [FromBody] CalificacionDto dto)
    {
        var book = await _context.Books.FindAsync(id);
        if (book == null) return NotFound();

        book.Calificacion = dto.Calificacion;
        book.Reseña = dto.Reseña;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/books/1 — Eliminar libro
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

// DTO: objeto simple solo para recibir calificación y reseña
public class CalificacionDto
{
    public int Calificacion { get; set; }
    public string? Reseña { get; set; }
}