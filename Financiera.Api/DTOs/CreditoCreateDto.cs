namespace Financiera.Api.DTOs
{
    public class CreditoCreateDto
    {
        public Guid ClienteId { get; set; }
        public decimal MontoPrestamo { get; set; }
        public decimal TasaInteresMensual { get; set; }
        public int PlazoMeses { get; set; }
        public DateTime FechaOtorgamiento { get; set; }
    }
}