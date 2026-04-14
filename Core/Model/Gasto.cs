using System;
using System.Collections.Generic;

namespace Core.Model
{
    public class Gasto
    {
        public int Id { get; set; }
        public decimal Monto { get; set; }
        public string Moneda { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public string Subcategoria { get; set; } = string.Empty;
        public DateTime FechaOcurrida { get; set; }
        public DateTime FechaRegistrada { get; set; } = DateTime.Now;
        public GastoEstado Estado { get; set; }
        public string MetodoPago { get; set; } = string.Empty;
        public string? Etiquetas { get; set; } // Comma separated tags
        public string? RepeticionCron { get; set; }
        
        // Navigation
        public int CasaId { get; set; }
        public Casa Casa { get; set; } = null!;
        public List<Adjunto> Adjuntos { get; set; } = new List<Adjunto>();
    }

    public class Adjunto
    {
        public int Id { get; set; }
        public string Url { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty; // Image, PDF, etc.
        
        public int? GastoId { get; set; }
        public Gasto? Gasto { get; set; }
        
        public int? ObservacionId { get; set; }
        public Observacion? Observacion { get; set; }
    }
}
