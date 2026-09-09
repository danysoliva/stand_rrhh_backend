using System;
using System.Collections.Generic;

namespace RRHH_WEB_API.Features.QuejasDenunciasSugerencias.Dto
{
    public class QuejaSugerenciaDenunciaAccionCorrectivaDto
    {
        public int Id { get; set; }

        public int IdQuejaSugerenciaDenuncia { get; set; }

        public string DescripcionAccion { get; set; }

        public DateTime FechaImplementacion { get; set; }

        public int? IdUsuarioResponsable { get; set; }

        public List<QuejaSugerenciaDenunciaEvidenciaAccionDto> Evidencias { get; set; } = new List<QuejaSugerenciaDenunciaEvidenciaAccionDto>();
    }
}
