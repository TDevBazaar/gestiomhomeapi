using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Core.Model
{
    public class Negocio
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string CreadorId { get; set; } = string.Empty; // Usuario Id
        public Usuario? Creador { get; set; }
        public ICollection<Casa>? Casas { get; set; }
        public ICollection<UsuarioNegocio>? UsuarioNegocios { get; set; }
    }
}