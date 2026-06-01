using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Service.Specifications
{
    public class CountSpec<TEntity, TKey> : BaseSpecifications<TEntity, TKey>
        where TEntity : BaseEntity<TKey>
    {
        public CountSpec(Expression<Func<TEntity, bool>> criteria)
            : base(criteria)
        {
        }
    }
}
