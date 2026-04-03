using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace LocalGov.Repository.Contracts
{
    internal interface IRepositoryBase<T>
    {
        IQueryable<T> FindAll(bool trackChanges);
        IQueryable<T> FindByCondition(Expression<Func<T, bool>> expression, bool trackChanges);
        void Create(T entity);
        void Update(T entity);
        void Delete(T entity);

    }
}
