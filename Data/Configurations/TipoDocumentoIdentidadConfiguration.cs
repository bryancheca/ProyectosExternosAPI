using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProyectosExternosApi.Entities;

namespace ProyectosExternosApi.Data.Configurations
{
    public class TipoDocumentoIdentidadConfiguration : IEntityTypeConfiguration<TipoDocumentoIdentidad>
    {
        public void Configure(EntityTypeBuilder<TipoDocumentoIdentidad> builder)
        {
            builder.ToTable("tbl_TiposDocumentoIdentidad", "byd");
            builder.HasKey(e => e.TdiId);

            builder.Property(e => e.TdiId).HasColumnName("tdi_id").ValueGeneratedNever();
            builder.Property(e => e.TdiNombre).HasColumnName("tdi_nombre").HasMaxLength(30).IsRequired();
            builder.Property(e => e.TdiFechaCreacion).HasColumnName("tdi_fecha_creacion").HasColumnType("datetime");
            builder.Property(e => e.TdiFechaModificacion).HasColumnName("tdi_fecha_modificacion").HasColumnType("datetime");

            builder.HasIndex(e => e.TdiNombre).IsUnique().HasDatabaseName("UQ_TiposDocumentoIdentidad_Nombre");
        }
    }
}
