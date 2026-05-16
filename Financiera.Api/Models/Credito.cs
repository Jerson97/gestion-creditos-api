namespace Financiera.Api.Models
{
    public class Credito
    {
        public string CodigoCredito { get; set; } = string.Empty;
        public Guid ClienteId { get; set; }
        public decimal MontoPrestamo { get; set; }
        public decimal TasaInteresMensual { get; set; }
        public int PlazoMeses { get; set; }
        public DateTime FechaOtorgamiento { get; set; }
        public bool Estado { get; set; }
    }
}
