using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProyectosExternosApi.Entities;

namespace ProyectosExternosApi.Data.Configurations
{
    public class TipoInmuebleConfiguration : IEntityTypeConfiguration<TipoInmueble>
    {
        public void Configure(EntityTypeBuilder<TipoInmueble> builder)
        {
            builder.ToTable("tbl_TiposInmueble", "byd");
            builder.HasKey(e => e.TinId);

            builder.Property(e => e.TinId).HasColumnName("tin_id").ValueGeneratedNever();
            builder.Property(e => e.TinNombre).HasColumnName("tin_nombre").HasMaxLength(60).IsRequired();
            // Valores válidos: 'S' o 'N' (CK_TiposInmueble_ReqAutorizacion).
            builder.Property(e => e.TinRequiereAutorizacionCopropiedad).HasColumnName("tin_requiere_autorizacion_copropiedad").HasMaxLength(1).IsFixedLength().IsRequired();
            // Valores válidos: 'S' o 'N' (CK_TiposInmueble_PermiteTexto).
            builder.Property(e => e.TinPermiteTextoLibre).HasColumnName("tin_permite_texto_libre").HasMaxLength(1).IsFixedLength().IsRequired();
            builder.Property(e => e.TinFechaCreacion).HasColumnName("tin_fecha_creacion").HasColumnType("datetime");
            builder.Property(e => e.TinFechaModificacion).HasColumnName("tin_fecha_modificacion").HasColumnType("datetime");

            builder.HasIndex(e => e.TinNombre).IsUnique().HasDatabaseName("UQ_TiposInmueble_Nombre");
        }
    }
}
