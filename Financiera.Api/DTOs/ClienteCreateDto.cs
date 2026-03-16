namespace Financiera.Api.DTOs
{
    public class ClienteCreateDto
    {
        public string NombreCompleto { get; set; }
        public string Dni { get; set; }
        public string Correo { get; set; }
        public string Telefono { get; set; }
    }

}
