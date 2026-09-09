using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RRHH_WEB_API._Entidades;

namespace RRHH_WEB_API._Infraestructura.Map
{
    public class AuditLogMap
    {
        public AuditLogMap(EntityTypeBuilder<AuditLog> builder)
        {
            builder.ToTable("audit_log", "rrhh_web");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).HasColumnName("Id").HasColumnType("bigint").ValueGeneratedOnAdd();
            builder.Property(x => x.TipoEntidad).HasColumnName("TipoEntidad").HasMaxLength(50).IsRequired();
            builder.Property(x => x.IdEntidad).HasColumnName("IdEntidad").HasColumnType("bigint").IsRequired();
            builder.Property(x => x.FechaHora).HasColumnName("FechaHora").HasColumnType("datetime2(3)").IsRequired();
            builder.Property(x => x.Accion).HasColumnName("Accion").HasMaxLength(50).IsRequired();
            builder.Property(x => x.IdUser).HasColumnName("IdUser");
            builder.Property(x => x.EstadoAnteriorId).HasColumnName("EstadoAnteriorId");
            builder.Property(x => x.EstadoNuevoId).HasColumnName("EstadoNuevoId");
            builder.Property(x => x.Detalle).HasColumnName("Detalle");
        }
    }
}
