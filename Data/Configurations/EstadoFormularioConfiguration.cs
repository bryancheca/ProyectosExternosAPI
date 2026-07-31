using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProyectosExternosApi.Entities;

namespace ProyectosExternosApi.Data.Configurations
{
    public class EstadoFormularioConfiguration : IEntityTypeConfiguration<EstadoFormulario>
    {
        public void Configure(EntityTypeBuilder<EstadoFormulario> builder)
        {
            builder.ToTable("tbl_EstadosFormulario", "byd");
            builder.HasKey(e => e.EfoId);

            // efo_id es tinyint sin IDENTITY: catálogo cerrado con id asignado a mano.
            builder.Property(e => e.EfoId).HasColumnName("efo_id").ValueGeneratedNever();
            builder.Property(e => e.EfoNombre).HasColumnName("efo_nombre").HasMaxLength(30).IsRequired();
            builder.Property(e => e.EfoOrden).HasColumnName("efo_orden");
            // CK_EstadosFormulario_Editable: valores permitidos 'S' o 'N'.
            builder.Property(e => e.EfoEditable).HasColumnName("efo_editable").HasMaxLength(1).IsFixedLength().IsRequired();
            // CK_EstadosFormulario_Final: valores permitidos 'S' o 'N'.
            builder.Property(e => e.EfoFinal).HasColumnName("efo_final").HasMaxLength(1).IsFixedLength().IsRequired();
            builder.Property(e => e.EfoFechaCreacion).HasColumnName("efo_fecha_creacion").HasColumnType("datetime");
            builder.Property(e => e.EfoFechaModificacion).HasColumnName("efo_fecha_modificacion").HasColumnType("datetime");

            builder.HasIndex(e => e.EfoNombre).IsUnique().HasDatabaseName("UQ_EstadosFormulario_Nombre");
        }
    }
}
