using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProyectosExternosApi.Entities;

namespace ProyectosExternosApi.Data.Configurations
{
    public class EmpresaDistribuidoraConfiguration : IEntityTypeConfiguration<EmpresaDistribuidora>
    {
        public void Configure(EntityTypeBuilder<EmpresaDistribuidora> builder)
        {
            builder.ToTable("tbl_EmpresasDistribuidoras", "byd");
            builder.HasKey(e => e.EdiId);

            builder.Property(e => e.EdiId).HasColumnName("edi_id").ValueGeneratedOnAdd();
            builder.Property(e => e.EdiNombre).HasColumnName("edi_nombre").HasMaxLength(100).IsRequired();
            builder.Property(e => e.EdiIdProvincia).HasColumnName("edi_id_provincia");
            // Valores válidos: 'A' o 'I' (CK_EmpresasDistribuidoras_Estado).
            builder.Property(e => e.EdiEstado).HasColumnName("edi_estado").HasMaxLength(1).IsFixedLength().IsRequired();
            builder.Property(e => e.EdiFechaCreacion).HasColumnName("edi_fecha_creacion").HasColumnType("datetime");
            builder.Property(e => e.EdiFechaModificacion).HasColumnName("edi_fecha_modificacion").HasColumnType("datetime");
            builder.Property(e => e.EdiIdUsuarioCreacion).HasColumnName("edi_id_usuario_creacion");
            builder.Property(e => e.EdiIdUsuarioModificacion).HasColumnName("edi_id_usuario_modificacion");

            builder.HasIndex(e => e.EdiIdProvincia).HasDatabaseName("IX_EmpresasDistribuidoras_IdProvincia");

            builder.HasOne(e => e.Provincia)
                   .WithMany()
                   .HasForeignKey(e => e.EdiIdProvincia)
                   .OnDelete(DeleteBehavior.Restrict)
                   .HasConstraintName("FK_EmpresasDistribuidoras_Provincias");
        }
    }
}
