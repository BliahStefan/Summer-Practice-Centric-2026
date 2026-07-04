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
            TypeAdapterConfig<Recipe, RecipeEntity>
                .NewConfig()
                .Ignore(dest => dest.RecipeIngredients)
                .Ignore(dest => dest.Photos);
        }
        
    }
}
