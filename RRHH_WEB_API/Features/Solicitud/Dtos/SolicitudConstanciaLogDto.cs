using System;

namespace RRHH_WEB_API.Features.Solicitud.Dtos
{
    public class SolicitudConstanciaLogDto
    {
        public long Id { get; set; }
        public int SolicitudConstanciaId { get; set; }
        public DateTime FechaHora { get; set; }
        public string Accion { get; set; }
        public int? EstadoAnteriorId { get; set; }
        /** Nombre en <c>rrhh_web.request_state</c> para <see cref="EstadoAnteriorId"/>. */
        public string EstadoAnteriorNombre { get; set; }
        public int? EstadoNuevoId { get; set; }
        /** Nombre en <c>rrhh_web.request_state</c> para <see cref="EstadoNuevoId"/>. */
        public string EstadoNuevoNombre { get; set; }
        public int? UsuarioId { get; set; }
        public string UsuarioNombre { get; set; }
        public string Detalle { get; set; }
    }
}
