using System;
using System.Collections.Generic;

namespace API.Dtos
{
    public class ObservacionDto
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Cuerpo { get; set; } = string.Empty;
        public string Autor { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
        public string? Etiquetas { get; set; }
        public int CasaId { get; set; }
        public List<AdjuntoDto> Adjuntos { get; set; } = new List<AdjuntoDto>();
    }

    public class ObservacionCreateDto
    {
        public string Titulo { get; set; } = string.Empty;
        public string Cuerpo { get; set; } = string.Empty;
        public string Autor { get; set; } = string.Empty;
        public string? Etiquetas { get; set; }
    }
}
