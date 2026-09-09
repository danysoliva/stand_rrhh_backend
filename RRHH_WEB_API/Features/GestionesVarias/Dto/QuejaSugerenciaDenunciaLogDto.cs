using System;

namespace RRHH_WEB_API.Features.GestionesVarias.Dto
{
    public class QuejaSugerenciaDenunciaLogDto
    {
        public long Id { get; set; }
        public long QuejaSugerenciaDenunciaId { get; set; }
        public DateTime FechaHora { get; set; }
        public string Accion { get; set; }
        public int? EstadoAnteriorId { get; set; }
        public int? EstadoNuevoId { get; set; }
        public int? UsuarioId { get; set; }
        /** Nombre del empleado (tabla Employee) cuando hay UsuarioId. */
        public string UsuarioNombre { get; set; }
        public string Detalle { get; set; }
    }
}
