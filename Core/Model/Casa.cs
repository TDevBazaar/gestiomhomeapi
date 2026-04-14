using System;
using System.Collections.Generic;

namespace Core.Model
{
    public class Casa
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public string MonedaPrincipal { get; set; } = "USD";
        public string? FotoUrl { get; set; }

        public int NegocioId { get; set; }
        public Negocio? Negocio { get; set; }

        // Navigation
        public List<Gasto> Gastos { get; set; } = new List<Gasto>();
        public List<Observacion> Observaciones { get; set; } = new List<Observacion>();
        public List<Presupuesto> Presupuestos { get; set; } = new List<Presupuesto>();
        public List<GastoRecurrente> GastosRecurrentes { get; set; } = new List<GastoRecurrente>();
        public List<PermisoCasa> Permisos { get; set; } = new List<PermisoCasa>();
    }
}
