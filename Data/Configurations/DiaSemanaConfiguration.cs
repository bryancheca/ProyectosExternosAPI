using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProyectosExternosApi.Entities;

namespace ProyectosExternosApi.Data.Configurations
{
    public class DiaSemanaConfiguration : IEntityTypeConfiguration<DiaSemana>
    {
        public void Configure(EntityTypeBuilder<DiaSemana> builder)
        {
            builder.ToTable("tbl_DiasSemana", "byd");
            builder.HasKey(e => e.DseId);

            builder.Property(e => e.DseId).HasColumnName("dse_id").ValueGeneratedNever();
            builder.Property(e => e.DseNombre).HasColumnName("dse_nombre").HasMaxLength(15).IsRequired();
            builder.Property(e => e.DseFechaCreacion).HasColumnName("dse_fecha_creacion").HasColumnType("datetime");
            builder.Property(e => e.DseFechaModificacion).HasColumnName("dse_fecha_modificacion").HasColumnType("datetime");

            builder.HasIndex(e => e.DseNombre).IsUnique().HasDatabaseName("UQ_DiasSemana_Nombre");
        }
    }
}
