using Microsoft.EntityFrameworkCore;
using SistemaReservaciones.Models;

namespace Reservas.Models
{
    public class ReservasDbContext : DbContext
    {
        public ReservasDbContext(DbContextOptions<ReservasDbContext> options)
            : base(options)
        {
        }

        public DbSet<Eventos> Eventos { get; set; }
        public DbSet<Clientes> Clientes { get; set; }
        public DbSet<Reservacion> Reservaciones { get; set; }
    }
}
