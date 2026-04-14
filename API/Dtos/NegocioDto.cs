using System.Collections.Generic;

namespace API.Dtos
{
    public class NegocioDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string CreadorId { get; set; } = string.Empty;
    }

    public class NegocioCreateDto
    {
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
    }
}
