using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProyectosExternosApi.Entities;

namespace ProyectosExternosApi.Data.Configurations
{
    public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
    {
        public void Configure(EntityTypeBuilder<Usuario> builder)
        {
            builder.ToTable("tbl_Usuarios", "byd");
            builder.HasKey(e => e.UsrId);

            builder.Property(e => e.UsrId).HasColumnName("usr_id").ValueGeneratedOnAdd();
            builder.Property(e => e.UsrIdRol).HasColumnName("usr_id_rol");
            builder.Property(e => e.UsrNombreUsuario).HasColumnName("usr_nombre_usuario").HasMaxLength(50).IsRequired();
            builder.Property(e => e.UsrCorreoElectronico).HasColumnName("usr_correo_electronico").HasMaxLength(150).IsRequired();
            builder.Property(e => e.UsrPasswordHash).HasColumnName("usr_password_hash").HasMaxLength(256).IsRequired();
            // CK_Usuarios_Estado: valores permitidos 'A' o 'I'.
            builder.Property(e => e.UsrEstado).HasColumnName("usr_estado").HasMaxLength(1).IsFixedLength().IsRequired();
            builder.Property(e => e.UsrFechaCreacion).HasColumnName("usr_fecha_creacion").HasColumnType("datetime");
            builder.Property(e => e.UsrFechaModificacion).HasColumnName("usr_fecha_modificacion").HasColumnType("datetime");
            // Auditoría de usuario: escalares sin relación, aunque la BDD tenga FK a tbl_Usuarios (regla 12).
            builder.Property(e => e.UsrIdUsuarioCreacion).HasColumnName("usr_id_usuario_creacion");
            builder.Property(e => e.UsrIdUsuarioModificacion).HasColumnName("usr_id_usuario_modificacion");

            builder.HasIndex(e => e.UsrCorreoElectronico).IsUnique().HasDatabaseName("UQ_Usuarios_Correo");
            builder.HasIndex(e => e.UsrNombreUsuario).IsUnique().HasDatabaseName("UQ_Usuarios_NombreUsuario");

            builder.HasOne(e => e.Rol)
                   .WithMany()
                   .HasForeignKey(e => e.UsrIdRol)
                   .OnDelete(DeleteBehavior.Restrict)
                   .HasConstraintName("FK_Usuarios_Roles");
        }
    }
}
