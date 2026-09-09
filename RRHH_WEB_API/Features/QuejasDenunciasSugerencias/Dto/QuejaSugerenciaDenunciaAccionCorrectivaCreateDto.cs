using System;

namespace RRHH_WEB_API.Features.QuejasDenunciasSugerencias.Dto
{
    public class QuejaSugerenciaDenunciaAccionCorrectivaCreateDto
    {
        public int IdQuejaSugerenciaDenuncia { get; set; }

        public string DescripcionAccion { get; set; }

        public int EstadoCompletadoId { get; set; }

        public DateTime? FechaImplementacion { get; set; }
    }
}
