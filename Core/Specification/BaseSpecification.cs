using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Core.Specification
{
    public class BaseSpecification<T> : ISpecification<T>
    {
        public BaseSpecification()
        {
        }

        public BaseSpecification(Expression<Func<T, bool>> Filter)
        {
            this.Filter = Filter;
        }
        public Expression<Func<T, bool>> Filter {get;}
        public List<Expression<Func<T, object>>> Includes {get;} = new List<Expression<Func<T, object>>>();
        public Expression<Func<T, object>> OrderBy {get; set;}
        public Expression<Func<T, object>> OrderByDescending {get; set;}
        public int Take {get; set;}
        public int Skip {get; set;}
        public bool IsPagingEnable {get; set;}

        protected void AddInclude(Expression<Func<T, object>> includeExpression){
            Includes.Add(includeExpression);
        }
        protected void AddOrderBy(Expression<Func<T, object>> order){
            OrderBy=order;
        }
        protected void AddOrderByDesC(Expression<Func<T, object>> order){
            OrderByDescending=order;
        }
        protected void AddPaging(int take,int skip){
            Take=take;
            Skip=skip;
            IsPagingEnable=true;
        }
    }
}