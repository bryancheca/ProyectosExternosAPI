using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProyectosExternosApi.Entities;

namespace ProyectosExternosApi.Data.Configurations
{
    public class RolConfiguration : IEntityTypeConfiguration<Rol>
    {
        public void Configure(EntityTypeBuilder<Rol> builder)
        {
            builder.ToTable("tbl_Roles", "byd");
            builder.HasKey(e => e.RolId);

            builder.Property(e => e.RolId).HasColumnName("rol_id").ValueGeneratedNever();
            builder.Property(e => e.RolNombre).HasColumnName("rol_nombre").HasMaxLength(30).IsRequired();
            builder.Property(e => e.RolFechaCreacion).HasColumnName("rol_fecha_creacion").HasColumnType("datetime");
            builder.Property(e => e.RolFechaModificacion).HasColumnName("rol_fecha_modificacion").HasColumnType("datetime");

            builder.HasIndex(e => e.RolNombre).IsUnique().HasDatabaseName("UQ_Roles_Nombre");
        }
    }
}
