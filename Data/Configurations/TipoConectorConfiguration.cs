using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProyectosExternosApi.Entities;

namespace ProyectosExternosApi.Data.Configurations
{
    public class TipoConectorConfiguration : IEntityTypeConfiguration<TipoConector>
    {
        public void Configure(EntityTypeBuilder<TipoConector> builder)
        {
            builder.ToTable("tbl_TiposConector", "byd");
            builder.HasKey(e => e.TcnId);

            // tcn_id es tinyint sin IDENTITY: catálogo cerrado de PK manual.
            builder.Property(e => e.TcnId).HasColumnName("tcn_id").ValueGeneratedNever();
            builder.Property(e => e.TcnNombre).HasColumnName("tcn_nombre").HasMaxLength(30).IsRequired();
            builder.Property(e => e.TcnFechaCreacion).HasColumnName("tcn_fecha_creacion").HasColumnType("datetime");
            builder.Property(e => e.TcnFechaModificacion).HasColumnName("tcn_fecha_modificacion").HasColumnType("datetime");

            builder.HasIndex(e => e.TcnNombre).IsUnique().HasDatabaseName("UQ_TiposConector_Nombre");
        }
    }
}
