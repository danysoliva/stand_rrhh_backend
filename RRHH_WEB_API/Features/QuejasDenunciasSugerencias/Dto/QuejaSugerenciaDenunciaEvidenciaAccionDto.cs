using System;

namespace RRHH_WEB_API.Features.QuejasDenunciasSugerencias.Dto
{
    public class QuejaSugerenciaDenunciaEvidenciaAccionDto
    {
        public int Id { get; set; }

        public int IdAccionCorrectiva { get; set; }

        public string NombreOriginal { get; set; }

        public string NombreUnico { get; set; }

        public DateTime FechaSubida { get; set; }
    }
}
