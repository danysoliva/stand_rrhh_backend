namespace RRHH_WEB_API.Features.GestionesVarias.Dto
{
    public class QuejaSugerenciaDenunciaLogCreateDto
    {
        public long QuejaSugerenciaDenunciaId { get; set; }
        public string Accion { get; set; }
        public int? EstadoAnteriorId { get; set; }
        public int? EstadoNuevoId { get; set; }
        public int? UsuarioId { get; set; }
        public string Detalle { get; set; }
    }
}
