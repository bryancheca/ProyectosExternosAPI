using Microsoft.EntityFrameworkCore;
using ProyectosExternosApi.Entities;

namespace ProyectosExternosApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<EstadoReporte> EstadosReporte => Set<EstadoReporte>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<EstadoReporte>(entity =>
            {
                entity.ToTable("tbl_EstadosReporte", "byd");
                entity.HasKey(e => e.EreId);
                entity.HasIndex(e => e.EreNombre).IsUnique();

                entity.Property(e => e.EreId)
                    .HasColumnName("ere_id");

                entity.Property(e => e.EreNombre)
                    .HasColumnName("ere_nombre")
                    .HasMaxLength(20)
                    .IsRequired();

                entity.Property(e => e.EreFechaCreacion)
                    .HasColumnName("ere_fecha_creacion");

                entity.Property(e => e.EreFechaModificacion)
                    .HasColumnName("ere_fecha_modificacion");
            });
        }
    }
}
