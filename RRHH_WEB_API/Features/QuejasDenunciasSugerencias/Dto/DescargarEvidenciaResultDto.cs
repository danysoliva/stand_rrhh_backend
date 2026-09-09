namespace RRHH_WEB_API.Features.QuejasDenunciasSugerencias.Dto
{
    public class DescargarEvidenciaResultDto
    {
        public byte[] Bytes { get; set; }

        public string ContentType { get; set; }

        public string NombreArchivo { get; set; }
    }
}
