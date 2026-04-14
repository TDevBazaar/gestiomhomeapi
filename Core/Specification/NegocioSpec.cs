using Core.Model;
using System.Linq;

namespace Core.Specification
{
    public class NegocioSpec : BaseSpecification<Negocio>
    {
        // Para obtener todos los negocios de un creador específico
        public NegocioSpec(string creadorId, string? sort = null) : base(x => x.CreadorId == creadorId || (x.UsuarioNegocios != null && x.UsuarioNegocios.Any(un => un.UsuarioId == creadorId)))
        {
            AddInclude(x => x.UsuarioNegocios!);
            AddOrderBy(x => x.Nombre);

            if (!string.IsNullOrEmpty(sort))
            {
                switch (sort)
                {
                    case "nombreDesc":
                        AddOrderByDesC(x => x.Nombre);
                        break;
                    default:
                        AddOrderBy(x => x.Nombre);
                        break;
                }
            }
        }

        public NegocioSpec(int id) : base(x => x.Id == id)
        {
            AddInclude(x => x.UsuarioNegocios!);
            AddInclude(x => x.Casas!);
        }
    }
}
