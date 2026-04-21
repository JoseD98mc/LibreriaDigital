namespace BibliotecaDigital.Models;

public class Book
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Autor { get; set; } = string.Empty;
    public int AñoPublicacion { get; set; }
    public string? ImagenPortada { get; set; }  // opcional

    // Calificación y reseña
    public int? Calificacion { get; set; }  // 1 a 5
    public string? Reseña { get; set; }

    // Relación: cada libro pertenece a un usuario
    public int UserId { get; set; }
    public User? User { get; set; }
}