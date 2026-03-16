namespace Financiera.Api.DTOs
{
    public class CreditoResponseDto
    {
        public string CodigoCredito { get; set; }
        public Guid ClienteId { get; set; }
        public decimal MontoPrestamo { get; set; }
        public decimal TasaInteresMensual { get; set; }
        public int PlazoMeses { get; set; }
        public DateTime FechaOtorgamiento { get; set; }
        public bool Estado { get; set; }
        public decimal CuotaMensual { get; set; }
    }
}