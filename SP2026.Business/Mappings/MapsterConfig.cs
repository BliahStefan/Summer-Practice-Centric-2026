using Mapster;
using SP2026.Business.Models.Recipe;
using SP2026.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Mappings
{
    public static class MapsterConfig
    {
        public static void RegisterMapping()
        {
            TypeAdapterConfig<RecipeEntity, Recipe>
                .NewConfig();

            TypeAdapterConfig<RecipeIngredientEntity, Ingredient>
                    .NewConfig()
                    .Map(dest => dest.IngredientId, src => src.IngredientId)
                    .Map(dest => dest.Quantity, src => src.Quantity)
                    .Map(dest => dest.Name, src => src.Ingredient.Name);
        }
        
    }
}
