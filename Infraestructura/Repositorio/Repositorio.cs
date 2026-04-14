using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Core.Interfaces;
using Core.Specification;
using Infraestructura.Data;
using Microsoft.EntityFrameworkCore;

namespace Infraestructura.Repositorio
{
    public class Repositorio<T> : IRepositorio<T> where T : class
    {
        readonly ApplicationDbContext context;
        internal DbSet<T> dbSet;

        public Repositorio(ApplicationDbContext context)
        {
            this.context = context;
            dbSet = context.Set<T>();
        }

        public async Task Crear(T obj)
        {
            await dbSet.AddAsync(obj);
            await Grabar();
        }

        public async Task<T> Get(Expression<Func<T, bool>>? expression = null)
        {
            IQueryable<T> query = dbSet;
            if (expression != null)
            {
                query = query.Where(expression);
            }
            return await query.AsNoTrackingWithIdentityResolution().FirstOrDefaultAsync();
        }

        public async Task<List<T>> GetAll(Expression<Func<T, bool>>? expression = null)
        {
            IQueryable<T> query = dbSet;
            if (expression != null)
            {
                query = query.Where(expression);
            }
            return await query.AsNoTrackingWithIdentityResolution().ToListAsync();
        }

        public async Task<List<T>> GetAllSpecification(ISpecification<T> specification)
        {
            return await AplicarSpecification(specification).AsNoTrackingWithIdentityResolution().ToListAsync();
        }

        public async Task<T> GetSpecification(ISpecification<T> specification)
        {
            return await AplicarSpecification(specification).AsNoTrackingWithIdentityResolution().FirstOrDefaultAsync();
        }

        public async Task Grabar()
        {
            await context.SaveChangesAsync();
        }

        private IQueryable<T> AplicarSpecification(ISpecification<T> specification)
        {
            return EvaluatorSpecification<T>.GetQuery(context.Set<T>().AsQueryable(), specification);
        }

        public async Task Remove(T obj)
        {
            dbSet.Remove(obj);
            await Grabar();
        }

        public async Task Update(T obj)
        {
            dbSet.Update(obj);
            await Grabar();
        }
    }
}