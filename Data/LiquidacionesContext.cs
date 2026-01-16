using LiquidaciondeSueldos.Models;
using Microsoft.EntityFrameworkCore;

namespace LiquidaciondeSueldos.Data
{
    /// <summary>
    /// Contexto principal de Entity Framework Core.
    /// Representa la sesión de trabajo contra la base de datos de Liquidaciones.
    /// Centraliza el acceso a todas las entidades del dominio de haberes
    /// y es utilizado por EF para crear, leer, actualizar y eliminar datos.
    /// </summary>
    public class LiquidacionesContext : DbContext
    {
        /// <summary>
        /// Constructor que recibe las opciones de configuración del contexto,
        /// tales como cadena de conexión, proveedor de base de datos, etc.
        /// </summary>
        public LiquidacionesContext(DbContextOptions<LiquidacionesContext> options)
            : base(options) { }

        /// <summary>Tabla de empleados.</summary>
        public DbSet<Empleado> Empleados { get; set; }

        /// <summary>Contratos laborales asociados a cada empleado.</summary>
        public DbSet<Contrato> Contratos { get; set; }

        /// <summary>Novedades mensuales que impactan en la liquidación.</summary>
        public DbSet<Novedad> Novedades { get; set; }

        /// <summary>Encabezados de liquidaciones por empleado y período.</summary>
        public DbSet<Liquidacion> Liquidaciones { get; set; }

        /// <summary>Detalle de conceptos liquidados en cada recibo.</summary>
        public DbSet<Recibo> Recibos { get; set; }

        /// <summary>Catálogo de conceptos de haberes y descuentos.</summary>
        public DbSet<ConceptoHaber> ConceptosHaberes { get; set; }

        /// <summary>Reglas de cálculo que definen la lógica del motor de liquidación.</summary>
        public DbSet<ReglaCalculo> ReglasCalculo { get; set; }
        public DbSet<LiquidacionDetalle> LiquidacionDetalle { get; set; }

    }
}
