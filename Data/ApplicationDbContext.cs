using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PortalInmobiliario.Models; // 👈 muy importante

namespace PortalInmobiliario.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Inmueble> Inmuebles { get; set; } = default!;
        public DbSet<Visita> Visitas { get; set; } = default!;
        public DbSet<Reserva> Reservas { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Inmueble>()
                .HasIndex(i => i.Codigo)
                .IsUnique();

            modelBuilder.Entity<Visita>()
                .HasCheckConstraint("CK_Visita_Fechas", "FechaInicio < FechaFin");

            modelBuilder.Entity<Reserva>()
                .HasIndex(r => new { r.InmuebleId, r.FechaExpiracion })
                .HasFilter("FechaExpiracion > CURRENT_TIMESTAMP");
        }
    }
}
