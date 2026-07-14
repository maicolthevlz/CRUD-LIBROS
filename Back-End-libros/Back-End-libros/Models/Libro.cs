using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Back_End_libros.Models
{
    [Table("Libros")]
    public class Libro
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Titulo { get; set; }

        [Required]
        [StringLength(100)]
        public string Autor { get; set; }

        [Required]
        // Corregido: Dejamos solo "decimal" para que el proveedor de SQL Server lo reconozca
        [Column(TypeName = "decimal")]
        public decimal Precio { get; set; }
    }
}