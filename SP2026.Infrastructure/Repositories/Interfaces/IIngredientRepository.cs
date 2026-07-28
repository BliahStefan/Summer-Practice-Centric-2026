using SP2026.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SP2026.Infrastructure.Repositories.Interfaces
{
    public interface IIngredientRepository : IRepositoryBase<IngredientEntity>
    {
        Task<IngredientEntity?> GetByNameAsync(string name);
        Task<List<IngredientEntity>> GetByIdsAsync(List<Guid> ids);
    }
}