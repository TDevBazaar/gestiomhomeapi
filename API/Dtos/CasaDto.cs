using System.Collections.Generic;

namespace API.Dtos
{
    public class CasaDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public string MonedaPrincipal { get; set; } = string.Empty;
        public string? FotoUrl { get; set; }
        public int NegocioId { get; set; }
    }

    public class CasaCreateDto
    {
        public string Nombre { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public string MonedaPrincipal { get; set; } = "USD";
        public string? FotoUrl { get; set; }
    }
}
