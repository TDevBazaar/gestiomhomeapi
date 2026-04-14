using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Core.Specification;
using Microsoft.EntityFrameworkCore;

namespace Infraestructura.Repositorio
{
    public class EvaluatorSpecification<T> where T : class
    {
        public static IQueryable<T> GetQuery(IQueryable<T> input,ISpecification<T> specification){
            var query = input;
            
            if (specification.Filter != null)
            {
                query = query.Where(specification.Filter);
            }
            if (specification.OrderBy != null)
            {
                query = query.OrderBy(specification.OrderBy);
            }
            if (specification.OrderByDescending != null)
            {
                query = query.OrderByDescending(specification.OrderByDescending);
            }
            if (specification.IsPagingEnable)
            {
                query=query.Skip(specification.Skip).Take(specification.Take);
            }

            query = specification.Includes.Aggregate(query, (current,include)=>current.Include(include));
            return query;
        }
    }
}