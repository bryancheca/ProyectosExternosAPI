using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProyectosExternosApi.Entities;

namespace ProyectosExternosApi.Data.Configurations
{
    public class AgenciaConfiguration : IEntityTypeConfiguration<Agencia>
    {
        public void Configure(EntityTypeBuilder<Agencia> builder)
        {
            builder.ToTable("tbl_Agencias", "byd");
            builder.HasKey(e => e.AgcId);

            builder.Property(e => e.AgcId).HasColumnName("agc_id").ValueGeneratedOnAdd();
            builder.Property(e => e.AgcNombre).HasColumnName("agc_nombre").HasMaxLength(100).IsRequired();
            // CK_Agencias_Estado: valores permitidos 'A' o 'I'.
            builder.Property(e => e.AgcEstado).HasColumnName("agc_estado").HasMaxLength(1).IsFixedLength().IsRequired();
            builder.Property(e => e.AgcFechaCreacion).HasColumnName("agc_fecha_creacion").HasColumnType("datetime");
            builder.Property(e => e.AgcFechaModificacion).HasColumnName("agc_fecha_modificacion").HasColumnType("datetime");
            // Auditoría de usuario: sin relación configurada (regla 12).
            builder.Property(e => e.AgcIdUsuarioCreacion).HasColumnName("agc_id_usuario_creacion");
            builder.Property(e => e.AgcIdUsuarioModificacion).HasColumnName("agc_id_usuario_modificacion");

            builder.HasIndex(e => e.AgcNombre).IsUnique().HasDatabaseName("UQ_Agencias_Nombre");
        }
    }
}
