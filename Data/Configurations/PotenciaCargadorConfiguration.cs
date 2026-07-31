using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProyectosExternosApi.Entities;

namespace ProyectosExternosApi.Data.Configurations
{
    public class PotenciaCargadorConfiguration : IEntityTypeConfiguration<PotenciaCargador>
    {
        public void Configure(EntityTypeBuilder<PotenciaCargador> builder)
        {
            builder.ToTable("tbl_PotenciasCargador", "byd");
            builder.HasKey(e => e.PcaId);

            // pca_id es tinyint IDENTITY en la BDD, a diferencia de tcn_id y tfa_id que son de PK manual.
            builder.Property(e => e.PcaId).HasColumnName("pca_id").ValueGeneratedOnAdd();
            builder.Property(e => e.PcaValorKw).HasColumnName("pca_valor_kw").HasPrecision(5, 2);
            builder.Property(e => e.PcaDescripcion).HasColumnName("pca_descripcion").HasMaxLength(30).IsRequired();
            builder.Property(e => e.PcaFechaCreacion).HasColumnName("pca_fecha_creacion").HasColumnType("datetime");
            builder.Property(e => e.PcaFechaModificacion).HasColumnName("pca_fecha_modificacion").HasColumnType("datetime");
            builder.Property(e => e.PcaIdUsuarioCreacion).HasColumnName("pca_id_usuario_creacion");
            builder.Property(e => e.PcaIdUsuarioModificacion).HasColumnName("pca_id_usuario_modificacion");

            builder.HasIndex(e => e.PcaValorKw).IsUnique().HasDatabaseName("UQ_PotenciasCargador_ValorKw");
        }
    }
}
