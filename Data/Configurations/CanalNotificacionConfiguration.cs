using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProyectosExternosApi.Entities;

namespace ProyectosExternosApi.Data.Configurations
{
    public class CanalNotificacionConfiguration : IEntityTypeConfiguration<CanalNotificacion>
    {
        public void Configure(EntityTypeBuilder<CanalNotificacion> builder)
        {
            builder.ToTable("tbl_CanalesNotificacion", "byd");
            builder.HasKey(e => e.CnoId);

            // cno_id es tinyint sin IDENTITY: catálogo cerrado con id asignado a mano.
            builder.Property(e => e.CnoId).HasColumnName("cno_id").ValueGeneratedNever();
            builder.Property(e => e.CnoNombre).HasColumnName("cno_nombre").HasMaxLength(30).IsRequired();
            builder.Property(e => e.CnoFechaCreacion).HasColumnName("cno_fecha_creacion").HasColumnType("datetime");
            builder.Property(e => e.CnoFechaModificacion).HasColumnName("cno_fecha_modificacion").HasColumnType("datetime");

            builder.HasIndex(e => e.CnoNombre).IsUnique().HasDatabaseName("UQ_CanalesNotificacion_Nombre");
        }
    }
}
