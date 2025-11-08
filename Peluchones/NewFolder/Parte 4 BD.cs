// Dentro de la carpeta Models, en el archivo Cliente.cs

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Peluchones.Models // Asegúrate de que el namespace coincida con el de tu proyecto
{
    // Mapea esta clase a la tabla 'clientes' de MySQL
    [Table("clientes")]
    public class Cliente
    {
        // [Key] marca la llave primaria. [Column] usa el nombre de la columna en MySQL.
        [Key]
        [Column("ID_Cliente")]
        public int IdCliente { get; set; }

        [Column("Nombre")]
        [Required] // Asegura que no puede ser nulo
        public string Nombre { get; set; }

        [Column("Apellido")]
        [Required]
        public string Apellido { get; set; }

        [Column("Email")]
        [Required]
        public string Email { get; set; } // Usado para login, debe ser UNIQUE en la BD

        [Column("Contrasena")]
        [Required]
        // Se almacenará el hash de la contraseña, no la contraseña plana
        public string Contrasena { get; set; }

        [Column("FechaRegistro")]
        public DateTime FechaRegistro { get; set; }
    }
}