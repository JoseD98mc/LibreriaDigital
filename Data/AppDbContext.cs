using BibliotecaDigital.Models;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaDigital.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Estas dos líneas le dicen a EF que cree las tablas Users y Books
    public DbSet<User> Users { get; set; }
    public DbSet<Book> Books { get; set; }
}