using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Core.Model
{
    public class UsuarioNegocio
    {
        public string UsuarioId { get; set; } = string.Empty;
        public Usuario? Usuario { get; set; }
        public int NegocioId { get; set; }
        public Negocio? Negocio { get; set; }
        public string Rol { get; set; } = "Trabajador"; // Default role for workers
    }
}