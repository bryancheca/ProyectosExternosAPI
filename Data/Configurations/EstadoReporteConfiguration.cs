using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProyectosExternosApi.Entities;

namespace ProyectosExternosApi.Data.Configurations
{
    public class EstadoReporteConfiguration : IEntityTypeConfiguration<EstadoReporte>
    {
        public void Configure(EntityTypeBuilder<EstadoReporte> builder)
        {
            builder.ToTable("tbl_EstadosReporte", "byd");
            builder.HasKey(e => e.EreId);

            // ere_id es tinyint sin IDENTITY: catálogo cerrado con id asignado a mano.
            builder.Property(e => e.EreId).HasColumnName("ere_id").ValueGeneratedNever();
            builder.Property(e => e.EreNombre).HasColumnName("ere_nombre").HasMaxLength(20).IsRequired();
            builder.Property(e => e.EreFechaCreacion).HasColumnName("ere_fecha_creacion").HasColumnType("datetime");
            builder.Property(e => e.EreFechaModificacion).HasColumnName("ere_fecha_modificacion").HasColumnType("datetime");

            builder.HasIndex(e => e.EreNombre).IsUnique().HasDatabaseName("UQ_EstadosReporte_Nombre");
        }
    }
}
