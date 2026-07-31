using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProyectosExternosApi.Entities;

namespace ProyectosExternosApi.Data.Configurations
{
    public class TipoFotoConfiguration : IEntityTypeConfiguration<TipoFoto>
    {
        public void Configure(EntityTypeBuilder<TipoFoto> builder)
        {
            builder.ToTable("tbl_TiposFoto", "byd");
            builder.HasKey(e => e.TfoId);

            builder.Property(e => e.TfoId).HasColumnName("tfo_id").ValueGeneratedNever();
            builder.Property(e => e.TfoNombre).HasColumnName("tfo_nombre").HasMaxLength(60).IsRequired();
            // Valores válidos: 'Electrica', 'Fisica' o 'Legal' (CK_TiposFoto_Seccion).
            builder.Property(e => e.TfoSeccionAsociada).HasColumnName("tfo_seccion_asociada").HasMaxLength(20).IsRequired();
            builder.Property(e => e.TfoCantidadMaxima).HasColumnName("tfo_cantidad_maxima");
            // Valores válidos: 'S' o 'N' (CK_TiposFoto_Obligatoria).
            builder.Property(e => e.TfoObligatoria).HasColumnName("tfo_obligatoria").HasMaxLength(1).IsFixedLength().IsRequired();
            builder.Property(e => e.TfoFechaCreacion).HasColumnName("tfo_fecha_creacion").HasColumnType("datetime");
            builder.Property(e => e.TfoFechaModificacion).HasColumnName("tfo_fecha_modificacion").HasColumnType("datetime");

            builder.HasIndex(e => e.TfoNombre).IsUnique().HasDatabaseName("UQ_TiposFoto_Nombre");
        }
    }
}
