using FluentFTP;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using RRHH_WEB_API._Common;
using RRHH_WEB_API._Entidades;
using RRHH_WEB_API._Entidades.QuejasSugerenciasDenuncias;
using RRHH_WEB_API._Infraestructura;
using RRHH_WEB_API.Features.GestionesVarias;
using RRHH_WEB_API.Features.QuejasDenunciasSugerencias.Dto;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace RRHH_WEB_API.Features.QuejasDenunciasSugerencias
{
    public class QuejasDenunciasSugerenciasService
    {
        private readonly ACS_DBContext _acsDbContext;
        private readonly IConfiguration _configuration;

        public QuejasDenunciasSugerenciasService(ACS_DBContext acsDbContext, IConfiguration configuration)
        {
            _acsDbContext = acsDbContext;
            _configuration = configuration;
        }

        public async Task<Response<bool>> GuardarAccionCorrectivaYCompletar(
            QuejaSugerenciaDenunciaAccionCorrectivaCreateDto dto,
            IReadOnlyList<IFormFile> archivos,
            int usuarioEmpleadoId)
        {
            try
            {
                if (dto == null)
                    return Response<bool>.Validation("Datos de acción correctiva no enviados.");

                if (dto.IdQuejaSugerenciaDenuncia <= 0)
                    return Response<bool>.Validation("Identificador de registro inválido.");

                if (string.IsNullOrWhiteSpace(dto.DescripcionAccion))
                    return Response<bool>.Validation("La descripción de la acción correctiva es obligatoria.");

                var queja = await _acsDbContext.QuejaSugerenciaDenuncia
                    .FirstOrDefaultAsync(q => q.Id == dto.IdQuejaSugerenciaDenuncia);

                if (queja == null)
                    return Response<bool>.Validation("Registro de queja/sugerencia/denuncia no encontrado.");

                var estadoExiste = await _acsDbContext.QuejaSugerenciaDenunciaState
                    .AsNoTracking()
                    .AnyAsync(s => s.Id == dto.EstadoCompletadoId);

                if (!estadoExiste)
                    return Response<bool>.Validation("El estado de cierre seleccionado no existe.");

                var ahora = FechaHoraLocalCentroamerica();
                int estadoAnteriorId = queja.StateId;

                var accion = new QuejaSugerenciaDenunciaAccionCorrectiva
                {
                    IdQuejaSugerenciaDenuncia = dto.IdQuejaSugerenciaDenuncia,
                    DescripcionAccion = dto.DescripcionAccion.Trim(),
                    FechaImplementacion = dto.FechaImplementacion ?? ahora,
                    IdUsuarioResponsable = usuarioEmpleadoId > 0 ? usuarioEmpleadoId : (int?)null,
                    Enable = true,
                };

                _acsDbContext.QuejaSugerenciaDenunciaAccionCorrectiva.Add(accion);
                await _acsDbContext.SaveChangesAsync();

                if (archivos != null)
                {
                    foreach (var archivo in archivos)
                    {
                        if (archivo == null || archivo.Length == 0)
                            continue;

                        var nombreUnico = GenerarNombreUnico(archivo.FileName);
                        var rutaFtp = await SubirArchivoAFtp(archivo, nombreUnico);

                        _acsDbContext.QuejaSugerenciaDenunciaEvidenciaAccion.Add(new QuejaSugerenciaDenunciaEvidenciaAccion
                        {
                            IdAccionCorrectiva = accion.Id,
                            RutaArchivo = rutaFtp,
                            NombreOriginal = archivo.FileName,
                            NombreUnico = nombreUnico,
                            FechaSubida = ahora,
                        });
                    }
                }

                queja.StateId = dto.EstadoCompletadoId;
                queja.LastModification = ahora;

                AgregarLogQuejaSugerenciaDenuncia(
                    queja.Id,
                    "ACCION_CORRECTIVA_REGISTRADA",
                    estadoAnteriorId,
                    dto.EstadoCompletadoId,
                    usuarioEmpleadoId,
                    System.Text.Json.JsonSerializer.Serialize(new
                    {
                        accionCorrectivaId = accion.Id,
                        descripcionAccion = accion.DescripcionAccion,
                        cantidadEvidencias = archivos?.Count(f => f != null && f.Length > 0) ?? 0,
                    }));

                AgregarLogQuejaSugerenciaDenuncia(
                    queja.Id,
                    "ESTADO_CAMBIADO_MANUAL",
                    estadoAnteriorId,
                    dto.EstadoCompletadoId,
                    usuarioEmpleadoId,
                    null);

                _acsDbContext.QuejaSugerenciaDenuncia.Update(queja);
                await _acsDbContext.SaveChangesAsync();

                return Response<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Response<bool>.Validation(ex.Message);
            }
        }

        public async Task<Response<List<QuejaSugerenciaDenunciaAccionCorrectivaDto>>> ObtenerAccionesCorrectivasPorQueja(int idQueja)
        {
            try
            {
                var existe = await _acsDbContext.QuejaSugerenciaDenuncia
                    .AsNoTracking()
                    .AnyAsync(q => q.Id == idQueja);

                if (!existe)
                    return Response<List<QuejaSugerenciaDenunciaAccionCorrectivaDto>>.Validation("Registro no encontrado.");

                var acciones = await _acsDbContext.QuejaSugerenciaDenunciaAccionCorrectiva
                    .AsNoTracking()
                    .Where(a => a.IdQuejaSugerenciaDenuncia == idQueja && a.Enable)
                    .OrderByDescending(a => a.FechaImplementacion)
                    .Select(a => new QuejaSugerenciaDenunciaAccionCorrectivaDto
                    {
                        Id = a.Id,
                        IdQuejaSugerenciaDenuncia = a.IdQuejaSugerenciaDenuncia,
                        DescripcionAccion = a.DescripcionAccion,
                        FechaImplementacion = a.FechaImplementacion,
                        IdUsuarioResponsable = a.IdUsuarioResponsable,
                        Evidencias = a.Evidencias
                            .OrderByDescending(e => e.FechaSubida)
                            .Select(e => new QuejaSugerenciaDenunciaEvidenciaAccionDto
                            {
                                Id = e.Id,
                                IdAccionCorrectiva = e.IdAccionCorrectiva,
                                NombreOriginal = e.NombreOriginal,
                                NombreUnico = e.NombreUnico,
                                FechaSubida = e.FechaSubida,
                            })
                            .ToList(),
                    })
                    .ToListAsync();

                return Response<List<QuejaSugerenciaDenunciaAccionCorrectivaDto>>.Success(acciones);
            }
            catch (Exception ex)
            {
                return Response<List<QuejaSugerenciaDenunciaAccionCorrectivaDto>>.Validation(ex.Message);
            }
        }

        public async Task<Response<DescargarEvidenciaResultDto>> ObtenerEvidenciaParaDescarga(int idEvidencia)
        {
            try
            {
                var evidencia = await _acsDbContext.QuejaSugerenciaDenunciaEvidenciaAccion
                    .AsNoTracking()
                    .FirstOrDefaultAsync(e => e.Id == idEvidencia);

                if (evidencia == null)
                    return Response<DescargarEvidenciaResultDto>.Validation("Evidencia no encontrada.");

                if (string.IsNullOrWhiteSpace(evidencia.RutaArchivo))
                    return Response<DescargarEvidenciaResultDto>.Validation("La evidencia no tiene ruta de archivo.");

                byte[] bytes;

                if (evidencia.RutaArchivo.StartsWith("ftp://", StringComparison.OrdinalIgnoreCase))
                {
                    bytes = await DescargarDesdeFtp(evidencia.RutaArchivo);
                }
                else if (File.Exists(evidencia.RutaArchivo))
                {
                    bytes = await File.ReadAllBytesAsync(evidencia.RutaArchivo);
                }
                else
                {
                    return Response<DescargarEvidenciaResultDto>.Validation("No se encontró el archivo en el servidor.");
                }

                if (bytes == null || bytes.Length == 0)
                    return Response<DescargarEvidenciaResultDto>.Validation("No se pudo leer el archivo.");

                var nombre = string.IsNullOrWhiteSpace(evidencia.NombreOriginal)
                    ? evidencia.NombreUnico
                    : evidencia.NombreOriginal;

                return Response<DescargarEvidenciaResultDto>.Success(new DescargarEvidenciaResultDto
                {
                    Bytes = bytes,
                    ContentType = ObtenerContentType(nombre),
                    NombreArchivo = nombre,
                });
            }
            catch (Exception ex)
            {
                return Response<DescargarEvidenciaResultDto>.Validation(ex.Message);
            }
        }

        private async Task<string> SubirArchivoAFtp(IFormFile archivo, string nombreUnico)
        {
            var host = _configuration["FtpConfiguration:Host"] ?? "10.50.11.26";
            var basePath = _configuration["FtpConfiguration:QuejasBasePath"] ?? "/RRHH/Quejas_Sugerencias_Denuncias/";
            var user = _configuration["FtpConfiguration:Username"];
            var pass = _configuration["FtpConfiguration:Password"];

            if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(pass))
                throw new InvalidOperationException("Credenciales FTP no configuradas.");

            var remotePath = $"{basePath.TrimEnd('/')}/{nombreUnico}";

            using (var client = new AsyncFtpClient(host, user, pass))
            {
                await client.Connect();

                using (var stream = archivo.OpenReadStream())
                {
                    var status = await client.UploadStream(stream, remotePath, createRemoteDir: true);
                    if (status != FtpStatus.Success)
                        throw new InvalidOperationException("No se pudo subir el archivo al FTP.");
                }
            }

            return $"ftp://{host}{remotePath}";
        }

        private async Task<byte[]> DescargarDesdeFtp(string ftpPath)
        {
            Uri ftpUri = new Uri(ftpPath);
            string host = ftpUri.Host;
            string path = ftpUri.AbsolutePath;

            string user = _configuration["FtpConfiguration:Username"];
            string pass = _configuration["FtpConfiguration:Password"];

            using (var client = new AsyncFtpClient(host, user, pass))
            {
                await client.Connect();

                using (var ms = new MemoryStream())
                {
                    bool success = await client.DownloadStream(ms, path);
                    if (success)
                        return ms.ToArray();
                }
            }

            return null;
        }

        private static string GenerarNombreUnico(string nombreOriginal)
        {
            var ext = Path.GetExtension(nombreOriginal ?? string.Empty);
            if (string.IsNullOrEmpty(ext))
                ext = string.Empty;

            var baseName = $"{Guid.NewGuid():N}{ext}";
            return baseName.Length <= 50 ? baseName : baseName.Substring(0, 50);
        }

        private static string ObtenerContentType(string nombreArchivo)
        {
            var ext = Path.GetExtension(nombreArchivo)?.ToLowerInvariant();
            switch (ext)
            {
                case ".pdf": return "application/pdf";
                case ".png": return "image/png";
                case ".jpg":
                case ".jpeg": return "image/jpeg";
                case ".gif": return "image/gif";
                case ".doc": return "application/msword";
                case ".docx": return "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                case ".xls": return "application/vnd.ms-excel";
                case ".xlsx": return "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                default: return "application/octet-stream";
            }
        }

        private void AgregarLogQuejaSugerenciaDenuncia(long quejaSugerenciaDenunciaId, string accion, int? estadoAnteriorId, int? estadoNuevoId, int? usuarioId, string detalle)
        {
            _acsDbContext.AuditLog.Add(new AuditLog
            {
                TipoEntidad = AuditLogTipoEntidad.QuejaSugerenciaDenuncia,
                IdEntidad = quejaSugerenciaDenunciaId,
                FechaHora = FechaHoraLocalCentroamerica(),
                Accion = accion,
                EstadoAnteriorId = estadoAnteriorId,
                EstadoNuevoId = estadoNuevoId,
                IdUser = usuarioId,
                Detalle = detalle,
            });
        }

        private static DateTime FechaHoraLocalCentroamerica()
        {
            foreach (var zoneId in new[] { "Central America Standard Time", "America/Tegucigalpa" })
            {
                try
                {
                    var tz = TimeZoneInfo.FindSystemTimeZoneById(zoneId);
                    return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, tz);
                }
                catch (TimeZoneNotFoundException)
                {
                }
            }

            return DateTime.Now;
        }
    }
}
