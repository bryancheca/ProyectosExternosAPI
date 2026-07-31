using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProyectosExternosApi.Entities;

namespace ProyectosExternosApi.Data.Configurations
{
    public class TextoLegalConfiguration : IEntityTypeConfiguration<TextoLegal>
    {
        public void Configure(EntityTypeBuilder<TextoLegal> builder)
        {
            builder.ToTable("tbl_TextosLegales", "byd");
            builder.HasKey(e => e.TleId);

            builder.Property(e => e.TleId).HasColumnName("tle_id").ValueGeneratedOnAdd();
            // CK_TextosLegales_Tipo: valores permitidos 'MetrosAdicionales' o 'TratamientoDatos'.
            builder.Property(e => e.TleTipoTexto).HasColumnName("tle_tipo_texto").HasMaxLength(30).IsRequired();
            builder.Property(e => e.TleVersion).HasColumnName("tle_version");
            // tle_contenido es nvarchar(MAX): sin HasMaxLength.
            builder.Property(e => e.TleContenido).HasColumnName("tle_contenido").IsRequired();
            builder.Property(e => e.TleFechaVigenciaDesde).HasColumnName("tle_fecha_vigencia_desde").HasColumnType("date");
            // CK_TextosLegales_Estado: valores permitidos 'A' o 'I'.
            builder.Property(e => e.TleEstado).HasColumnName("tle_estado").HasMaxLength(1).IsFixedLength().IsRequired();
            builder.Property(e => e.TleFechaCreacion).HasColumnName("tle_fecha_creacion").HasColumnType("datetime");
            builder.Property(e => e.TleFechaModificacion).HasColumnName("tle_fecha_modificacion").HasColumnType("datetime");
            // Columnas de auditoría de usuario: escalares, sin navegación ni relación configurada.
            builder.Property(e => e.TleIdUsuarioCreacion).HasColumnName("tle_id_usuario_creacion");
            builder.Property(e => e.TleIdUsuarioModificacion).HasColumnName("tle_id_usuario_modificacion");

            builder.HasIndex(e => new { e.TleTipoTexto, e.TleVersion })
                   .IsUnique()
                   .HasDatabaseName("UQ_TextosLegales_Tipo_Version");
        }
    }
}
