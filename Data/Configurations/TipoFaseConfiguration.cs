using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProyectosExternosApi.Entities;

namespace ProyectosExternosApi.Data.Configurations
{
    public class TipoFaseConfiguration : IEntityTypeConfiguration<TipoFase>
    {
        public void Configure(EntityTypeBuilder<TipoFase> builder)
        {
            builder.ToTable("tbl_TiposFase", "byd");
            builder.HasKey(e => e.TfaId);

            // tfa_id es tinyint sin IDENTITY: catálogo cerrado de PK manual.
            builder.Property(e => e.TfaId).HasColumnName("tfa_id").ValueGeneratedNever();
            builder.Property(e => e.TfaNombre).HasColumnName("tfa_nombre").HasMaxLength(20).IsRequired();
            builder.Property(e => e.TfaFechaCreacion).HasColumnName("tfa_fecha_creacion").HasColumnType("datetime");
            builder.Property(e => e.TfaFechaModificacion).HasColumnName("tfa_fecha_modificacion").HasColumnType("datetime");

            builder.HasIndex(e => e.TfaNombre).IsUnique().HasDatabaseName("UQ_TiposFase_Nombre");
        }
    }
}
