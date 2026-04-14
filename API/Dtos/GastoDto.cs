using System;
using System.Collections.Generic;
using Core.Model;

namespace API.Dtos
{
    public class GastoDto
    {
        public int Id { get; set; }
        public decimal Monto { get; set; }
        public string Moneda { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public string Subcategoria { get; set; } = string.Empty;
        public DateTime FechaOcurrida { get; set; }
        public DateTime FechaRegistrada { get; set; }
        public GastoEstado Estado { get; set; }
        public string MetodoPago { get; set; } = string.Empty;
        public string? Etiquetas { get; set; }
        public string? RepeticionCron { get; set; }
        public int CasaId { get; set; }
        public List<AdjuntoDto> Adjuntos { get; set; } = new List<AdjuntoDto>();
    }

    public class GastoCreateDto
    {
        public decimal Monto { get; set; }
        public string Moneda { get; set; } = "USD";
        public string Categoria { get; set; } = string.Empty;
        public string Subcategoria { get; set; } = string.Empty;
        public DateTime FechaOcurrida { get; set; }
        public GastoEstado Estado { get; set; } = GastoEstado.Completado;
        public string MetodoPago { get; set; } = string.Empty;
        public string? Etiquetas { get; set; }
        public string? RepeticionCron { get; set; }
    }

    public class AdjuntoDto
    {
        public int Id { get; set; }
        public string Url { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
    }
}
