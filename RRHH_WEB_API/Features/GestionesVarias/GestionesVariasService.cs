using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RRHH_WEB_API._Common;
using RRHH_WEB_API._Entidades;
using RRHH_WEB_API._Entidades.QuejasSugerenciasDenuncias;
using RRHH_WEB_API._Infraestructura;
using RRHH_WEB_API.Features.Email;
using RRHH_WEB_API.Features.GestionesVarias.Dto;
using RRHH_WEB_API.Features.GestionesVarias.Dtos;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace RRHH_WEB_API.Features.GestionesVarias
{
    public class GestionesVariasService
    {
        private readonly RRHH_DBContext rrhh_Web_DBContext;
        private readonly ACS_DBContext _acs_DBContext;
        private readonly EmailService emailService;


        private readonly DbSet<AutorizacionDeduccionPlanilla> _autorizacionDeduccionPlanillasInstance;
        private readonly DbSet<AutorizacionDeduccionPlanillaEstado> _autorizacionDeduccionPlanillasEstadoInstance;
        private readonly DbSet<Employee> _employeeInstance;
        private readonly DbSet<Department> _departmentInstance;
        private readonly DbSet<PlazaVacante> _plazaVacanteInstance;
        private readonly DbSet<PlazaVacanteAdjunto> _plazaVacanteAdjuntoInstance;
        private readonly DbSet<PlazaVacantePostulante> _plazaVacantePostulanteInstance;
        private readonly DbSet<QuejaSugerenciaDenuncia> _quejaSugerenciaDenunciaInstance;
        private readonly DbSet<QuejaSugerenciaDenunciaState> _quejaSugerenciaStateInstance;
        private readonly DbSet<QuejaSugerenciaDenunciaType> _quejaSugerenciaTypeInstance;
        private readonly DbSet<AuditLog> _auditLogInstance;
        private readonly DbSet<PayslipLine> _payslipLineInstance;
        private readonly DbSet<PayslipRun> _payslipRunInstance;
        private readonly DbSet<Contract> _contractInstance;
        private readonly IWebHostEnvironment _enviroment;


        public GestionesVariasService(RRHH_DBContext rrhh_DBContext, IWebHostEnvironment environment,ACS_DBContext acs_DBContext,EmailService _emailService)
        {
            rrhh_Web_DBContext = rrhh_DBContext;
            _acs_DBContext = acs_DBContext;
            emailService = _emailService;


            _autorizacionDeduccionPlanillasInstance = acs_DBContext.AutorizacionDeduccionPlanilla;
            _autorizacionDeduccionPlanillasEstadoInstance = acs_DBContext.AutorizacionDeduccionPlanillaEstado;

            _employeeInstance = rrhh_DBContext.Employee;
            _departmentInstance = rrhh_DBContext.Department;
            _plazaVacanteInstance = acs_DBContext.PlazaVacantes;
            _plazaVacanteAdjuntoInstance = _acs_DBContext.PlazaVacanteAdjuntos;
            _plazaVacantePostulanteInstance = _acs_DBContext.PlazaVacantePostulantes;
            _quejaSugerenciaDenunciaInstance = _acs_DBContext.QuejaSugerenciaDenuncia;
            _quejaSugerenciaStateInstance = _acs_DBContext.QuejaSugerenciaDenunciaState;
            _quejaSugerenciaTypeInstance = _acs_DBContext.QuejaSugerenciaDenunciaType;
            _auditLogInstance = _acs_DBContext.AuditLog;
            _contractInstance = rrhh_DBContext.Contract;
            _payslipRunInstance = rrhh_DBContext.PayslipRun;
            _payslipLineInstance = rrhh_DBContext.PayslipLine;
            _enviroment = environment;

        }

        #region Deducciones

        public Response<bool> GuardarDeduccion(ParamsDeduccionPlanillaDto paramsDeduccionplanilla)
        {
            try
            {
                AutorizacionDeduccionPlanilla deduccionPlanilla = new AutorizacionDeduccionPlanilla();


                if (paramsDeduccionplanilla.FechaDeduccion != null)
                {

                    var tasa = ObtenerTasaDeCambio(paramsDeduccionplanilla.EmployeeId);

                    deduccionPlanilla.EmployeeId = paramsDeduccionplanilla.EmployeeId;
                    deduccionPlanilla.Monto = paramsDeduccionplanilla.Monto;
                    deduccionPlanilla.FechaDeduccion = Convert.ToDateTime(paramsDeduccionplanilla.FechaDeduccion);
                    deduccionPlanilla.FechaCreacion = DateTime.Now;
                    deduccionPlanilla.Enable = true;
                    deduccionPlanilla.EstadoId = 1;
                    deduccionPlanilla.UsuarioCreacionId = paramsDeduccionplanilla.UsuarioCreacionId;
                    deduccionPlanilla.Concepto = paramsDeduccionplanilla.Concepto;
                    deduccionPlanilla.Currency = paramsDeduccionplanilla.Currency;
                    deduccionPlanilla.TasaCambio = tasa;

                    _autorizacionDeduccionPlanillasInstance.Add(deduccionPlanilla);
                    _acs_DBContext.SaveChanges();

                    return Response<bool>.Success(true);
                }
                else
                {
                    return Response<bool>.Success(false);

                }
            }
            catch (Exception ex)
            {
                return Response<bool>.Validation(ex.Message);
            }
        }

        public Response<List<EmpleadoDto>> GetEmployees()
        {
            try
            {

                var empleados = _employeeInstance.AsQueryable()
                    //.Where(r => r..Active == true)
                    .Where(r => r.Active == true)
                    .Select(x => new EmpleadoDto
                    {
                        Id = x.Id,
                        Name = x.Name,
                        Barcode = x.BarCode
                    }).ToList();


                return Response<List<EmpleadoDto>>.Success(empleados);
            }
            catch (Exception ex)
            {
                return Response<List<EmpleadoDto>>.Validation(ex.Message);
            }
        }


        public Response<List<DeduccionDto>> ObtenerDeducciones()
        {
            try
            {

                //====================Codigo Anterior====================
                //var deducciones = _autorizacionDeduccionPlanillasInstance.AsQueryable().Where(f => f.Enable == true)
                //    .Select(x => new DeduccionDto
                //    {
                //        Id = x.Id,
                //        //NombreEmpleado = empleados.FirstOrDefault(f => f.Id == x.EmployeeId).Name,
                //        //Barcode = x.Empleado.BarCode,
                //        FechaDeduccion = x.FechaDeduccion,
                //        FechaCreacion = x.FechaCreacion,
                //        Concepto = x.Concepto,
                //        Estado = x.EstadoDeduccionPorPlanilla.Descripcion,
                //        Monto = x.Monto,
                //        Currency = x.Currency
                //    }).ToList().OrderByDescending(c => c.Id).ToList();
                //====================================================


                // PASO 1: Traer las deducciones a memoria primero (solo los datos crudos de esa tabla)
                var deduccionesList = _autorizacionDeduccionPlanillasInstance.AsQueryable().AsNoTracking()
                    .Where(f => f.Enable == true)
                    .OrderByDescending(c => c.Id)
                    .ToList(); // <--- Aquí se ejecuta el SQL de deducciones

                // PASO 2: Obtener los IDs de los empleados que necesitamos
                var empleadoIds = deduccionesList.Select(d => d.EmployeeId).Distinct().ToList();

                // PASO 3: Traer solo los empleados necesarios (SQL separado) y ponerlos en un Diccionario para búsqueda rápida
                var empleadosDiccionario = _employeeInstance.AsQueryable().AsNoTracking()
                    .Where(e => empleadoIds.Contains(e.Id))
                    .Select(e => new { e.Id, e.Name, e.BarCode })
                    .ToDictionary(e => e.Id); // <--- Aquí se ejecuta el SQL de empleados

                // PASO 4: Unir los datos en memoria (C#)
                var deducciones = deduccionesList.Select(x => {
                    // Intentamos buscar el empleado en el diccionario
                    var existeEmpleado = empleadosDiccionario.TryGetValue(x.EmployeeId, out var emp);

                    return new DeduccionDto
                    {
                        Id = x.Id,
                        NombreEmpleado = existeEmpleado ? emp.Name : "No Encontrado",
                        Barcode = existeEmpleado ? emp.BarCode : "",
                        FechaDeduccion = x.FechaDeduccion,
                        FechaCreacion = x.FechaCreacion,
                        Concepto = x.Concepto,
                        Estado = _autorizacionDeduccionPlanillasEstadoInstance.AsQueryable().FirstOrDefault(d=> d.Id == x.EstadoId)?.Descripcion,
                        Monto = x.Monto,
                        Currency = x.Currency
                    };
                }).ToList();


                return Response<List<DeduccionDto>>.Success(deducciones);
            }
            catch (Exception ex)
            {
                return Response<List<DeduccionDto>>.Validation(ex.Message);
            }
        }



        public Response<DeduccionNewFormatDto> ImprimirFormatoDeduccionPorPlanilla(int deduccion_id)
        {
            try
            {
                var empleado_id = _autorizacionDeduccionPlanillasInstance.AsQueryable().AsNoTracking()
                    .FirstOrDefault(u=> u.Id==deduccion_id).EmployeeId;

                var empleado = _employeeInstance.AsQueryable().AsNoTracking().FirstOrDefault(u => u.Id == empleado_id);
                var contrato = _contractInstance.AsQueryable().AsNoTracking().FirstOrDefault(u => u.EmployeeId == empleado_id);


                var deduccion = _autorizacionDeduccionPlanillasInstance.AsQueryable().AsNoTracking()
                    .Where(t => t.Id == deduccion_id)
                    .Select(x => new DeduccionNewFormatDto
                    {
                        Id = x.Id,
                        NombreEmpleado = empleado.Name,
                        Barcode = empleado.BarCode,
                        FechaDeduccion = x.FechaDeduccion,
                        FechaCreacion = x.FechaCreacion,
                        Identidad = empleado.IdentificationId,
                        Concepto = x.Concepto,
                        Currency=x.Currency==null ? "" :x.Currency,
                        Estado = x.EstadoDeduccionPorPlanilla.Descripcion,
                        Monto = x.Monto,
                       FechaIngreso= contrato.DateStart ?? DateTime.Now
                    }).OrderByDescending(c => c.Id).FirstOrDefault();

                if (deduccion != null)
                {
                    var deduccionRegistro = _autorizacionDeduccionPlanillasInstance.AsQueryable().AsNoTracking()
                    .Where(t => t.Id == deduccion_id).FirstOrDefault();

                    if (deduccionRegistro.EstadoId != 2)
                    {
                        deduccionRegistro.EstadoId = 2;
                        _autorizacionDeduccionPlanillasInstance.Update(deduccionRegistro);
                        _acs_DBContext.SaveChanges();

                    }

                    return Response<DeduccionNewFormatDto>.Success(deduccion);
                }
                else
                {
                    return Response<DeduccionNewFormatDto>.Validation("No se encontro documento");
                }
            }
            catch (Exception ex)
            {
                return Response<DeduccionNewFormatDto>.Validation(ex.Message);
            }
        }

        private decimal ObtenerTasaDeCambio(int employeeId)
        {
            PayslipRun payslipRun = _payslipRunInstance.AsQueryable().AsNoTracking()
                                        .Where(x => x.Payslip.EmployeeId == employeeId)
                                        .OrderByDescending(x => x.Id)
                                        .FirstOrDefault();

            return (payslipRun.IsNotNull() && payslipRun.CurrencyId == 2) ? payslipRun.Rate : 1;
        }

        public Response<List<DeduccionDto>> EliminarDeduccion(int deduccionId)
        {
            try
            {

                var deduccion = _autorizacionDeduccionPlanillasInstance.AsQueryable().AsNoTracking().FirstOrDefault(g => g.Id == deduccionId);

                deduccion.Enable = false;

                _autorizacionDeduccionPlanillasInstance.Update(deduccion);
                _acs_DBContext.SaveChanges();


                var empleados = _employeeInstance.AsQueryable().AsNoTracking().ToList();


                var deducciones = _autorizacionDeduccionPlanillasInstance.AsQueryable().AsNoTracking().Where(f => f.Enable == true).ToList();
                 
                 var deduccionfinal= deducciones
                    .Select(x => new DeduccionDto
                     {
                         Id = x.Id,
                         NombreEmpleado = empleados.FirstOrDefault(d => d.Id == x.EmployeeId)?.Name ?? "No Encontrado",
                        //NombreEmpleado = x.Empleado.Name,
                        Barcode = empleados.FirstOrDefault(d => d.Id == x.EmployeeId)?.BarCode ?? "No Encontrado",
                        FechaDeduccion = x.FechaDeduccion,
                         FechaCreacion = x.FechaCreacion,
                         Concepto = x.Concepto,
                        Estado = _autorizacionDeduccionPlanillasEstadoInstance.AsQueryable().FirstOrDefault(d => d.Id == x.EstadoId)?.Descripcion,
                        Monto = x.Monto,
                         Currency = x.Currency
                     }).OrderByDescending(c => c.Id).ToList();



                //foreach (var item in deducciones)
                //{
                //    item.NombreEmpleado = empleados.FirstOrDefault(f => f.Id == item.Id).Name;
                //    item.Barcode = empleados.FirstOrDefault(f => f.Id == item.Id).BarCode;
                //}


                return Response<List<DeduccionDto>>.Success(deduccionfinal);
            }
            catch (Exception ex)
            {
                return Response<List<DeduccionDto>>.Validation(ex.Message);
            }
        }
        #endregion

        #region Plazas

        public Response<List<DepartmentDto>> GetDepartments()
        {
            try
            {
                var departamentos = _departmentInstance.AsQueryable().AsNoTracking()
                     .Select(p => new DepartmentDto
                     {
                         Id = p.Id,
                         Descripcion = p.Name
                     }).OrderBy(o => o.Descripcion).ToList();


                return Response<List<DepartmentDto>>.Success(departamentos);
            }
            catch (Exception ex)
            {
                return Response<List<DepartmentDto>>.Validation(ex.Message);
            }
        }

        public Response<List<PlazaDto>> ObtenerPlazas()
        {
            try
            {
                var departamentos = _departmentInstance.Where(u => u.Active == true).ToList();

                var plazas = _plazaVacanteInstance.AsQueryable().Where(p => p.Enable == true).ToList()
                     .Select(p => new PlazaDto
                     {
                         Id = p.Id,
                         Titulo = p.Titulo,
                         //Departamento = p.Departamento.Name,// codigo Antiguo
                         Departamento = departamentos.FirstOrDefault(g => g.Id == p.DepartmentId).Name,// Nuevo
                         Requisitos = p.Requisitos,
                         FechaCreacion = p.FechaCreacion.ToString()
                     }).OrderByDescending(p => p.FechaCreacion).ToList();


                return Response<List<PlazaDto>>.Success(plazas);
            }
            catch (Exception ex)
            {
                return Response<List<PlazaDto>>.Validation(ex.Message);
            }
        }

        public Response<List<PlazaDto>> GuardarPlaza(PlazaDto plaza_p)
        {
            try
            {
                PlazaVacante plaza = new PlazaVacante();

                var departamentos = _departmentInstance.AsQueryable().AsNoTracking().Where(u => u.Active == true).ToList();


                plaza.DepartmentId = plaza_p.DepartmentId;
                plaza.Titulo = plaza_p.Titulo;
                plaza.Requisitos = plaza_p.Requisitos;
                plaza.FechaCreacion = DateTime.Now;
                plaza.Enable = true;

                _plazaVacanteInstance.Add(plaza);
                _acs_DBContext.SaveChanges();

                var plazas = _plazaVacanteInstance.AsQueryable().AsNoTracking().Where(p => p.Enable == true).ToList();


                var plazaFinal = plazas
                     .Select(p => new PlazaDto
                     {
                         Id = p.Id,
                         Titulo = p.Titulo,
                         //Departamento = p.Departamento.Name,
                         Departamento = departamentos.FirstOrDefault(g => g.Id == p.DepartmentId).Name,
                         Requisitos = p.Requisitos,
                         FechaCreacion = p.FechaCreacion.ToString()
                     }).OrderByDescending(p => p.FechaCreacion).ToList();


                return Response<List<PlazaDto>>.Success(plazaFinal);
            }
            catch (Exception ex)
            {
                return Response<List<PlazaDto>>.Validation(ex.Message);
            }
        }

        public Response<List<PlazaDto>> EliminarPlaza(int plazaId)
        {
            try
            {

                var plaza = _plazaVacanteInstance.AsQueryable().AsNoTracking().FirstOrDefault(g => g.Id == plazaId);

                plaza.Enable = false;

                _plazaVacanteInstance.Update(plaza);
                _acs_DBContext.SaveChanges();

                var departamentos = _departmentInstance.AsQueryable().AsNoTracking().Where(u => u.Active == true).ToList();

                var plazas = _plazaVacanteInstance.AsQueryable().AsNoTracking().Where(p => p.Enable == true).ToList();


                var plazaFinal = plazas
                     .Select(p => new PlazaDto
                     {
                         Id = p.Id,
                         Titulo = p.Titulo,
                         //Departamento = p.Departamento.Name,
                         Departamento = departamentos.FirstOrDefault(g => g.Id == p.DepartmentId).Name,
                         Requisitos = p.Requisitos,
                         FechaCreacion = p.FechaCreacion.ToString()
                     }).OrderByDescending(p => p.FechaCreacion).ToList();


                return Response<List<PlazaDto>>.Success(plazaFinal);
            }
            catch (Exception ex)
            {
                return Response<List<PlazaDto>>.Validation(ex.Message);
            }
        }

        public Response<bool> GuardarPostulante(PlazaVacantePostulanteDto plazaVacantePostulante)
        {
            try
            {
                PlazaVacantePostulante postulante = new PlazaVacantePostulante();

                PlazaVacanteAdjunto adjunto = new PlazaVacanteAdjunto();

                var nombre = _employeeInstance.AsQueryable().AsNoTracking().FirstOrDefault(p => p.Id == plazaVacantePostulante.EmpleadoId).Name;

                postulante.NombrePostulante = plazaVacantePostulante.EsRecomendado == true ? plazaVacantePostulante.Nombre : nombre;
                postulante.Correo = plazaVacantePostulante.Correo;
                postulante.Telefono = plazaVacantePostulante.Telefono;
                postulante.EsRecomendado = plazaVacantePostulante.EsRecomendado;
                postulante.EmpleadoId = plazaVacantePostulante.EmpleadoId;
                postulante.PlazaVacanteId = plazaVacantePostulante.plazaVacanteId;
                postulante.Enable = true;

                _plazaVacantePostulanteInstance.Add(postulante);
                _acs_DBContext.SaveChanges();


                return Response<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Response<bool>.Validation(ex.Message);
            }
        }

        public Response<List< PostulantesAdminDto>> GetPostulantesByIdPlaza(int plazaId)
        {

            try
            {
                // Evitar duplicar filas por adjunto: no proyectar colecciones en un solo Select (EF hace JOIN y repite el postulante).
                var postulanteEntities = _plazaVacantePostulanteInstance.AsQueryable()
                    .AsNoTracking()
                    .Where(t => t.PlazaVacanteId == plazaId && t.Enable)
                    .Include(p => p.Adjuntos)
                    .AsSplitQuery()
                    .ToList();

                var nombresEmpleado = _employeeInstance.AsQueryable()
                    .AsNoTracking()
                    .Where(e => e.Active == true)
                    .ToDictionary(e => e.Id, e => e.Name);

                var postulantesFinal = postulanteEntities.Select(r =>
                {
                    nombresEmpleado.TryGetValue(r.EmpleadoId, out var nombreRef);
                    nombreRef ??= string.Empty;

                    return new PostulantesAdminDto
                    {
                        Id = r.Id,
                        Nombre = r.NombrePostulante,
                        Correo = r.Correo,
                        Telefono = r.Telefono,
                        Adjuntos = (r.Adjuntos ?? new List<PlazaVacanteAdjunto>())
                            .Select(l => new PostulantesAdminDto.AdjuntosPostulante
                            {
                                URL = l.Host + l.Path,
                                FileNameReference = l.ReferenceFileName
                            }).ToList(),
                        RecomendadoOInterno = r.EsRecomendado
                            ? "Postulante Interno"
                            : "Es recomendado por: " + nombreRef
                    };
                }).ToList();

                return Response <List<PostulantesAdminDto>>.Success(postulantesFinal);
            }
            catch (Exception ex)
            {
                return Response<List<PostulantesAdminDto>>.Validation(ex.Message);

            }
        }

        public Response<List<PostulantesAdminDto>> DescartarPostulante(int postulanteId)
        {

            try
            {

                PlazaVacantePostulante postulante = new PlazaVacantePostulante();

                postulante = _plazaVacantePostulanteInstance.AsQueryable().AsNoTracking().FirstOrDefault(t => t.Id == postulanteId );

                postulante.Enable = false;

                _plazaVacantePostulanteInstance.Update(postulante);
                _acs_DBContext.SaveChanges();

                var postulantes = _plazaVacantePostulanteInstance.AsQueryable().AsNoTracking().Where(t => t.PlazaVacanteId == postulante.PlazaVacanteId && t.Enable==true)
                    .Select(r => new PostulantesAdminDto
                    {
                        Nombre = r.NombrePostulante,
                        Correo = r.Correo,
                        Telefono = r.Telefono,
                        Adjuntos = r.Adjuntos.Select(l => new PostulantesAdminDto.AdjuntosPostulante
                        {
                            URL = l.Host + l.Path,
                            FileNameReference = l.ReferenceFileName
                        }).ToList(),
                        RecomendadoOInterno = r.EsRecomendado == true ? "Postulante Interno" : "Es recomendado por: " + _employeeInstance.AsQueryable().AsNoTracking().FirstOrDefault(g => g.Id == r.EmpleadoId).Name
                    }).ToList();

                return Response<List<PostulantesAdminDto>>.Success(postulantes);
            }
            catch (Exception ex)
            {
                return Response<List<PostulantesAdminDto>>.Validation(ex.Message);

            }
        }
        #endregion


        #region Consultas Quejas y Sugerencias

        /// <summary>
        /// Hora civil de Centroamérica (Honduras, UTC-6). Si el API corre en un servidor en UTC,
        /// <see cref="DateTime.Now"/> guardaba la hora UTC y en BD parecía ~6 h adelantada respecto al usuario local.
        /// </summary>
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
                    // probar siguiente id (Windows vs Linux / IANA)
                }
            }

            return DateTime.Now;
        }

        public Response<bool> GuardarQuejaSugerenciaDenuncia(QuejaSugerenciaDenunciaDto quejaSugerenciaDto)
        {

            try
            {

                QuejaSugerenciaDenuncia quejaSugerenciaDenuncia = new QuejaSugerenciaDenuncia();

                quejaSugerenciaDenuncia.Descripcion = quejaSugerenciaDto.Descripcion;
                quejaSugerenciaDenuncia.StateId = 1;
                quejaSugerenciaDenuncia.CreateDate = FechaHoraLocalCentroamerica();
                quejaSugerenciaDenuncia.LastModification = quejaSugerenciaDenuncia.CreateDate;
                quejaSugerenciaDenuncia.TypeId = quejaSugerenciaDto.TypeId;

                _quejaSugerenciaDenunciaInstance.Add(quejaSugerenciaDenuncia);
                _acs_DBContext.SaveChanges();

                AgregarLogQuejaSugerenciaDenuncia(quejaSugerenciaDenuncia.Id, "CREADA", null, quejaSugerenciaDenuncia.StateId, null, null);
                _acs_DBContext.SaveChanges();

                //Enviar correo de notificación de nueva queja/sugerencia/denuncia
               var respuesta= emailService.EnviarCorreo_QuejasSugerencias();

                if (!respuesta)
                    {
                        // Aquí podrías decidir si quieres marcar la queja/sugerencia/denuncia como "Notificada" o algo similar, o simplemente loguear el error.
                        // Por ejemplo, podrías agregar un campo "Notificado" a la entidad QuejaSugerenciaDenuncia y actualizarlo aquí.
                        // Pero para este ejemplo, solo vamos a loguear el error.
                    return Response<bool>.Excepcion("Error al enviar correo de notificación para nueva queja/sugerencia/denuncia.");

                }

                return Response<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Response<bool>.Validation(ex.Message);

            }
        }

        public Response<List<QuejaSugerenciaDenunciaTypeDto>> ObtenerQuejasSugerenciasDenunciasTypes()
        {
            try
            {

                var quejasSugerenciasDenunciasTypes = _quejaSugerenciaTypeInstance.AsQueryable().AsNoTracking().Where(r => r.Enable == true)
                    .Select(f => new QuejaSugerenciaDenunciaTypeDto
                    {
                        Id=f.Id,
                        Descripcion=f.Descripcion

                    }).ToList();

                return Response<List<QuejaSugerenciaDenunciaTypeDto>>.Success(quejasSugerenciasDenunciasTypes);
            }
            catch (Exception ex)
            {
                return Response<List<QuejaSugerenciaDenunciaTypeDto>>.Validation(ex.Message);

            }
        }

        public Response<List<QuejaSugerenciaDenunciaStateDto>> ObtenerQuejasSugerenciasDenunciasStates()
        {
            try
            {

                var quejasSugerenciasDenunciasStates = _quejaSugerenciaStateInstance.AsQueryable().AsNoTracking().Where(r => r.Enable == true)
                    .Select(f => new QuejaSugerenciaDenunciaStateDto
                    {
                        Id = f.Id,
                        State = f.Descripcion

                    }).ToList();

                return Response<List<QuejaSugerenciaDenunciaStateDto>>.Success(quejasSugerenciasDenunciasStates);
            }
            catch (Exception ex)
            {
                return Response<List<QuejaSugerenciaDenunciaStateDto>>.Validation(ex.Message);

            }
        }


        public Response<List<QuejaSugerenciaDenunciaAdminDto>> ObtenerQuejasSugerenciasDenuncias()
        {
            try
            {

                //var test = _quejaSugerenciaDenunciaInstance.AsQueryable().AsNoTracking().ToList();

                DateTime date = new DateTime(1900, 1, 1);

                var quejasSugerenciasDenuncias = _quejaSugerenciaDenunciaInstance.AsQueryable().Include(f => f.Type)
                    .Select(f => new QuejaSugerenciaDenunciaAdminDto
                    {
                        Id = f.Id,
                        Descripcion = f.Descripcion,
                        CreateDate = f.CreateDate,
                        StateId = f.StateId,
                        Estado = f.State.Descripcion,
                        TypeId = f.TypeId,
                        Tipo = f.Type.Descripcion,
                        //LastModification = f.LastModification.HasValue?f.LastModification.Value:date
                        LastModification = f.LastModification

                    }).OrderByDescending(r => r.CreateDate).ToList();

                return Response<List<QuejaSugerenciaDenunciaAdminDto>>.Success(quejasSugerenciasDenuncias);
            }
            catch (Exception ex)
            {
                return Response<List<QuejaSugerenciaDenunciaAdminDto>>.Validation(ex.Message);

            }
        }


        public Response<bool> CambiarEstadoQuejaSugerenciaDenuncia(int id, int usuarioEmpleadoId)
        {
            try
            {

                var dato = _quejaSugerenciaDenunciaInstance.FirstOrDefault(r => r.Id == id);
                int estadoAnteriorId = dato.StateId;

                dato.StateId = 2;
                dato.LastModification = FechaHoraLocalCentroamerica();

                /** Acción distinta de ESTADO_CAMBIADO_AUTO: el clic «Leído» lo hace un usuario; «automático» en UI confundía. */
                AgregarLogQuejaSugerenciaDenuncia(dato.Id, "MARCA_COMO_LEIDO", estadoAnteriorId, dato.StateId, usuarioEmpleadoId, null);

                _quejaSugerenciaDenunciaInstance.Update(dato);
                _acs_DBContext.SaveChanges();

                return Response<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Response<bool>.Validation(ex.Message);

            }
        }

        public Response<bool> CambiarEstadoQuejaSugerenciaDenunciaManual(int idQuejaSugerenciaDenuncia, int estadoId, int usuarioEmpleadoId)
        {
            try
            {

                var dato = _quejaSugerenciaDenunciaInstance.FirstOrDefault(r => r.Id == idQuejaSugerenciaDenuncia);

                if (dato != null)
                {
                    int estadoAnteriorId = dato.StateId;

                    dato.StateId = estadoId;
                    dato.LastModification = FechaHoraLocalCentroamerica();

                    AgregarLogQuejaSugerenciaDenuncia(dato.Id, "ESTADO_CAMBIADO_MANUAL", estadoAnteriorId, estadoId, usuarioEmpleadoId, null);

                    _quejaSugerenciaDenunciaInstance.Update(dato);
                    _acs_DBContext.SaveChanges();

                    return Response<bool>.Success(true);
                }
                else
                    return Response<bool>.Validation("Elemento no encontrado");
            }
            catch (Exception ex)
            {
                return Response<bool>.Validation(ex.Message);

            }
        }

        public Response<List<QuejaSugerenciaDenunciaLogDto>> ObtenerQuejasSugerenciasDenunciasLogPorRegistro(int quejaSugerenciaDenunciaId)
        {
            try
            {
                var existe = _quejaSugerenciaDenunciaInstance.AsQueryable().AsNoTracking().Any(r => r.Id == quejaSugerenciaDenunciaId);
                if (!existe)
                    return Response<List<QuejaSugerenciaDenunciaLogDto>>.Validation("Registro de queja/sugerencia/denuncia no encontrado.");

                var items = _auditLogInstance.AsQueryable().AsNoTracking()
                    .Where(r => r.TipoEntidad == AuditLogTipoEntidad.QuejaSugerenciaDenuncia && r.IdEntidad == quejaSugerenciaDenunciaId)
                    .OrderBy(r => r.FechaHora)
                    .Select(r => new QuejaSugerenciaDenunciaLogDto
                    {
                        Id = r.Id,
                        QuejaSugerenciaDenunciaId = r.IdEntidad,
                        FechaHora = r.FechaHora,
                        Accion = r.Accion,
                        EstadoAnteriorId = r.EstadoAnteriorId,
                        EstadoNuevoId = r.EstadoNuevoId,
                        UsuarioId = r.IdUser,
                        Detalle = r.Detalle
                    }).ToList();

                var idsUsuarios = items.Where(i => i.UsuarioId.HasValue).Select(i => i.UsuarioId.Value).Distinct().ToList();
                if (idsUsuarios.Count > 0)
                {
                    var nombresPorEmpleadoId = _employeeInstance.AsQueryable().AsNoTracking()
                        .Where(e => idsUsuarios.Contains(e.Id))
                        .ToDictionary(e => e.Id, e => e.Name ?? string.Empty);
                    foreach (var fila in items)
                    {
                        if (fila.UsuarioId.HasValue && nombresPorEmpleadoId.TryGetValue(fila.UsuarioId.Value, out var nombre))
                            fila.UsuarioNombre = nombre;
                    }
                }

                return Response<List<QuejaSugerenciaDenunciaLogDto>>.Success(items);
            }
            catch (Exception ex)
            {
                return Response<List<QuejaSugerenciaDenunciaLogDto>>.Validation(ex.Message);
            }
        }

        public Response<bool> RegistrarQuejaSugerenciaDenunciaLog(QuejaSugerenciaDenunciaLogCreateDto dto)
        {
            try
            {
                if (dto == null || string.IsNullOrWhiteSpace(dto.Accion))
                    return Response<bool>.Validation("La acción es requerida.");

                var existe = _quejaSugerenciaDenunciaInstance.AsQueryable().AsNoTracking().Any(r => r.Id == dto.QuejaSugerenciaDenunciaId);
                if (!existe)
                    return Response<bool>.Validation("Registro de queja/sugerencia/denuncia no encontrado.");

                AgregarLogQuejaSugerenciaDenuncia(dto.QuejaSugerenciaDenunciaId, dto.Accion.Trim(), dto.EstadoAnteriorId, dto.EstadoNuevoId, dto.UsuarioId, dto.Detalle);
                _acs_DBContext.SaveChanges();

                return Response<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Response<bool>.Validation(ex.Message);
            }
        }

        private void AgregarLogQuejaSugerenciaDenuncia(long quejaSugerenciaDenunciaId, string accion, int? estadoAnteriorId, int? estadoNuevoId, int? usuarioId, string detalle)
        {
            _auditLogInstance.Add(new AuditLog
            {
                TipoEntidad = AuditLogTipoEntidad.QuejaSugerenciaDenuncia,
                IdEntidad = quejaSugerenciaDenunciaId,
                FechaHora = FechaHoraLocalCentroamerica(),
                Accion = accion,
                EstadoAnteriorId = estadoAnteriorId,
                EstadoNuevoId = estadoNuevoId,
                IdUser = usuarioId,
                Detalle = detalle
            });
        }

        #endregion

    }
}
