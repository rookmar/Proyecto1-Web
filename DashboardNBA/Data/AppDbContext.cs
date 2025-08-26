using Microsoft.EntityFrameworkCore;
using DashboardNBA.Models;

namespace DashboardNBA.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Partido> Partidos { get; set; }
        public DbSet<Equipo> Equipos { get; set; }
        public DbSet<PartidoEquipo> PartidoEquipos { get; set; }
        public DbSet<Puntos> Puntos { get; set; }
        public DbSet<Faltas> Faltas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Partido <-> Puntos
            modelBuilder.Entity<Puntos>()
                .HasOne(p => p.Partido)
                .WithMany(p => p.Puntos)
                .HasForeignKey(p => p.PartidoID)
                .OnDelete(DeleteBehavior.Cascade);

            // Equipo <-> Puntos
            modelBuilder.Entity<Puntos>()
                .HasOne(p => p.Equipo)
                .WithMany(e => e.Puntos)
                .HasForeignKey(p => p.EquipoID)
                .OnDelete(DeleteBehavior.Cascade);

            // Partido <-> Faltas
            modelBuilder.Entity<Faltas>()
                .HasOne(f => f.Partido)
                .WithMany(p => p.Faltas)
                .HasForeignKey(f => f.PartidoID)
                .OnDelete(DeleteBehavior.Cascade);

            // Equipo <-> Faltas
            modelBuilder.Entity<Faltas>()
                .HasOne(f => f.Equipo)
                .WithMany(e => e.Faltas)
                .HasForeignKey(f => f.EquipoID)
                .OnDelete(DeleteBehavior.Cascade);

            // Partido <-> PartidoEquipo
            modelBuilder.Entity<PartidoEquipo>()
                .HasOne(pe => pe.Partido)
                .WithMany(p => p.Equipos)
                .HasForeignKey(pe => pe.PartidoID);

            modelBuilder.Entity<PartidoEquipo>()
                .HasOne(pe => pe.Equipo)
                .WithMany(e => e.Partidos)
                .HasForeignKey(pe => pe.EquipoID);
        }
    }
}
