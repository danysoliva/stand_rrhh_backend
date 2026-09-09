using System;

namespace RRHH_WEB_API._Entidades
{
    /// <summary>
    /// Fila de <c>rrhh_web.audit_log</c>: historial genérico por tipo de entidad e id de negocio.
    /// </summary>
    public class AuditLog
    {
        public long Id { get; set; }
        public string TipoEntidad { get; set; }
        public long IdEntidad { get; set; }
        public DateTime FechaHora { get; set; }
        public string Accion { get; set; }
        /// <summary>Usuario / empleado que ejecutó la acción (columna <c>IdUser</c> en BD).</summary>
        public int? IdUser { get; set; }
        public int? EstadoAnteriorId { get; set; }
        public int? EstadoNuevoId { get; set; }
        public string Detalle { get; set; }
    }
}
