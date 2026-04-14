using Core.Model;

namespace Core.Specification
{
    public class ObservacionSpec : BaseSpecification<Observacion>
    {
        public ObservacionSpec(int casaId, string? sort = null) : base(x => x.CasaId == casaId)
        {
            AddInclude(x => x.Adjuntos);
            AddOrderByDesC(x => x.Fecha);
            
            if (!string.IsNullOrEmpty(sort))
            {
                switch (sort)
                {
                    case "titulo":
                        AddOrderBy(x => x.Titulo);
                        break;
                    case "tituloDesc":
                        AddOrderByDesC(x => x.Titulo);
                        break;
                    case "fechaAsc":
                        AddOrderBy(x => x.Fecha);
                        break;
                    default:
                        AddOrderByDesC(x => x.Fecha);
                        break;
                }
            }
        }

        public ObservacionSpec(int id, int casaId) : base(x => x.Id == id && x.CasaId == casaId)
        {
            AddInclude(x => x.Adjuntos);
        }
    }
}
