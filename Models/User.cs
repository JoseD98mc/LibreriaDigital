namespace BibliotecaDigital.Models;

public class User
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;

    // Relación: un usuario tiene muchos libros
    public List<Book> Books { get; set; } = new();
}