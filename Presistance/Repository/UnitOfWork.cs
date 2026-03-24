using Domain.Contracts;
using Domain.Entities;
using Presistance.Data.DBContexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presistance.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly MedicineDBContext _dbContext;
        private readonly Dictionary<Type, object> _repository = new Dictionary<Type, object>();

        public UnitOfWork(MedicineDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>
        {
            var EntityType = typeof(TEntity);

            if (_repository.TryGetValue(EntityType, out object? repository))
                return (IGenericRepository<TEntity, TKey>)repository;

            var newrepo = new GenericRepository<TEntity, TKey>(_dbContext);

            _repository[EntityType] = newrepo;

            return newrepo;
        }

        public async Task<int> SaveChangeAsync() => await _dbContext.SaveChangesAsync();

    }
}
