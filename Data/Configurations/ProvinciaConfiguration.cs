using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProyectosExternosApi.Entities;

namespace ProyectosExternosApi.Data.Configurations
{
    public class ProvinciaConfiguration : IEntityTypeConfiguration<Provincia>
    {
        public void Configure(EntityTypeBuilder<Provincia> builder)
        {
            builder.ToTable("tbl_Provincias", "byd");
            builder.HasKey(e => e.PrvId);

            builder.Property(e => e.PrvId).HasColumnName("prv_id").ValueGeneratedNever();
            builder.Property(e => e.PrvNombre).HasColumnName("prv_nombre").HasMaxLength(60).IsRequired();
            // CK_Provincias_Estado: valores permitidos 'A' o 'I'.
            builder.Property(e => e.PrvEstado).HasColumnName("prv_estado").HasMaxLength(1).IsFixedLength().IsRequired();
            builder.Property(e => e.PrvFechaCreacion).HasColumnName("prv_fecha_creacion").HasColumnType("datetime");
            builder.Property(e => e.PrvFechaModificacion).HasColumnName("prv_fecha_modificacion").HasColumnType("datetime");

            builder.HasIndex(e => e.PrvNombre).IsUnique().HasDatabaseName("UQ_Provincias_Nombre");
        }
    }
}
