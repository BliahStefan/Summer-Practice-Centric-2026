using SP2026.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Infrastructure.Repositories.Interfaces
{
    internal interface IIngredientRepository
    {
        Task<List<IngredientEntity>> GetAllAsync();
    }
}
