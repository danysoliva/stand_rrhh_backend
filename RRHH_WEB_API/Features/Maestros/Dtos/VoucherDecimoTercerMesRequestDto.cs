namespace RRHH_WEB_API.Features.Maestros.Dtos
{
    public class VoucherDecimoTercerMesRequestDto
    {
        public int PayrollTypeId { get; set; }
        public int PaySlipRunId { get; set; }
        public int PaySlipId { get; set; }
        public int EmployeeId { get; set; }
    }
}
