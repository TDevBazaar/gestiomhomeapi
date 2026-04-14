using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Core.Specification;

namespace Core.Interfaces
{
    public interface IRepositorio<T> where T : class
    {
        Task Crear(T obj);
        Task<T> Get(Expression<Func<T, bool>>? expression = null);
        Task<List<T>> GetAll(Expression<Func<T, bool>>? expression = null);
        Task Update(T obj);
        Task Remove(T obj);
        Task Grabar();
        Task<T> GetSpecification(ISpecification<T> specification);
        Task<List<T>> GetAllSpecification(ISpecification<T> specification);
    }
}
