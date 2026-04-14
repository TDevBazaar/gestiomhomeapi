using System;
using System.Collections.Generic;

namespace Core.Model
{
    public class Observacion
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Cuerpo { get; set; } = string.Empty;
        public string Autor { get; set; } = string.Empty;
        public DateTime Fecha { get; set; } = DateTime.Now;
        public string? Etiquetas { get; set; }
        
        // Navigation
        public int CasaId { get; set; }
        public Casa Casa { get; set; } = null!;
        public List<Adjunto> Adjuntos { get; set; } = new List<Adjunto>();
    }

    public class Presupuesto
    {
        public int Id { get; set; }
        public decimal Limite { get; set; }
        public string? Categoria { get; set; } // Null for total house budget
        public PeriodoTipo Periodo { get; set; }
        
        // Navigation
        public int CasaId { get; set; }
        public Casa Casa { get; set; } = null!;
    }

    public class GastoRecurrente
    {
        public int Id { get; set; }
        public decimal Monto { get; set; }
        public string Moneda { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public string ReglaRecurrencia { get; set; } = string.Empty; // Cron or simple rule
        public int Contador { get; set; }
        public DateTime ProximaEjecucion { get; set; }
        
        // Navigation
        public int CasaId { get; set; }
        public Casa Casa { get; set; } = null!;
    }
}
