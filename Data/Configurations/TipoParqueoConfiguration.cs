using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProyectosExternosApi.Entities;

namespace ProyectosExternosApi.Data.Configurations
{
    public class TipoParqueoConfiguration : IEntityTypeConfiguration<TipoParqueo>
    {
        public void Configure(EntityTypeBuilder<TipoParqueo> builder)
        {
            builder.ToTable("tbl_TiposParqueo", "byd");
            builder.HasKey(e => e.TpqId);

            builder.Property(e => e.TpqId).HasColumnName("tpq_id").ValueGeneratedNever();
            builder.Property(e => e.TpqNombre).HasColumnName("tpq_nombre").HasMaxLength(40).IsRequired();
            builder.Property(e => e.TpqFechaCreacion).HasColumnName("tpq_fecha_creacion").HasColumnType("datetime");
            builder.Property(e => e.TpqFechaModificacion).HasColumnName("tpq_fecha_modificacion").HasColumnType("datetime");

            builder.HasIndex(e => e.TpqNombre).IsUnique().HasDatabaseName("UQ_TiposParqueo_Nombre");
        }
    }
}
