using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProyectosExternosApi.Entities;

namespace ProyectosExternosApi.Data.Configurations
{
    public class TipoNotificacionConfiguration : IEntityTypeConfiguration<TipoNotificacion>
    {
        public void Configure(EntityTypeBuilder<TipoNotificacion> builder)
        {
            builder.ToTable("tbl_TiposNotificacion", "byd");
            builder.HasKey(e => e.TnoId);

            // tno_id es tinyint sin IDENTITY: catálogo cerrado con id asignado a mano.
            builder.Property(e => e.TnoId).HasColumnName("tno_id").ValueGeneratedNever();
            builder.Property(e => e.TnoNombre).HasColumnName("tno_nombre").HasMaxLength(50).IsRequired();
            builder.Property(e => e.TnoFechaCreacion).HasColumnName("tno_fecha_creacion").HasColumnType("datetime");
            builder.Property(e => e.TnoFechaModificacion).HasColumnName("tno_fecha_modificacion").HasColumnType("datetime");

            builder.HasIndex(e => e.TnoNombre).IsUnique().HasDatabaseName("UQ_TiposNotificacion_Nombre");
        }
    }
}
