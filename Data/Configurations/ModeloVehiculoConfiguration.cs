using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProyectosExternosApi.Entities;

namespace ProyectosExternosApi.Data.Configurations
{
    public class ModeloVehiculoConfiguration : IEntityTypeConfiguration<ModeloVehiculo>
    {
        public void Configure(EntityTypeBuilder<ModeloVehiculo> builder)
        {
            builder.ToTable("tbl_ModelosVehiculo", "byd");
            builder.HasKey(e => e.MveId);

            builder.Property(e => e.MveId).HasColumnName("mve_id").ValueGeneratedOnAdd();
            builder.Property(e => e.MveNombre).HasColumnName("mve_nombre").HasMaxLength(60).IsRequired();
            builder.Property(e => e.MveSegmento).HasColumnName("mve_segmento").HasMaxLength(30);
            // CK_ModelosVehiculo_TipoPropulsion: valores permitidos 'BEV', 'PHEV'.
            builder.Property(e => e.MveTipoPropulsion).HasColumnName("mve_tipo_propulsion").HasMaxLength(10).IsRequired();
            // CK_ModelosVehiculo_Estado: valores permitidos 'A', 'I'.
            builder.Property(e => e.MveEstado).HasColumnName("mve_estado").HasMaxLength(1).IsFixedLength().IsRequired();
            builder.Property(e => e.MveFechaCreacion).HasColumnName("mve_fecha_creacion").HasColumnType("datetime");
            builder.Property(e => e.MveFechaModificacion).HasColumnName("mve_fecha_modificacion").HasColumnType("datetime");
            builder.Property(e => e.MveIdUsuarioCreacion).HasColumnName("mve_id_usuario_creacion");
            builder.Property(e => e.MveIdUsuarioModificacion).HasColumnName("mve_id_usuario_modificacion");

            builder.HasIndex(e => e.MveNombre).IsUnique().HasDatabaseName("UQ_ModelosVehiculo_Nombre");
        }
    }
}
