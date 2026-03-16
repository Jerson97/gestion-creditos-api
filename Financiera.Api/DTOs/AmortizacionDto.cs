namespace Financiera.Api.DTOs
{
    public class AmortizacionDto
    {
        public int NumeroCuota { get; set; }
        public decimal Cuota { get; set; }
        public decimal Interes { get; set; }
        public decimal AmortizacionCapital { get; set; }
        public decimal Saldo { get; set; }
    }
}