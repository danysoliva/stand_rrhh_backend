using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RRHH_WEB_API.Features.Maestros.Dtos
{
    public class VoucherDecimoTercerMesResponseDto
    {
        public long Id { get; set; }
        public string PayslipName { get; set; }
        public string PayslipRunName { get; set; }
        public string State { get; set; }

        public int EmployeeId { get; set; }
        public string BarCode { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeeDepartment { get; set; }
        public string EmployeeJobName { get; set; }
        public string EmployeeJournal { get; set; }
        public string Identificacion { get; set; }

        public DateTime DateStart { get; set; }
        public DateTime DateEnd { get; set; }
        public string FechaPago { get; set; }
        public string Moneda { get; set; }

        public List<DecimoTercerMesDetalleResponseDto> Detalle { get; set; } = new List<DecimoTercerMesDetalleResponseDto>();

    }
    public class DecimoTercerMesDetalleResponseDto
    {
        public int Orden { get; set; } = int.MinValue;
        public string Codigo { get; set; } = string.Empty;
        public string Concepto { get; set; } = string.Empty;
        public decimal Cantidad { get; set; } = decimal.MinValue;
        public decimal Valor { get; set; } = decimal.MinValue;
    }
}
