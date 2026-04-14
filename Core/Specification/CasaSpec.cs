using Core.Model;
using System.Linq;

namespace Core.Specification
{
    public class CasaSpec : BaseSpecification<Casa>
    {
        public CasaSpec(int negocioId, string? sort = null) : base(x => x.NegocioId == negocioId)
        {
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

        public CasaSpec(int id, int negocioId) : base(x => x.Id == id && x.NegocioId == negocioId)
        {
            // Opcionalmente podemos incluir entidades relacionadas aquí:
            // AddInclude(x => x.Gastos);
        }
    }
}
