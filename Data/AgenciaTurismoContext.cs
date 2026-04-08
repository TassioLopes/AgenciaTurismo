using Microsoft.EntityFrameworkCore;
using AgenciaTurismo.Models;

namespace AgenciaTurismo.Data
{
    public class AgenciaTurismoContext : DbContext
    {
        public AgenciaTurismoContext(DbContextOptions<AgenciaTurismoContext> options)
            : base(options)
        {
        }

        // DbSets para todas entidades
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<PaisDestino> PaisDestinos { get; set; }
        public DbSet<CidadeDestino> CidadesDestino { get; set; }
        public DbSet<PacoteTuristico> PacotesTuristicos { get; set; }
        public DbSet<Reserva> Reservas { get; set; }
        public DbSet<PacoteTuristicoCidade> PacotesTuristicosCidades { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Cliente 1-* Reserva
            modelBuilder.Entity<Reserva>()
                .HasOne(r => r.Cliente)
                .WithMany(c => c.Reservas)
                .HasForeignKey(r => r.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            // PacoteTuristico 1-* Reserva
            modelBuilder.Entity<Reserva>()
                .HasOne(r => r.PacoteTuristico)
                .WithMany(p => p.Reservas)
                .HasForeignKey(r => r.PacoteTuristicoId)
                .OnDelete(DeleteBehavior.Restrict);

            // PaisDestino 1-* CidadeDestino
            modelBuilder.Entity<CidadeDestino>()
                .HasOne(c => c.PaisDestino)
                .WithMany(p => p.CidadesDestino)
                .HasForeignKey(c => c.PaisDestinoId)
                .OnDelete(DeleteBehavior.Cascade);

            // PacoteTuristico *-* CidadeDestino (muitos-para-muitos)
            modelBuilder.Entity<PacoteTuristicoCidade>()
                .HasKey(pc => new { pc.PacoteTuristicoId, pc.CidadeDestinoId });

            modelBuilder.Entity<PacoteTuristicoCidade>()
                .HasOne(pc => pc.PacoteTuristico)
                .WithMany(p => p.PacotesTuristicosCidades)
                .HasForeignKey(pc => pc.PacoteTuristicoId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<PacoteTuristicoCidade>()
                .HasOne(pc => pc.CidadeDestino)
                .WithMany(c => c.PacotesTuristicosCidades)
                .HasForeignKey(pc => pc.CidadeDestinoId)
                .OnDelete(DeleteBehavior.Cascade);

            // Exclusão lógica: Oculta clientes deletados
            modelBuilder.Entity<Cliente>().HasQueryFilter(c => c.DeletedAt == null);

            base.OnModelCreating(modelBuilder);
        }
    }
}