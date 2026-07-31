using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProyectosExternosApi.Entities;

namespace ProyectosExternosApi.Data.Configurations
{
    public class EstadoNotificacionConfiguration : IEntityTypeConfiguration<EstadoNotificacion>
    {
        public void Configure(EntityTypeBuilder<EstadoNotificacion> builder)
        {
            builder.ToTable("tbl_EstadosNotificacion", "byd");
            builder.HasKey(e => e.EnoId);

            // eno_id es tinyint sin IDENTITY: catálogo cerrado con id asignado a mano.
            builder.Property(e => e.EnoId).HasColumnName("eno_id").ValueGeneratedNever();
            builder.Property(e => e.EnoNombre).HasColumnName("eno_nombre").HasMaxLength(20).IsRequired();
            builder.Property(e => e.EnoFechaCreacion).HasColumnName("eno_fecha_creacion").HasColumnType("datetime");
            builder.Property(e => e.EnoFechaModificacion).HasColumnName("eno_fecha_modificacion").HasColumnType("datetime");

            builder.HasIndex(e => e.EnoNombre).IsUnique().HasDatabaseName("UQ_EstadosNotificacion_Nombre");
        }
    }
}
