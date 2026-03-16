namespace Financiera.Api.Models
{
    public class Cliente
    {
        public Guid Id { get; set; }
        public string NombreCompleto { get; set; }
        public string Dni { get; set; }
        public string Correo { get; set; }
        public string Telefono { get; set; }
        public bool Estado { get; set; }
    }
}
