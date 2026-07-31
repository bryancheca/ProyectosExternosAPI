using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProyectosExternosApi.Entities;

namespace ProyectosExternosApi.Data.Configurations
{
    public class MarcaCargadorConfiguration : IEntityTypeConfiguration<MarcaCargador>
    {
        public void Configure(EntityTypeBuilder<MarcaCargador> builder)
        {
            builder.ToTable("tbl_MarcasCargador", "byd");
            builder.HasKey(e => e.McaId);

            builder.Property(e => e.McaId).HasColumnName("mca_id").ValueGeneratedOnAdd();
            builder.Property(e => e.McaNombre).HasColumnName("mca_nombre").HasMaxLength(60).IsRequired();
            // CK_MarcasCargador_Estado: valores permitidos 'A', 'I'.
            builder.Property(e => e.McaEstado).HasColumnName("mca_estado").HasMaxLength(1).IsFixedLength().IsRequired();
            builder.Property(e => e.McaFechaCreacion).HasColumnName("mca_fecha_creacion").HasColumnType("datetime");
            builder.Property(e => e.McaFechaModificacion).HasColumnName("mca_fecha_modificacion").HasColumnType("datetime");
            builder.Property(e => e.McaIdUsuarioCreacion).HasColumnName("mca_id_usuario_creacion");
            builder.Property(e => e.McaIdUsuarioModificacion).HasColumnName("mca_id_usuario_modificacion");

            builder.HasIndex(e => e.McaNombre).IsUnique().HasDatabaseName("UQ_MarcasCargador_Nombre");
        }
    }
}
