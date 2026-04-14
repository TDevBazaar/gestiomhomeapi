using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Core.Model
{
    public class PermisoCasa
    {
        public string UsuarioId { get; set; } = string.Empty;
        public Usuario? Usuario { get; set; }
        public int CasaId { get; set; }
        public Casa? Casa { get; set; }
        public PermisoCasaTipo Permisos { get; set; }
    }
}