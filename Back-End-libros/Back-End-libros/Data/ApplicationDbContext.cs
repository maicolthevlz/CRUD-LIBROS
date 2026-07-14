using System.Data.Entity;
using Back_End_libros.Models;

namespace Back_End_libros.Data
{
    public class ApplicationDbContext : DbContext
    {
        // Usa exactamente el nombre "ApplicationDbContext" definido en tu Web.config
        public ApplicationDbContext() : base("name=ApplicationDbContext")
        {
        }

        public DbSet<Libro> Libros { get; set; }
    }
}