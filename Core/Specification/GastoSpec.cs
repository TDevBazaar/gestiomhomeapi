using Core.Model;
using System;

namespace Core.Specification
{
    public class GastoSpec : BaseSpecification<Gasto>
    {
        public GastoSpec(int casaId, string? categoria = null, string? estado = null, string? sort = null) 
            : base(x => x.CasaId == casaId && 
                       (string.IsNullOrEmpty(categoria) || x.Categoria == categoria) &&
                       (string.IsNullOrEmpty(estado) || (int)x.Estado == (int)Enum.Parse<GastoEstado>(estado)))
        {
            AddInclude(x => x.Adjuntos);
            AddOrderByDesC(x => x.FechaOcurrida);

            if (!string.IsNullOrEmpty(sort))
            {
                switch (sort)
                {
                    case "montoAsc":
                        AddOrderBy(x => x.Monto);
                        break;
                    case "montoDesc":
                        AddOrderByDesC(x => x.Monto);
                        break;
                    case "fechaAsc":
                        AddOrderBy(x => x.FechaOcurrida);
                        break;
                    default:
                        AddOrderByDesC(x => x.FechaOcurrida);
                        break;
                }
            }
        }

        public GastoSpec(int id, int casaId) : base(x => x.Id == id && x.CasaId == casaId)
        {
            AddInclude(x => x.Adjuntos);
        }
    }
}
