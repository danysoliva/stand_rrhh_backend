namespace RRHH_WEB_API.Features.GestionesVarias
{
    /// <summary>Valores de <c>audit_log.TipoEntidad</c> (contrato estable para filtros e informes).</summary>
    public static class AuditLogTipoEntidad
    {
        public const string QuejaSugerenciaDenuncia = "QUEJA_SUGERENCIA_DENUNCIA";

        /// <summary><c>audit_log.IdEntidad</c> = <c>request_constancia.id</c>.</summary>
        public const string SolicitudConstancia = "SOLICITUD_CONSTANCIA";

        /// <summary><c>audit_log.IdEntidad</c> = <c>request_vacacion.id</c>.</summary>
        public const string SolicitudVacacion = "SOLICITUD_VACACION";
    }
}
