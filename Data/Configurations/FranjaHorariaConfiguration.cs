using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProyectosExternosApi.Entities;

namespace ProyectosExternosApi.Data.Configurations
{
    public class FranjaHorariaConfiguration : IEntityTypeConfiguration<FranjaHoraria>
    {
        public void Configure(EntityTypeBuilder<FranjaHoraria> builder)
        {
            builder.ToTable("tbl_FranjasHorarias", "byd");
            builder.HasKey(e => e.FhoId);

            builder.Property(e => e.FhoId).HasColumnName("fho_id").ValueGeneratedNever();
            builder.Property(e => e.FhoNombre).HasColumnName("fho_nombre").HasMaxLength(20).IsRequired();
            // La hora de fin debe ser mayor a la de inicio (CK_FranjasHorarias_Horas).
            builder.Property(e => e.FhoHoraInicio).HasColumnName("fho_hora_inicio").HasColumnType("time(0)");
            builder.Property(e => e.FhoHoraFin).HasColumnName("fho_hora_fin").HasColumnType("time(0)");
            builder.Property(e => e.FhoFechaCreacion).HasColumnName("fho_fecha_creacion").HasColumnType("datetime");
            builder.Property(e => e.FhoFechaModificacion).HasColumnName("fho_fecha_modificacion").HasColumnType("datetime");

            builder.HasIndex(e => e.FhoNombre).IsUnique().HasDatabaseName("UQ_FranjasHorarias_Nombre");
        }
    }
}
