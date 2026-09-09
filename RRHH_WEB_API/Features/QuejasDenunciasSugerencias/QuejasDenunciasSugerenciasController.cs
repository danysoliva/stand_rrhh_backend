using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using RRHH_WEB_API._Common;
using RRHH_WEB_API.Features.QuejasDenunciasSugerencias.Dto;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RRHH_WEB_API.Features.QuejasDenunciasSugerencias
{
    [ApiController]
    [Route("api-rrhh/[controller]")]
    public class QuejasDenunciasSugerenciasController : ControllerBase
    {
        private readonly QuejasDenunciasSugerenciasService _service;

        public QuejasDenunciasSugerenciasController(QuejasDenunciasSugerenciasService service)
        {
            _service = service;
        }

        [HttpPost("guardarAccionCorrectivaYCompletar")]
        [Authorize]
        public async Task<IActionResult> GuardarAccionCorrectivaYCompletar()
        {
            IActionResult userResponse = this.GetClaim("EmpleadoId", out int empleadoId);
            if (empleadoId == 0)
                return userResponse;

            IFormCollection form = await Request.ReadFormAsync();

            if (!form.ContainsKey("dto"))
                return this.ActionResultFrom(Response<bool>.Validation("No se enviaron los datos de la acción correctiva."));

            var jsonSettings = new JsonSerializerSettings
            {
                ContractResolver = new CamelCasePropertyNamesContractResolver(),
            };
            var dto = JsonConvert.DeserializeObject<QuejaSugerenciaDenunciaAccionCorrectivaCreateDto>(form["dto"], jsonSettings);
            var archivos = form.Files?.ToList() ?? new List<IFormFile>();

            var response = await _service.GuardarAccionCorrectivaYCompletar(dto, archivos, empleadoId);
            return this.ActionResultFrom(response);
        }

        [HttpGet("obtenerAccionesCorrectivas/{idQueja}")]
        [Authorize]
        public async Task<IActionResult> ObtenerAccionesCorrectivas(int idQueja)
        {
            var response = await _service.ObtenerAccionesCorrectivasPorQueja(idQueja);
            return this.ActionResultFrom(response);
        }

        [HttpGet("descargarEvidencia/{idEvidencia}")]
        [Authorize]
        public async Task<IActionResult> DescargarEvidencia(int idEvidencia)
        {
            var response = await _service.ObtenerEvidenciaParaDescarga(idEvidencia);

            if (!response.Ok || response.Data == null)
                return this.ActionResultFrom(response);

            return File(response.Data.Bytes, response.Data.ContentType, response.Data.NombreArchivo);
        }
    }
}
