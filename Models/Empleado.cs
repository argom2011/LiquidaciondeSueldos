using System;
using System.ComponentModel.DataAnnotations;

namespace LiquidaciondeSueldos.Models
{
    public class Empleado
    {
        [Key]
        public int EmpleadoId { get; set; }

        [Required, StringLength(20)]
        public string Legajo { get; set; }

        [Required, StringLength(20)]
        public string Cuil { get; set; }

        [Required, StringLength(100)]
        public string Nombre { get; set; }

        [Required, StringLength(100)]
        public string Apellido { get; set; }

        public DateTime? FechaNacimiento { get; set; }

        [EmailAddress, StringLength(150)]
        public string Email { get; set; }

        [Required]
        public DateTime FechaAlta { get; set; }

        public DateTime? FechaBaja { get; set; }

        [Required]
        public bool Activo { get; set; } = true;
    }
}
