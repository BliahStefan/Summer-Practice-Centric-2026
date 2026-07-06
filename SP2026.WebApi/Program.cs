using Microsoft.EntityFrameworkCore;
using SP2026.Business.Mappings;
using SP2026.Business.Services;
using SP2026.Business.Services.Interfaces;
using SP2026.Infrastructure;
using SP2026.Infrastructure.Repositories;
using SP2026.Infrastructure.Repositories.Interfaces;

public class Program
{
    private static void Main(string[] args)
    {

        var builder = WebApplication.CreateBuilder(args);
        MapsterConfig.RegisterMapping();

        // Add services to the container.

        builder.Services.AddControllers();
        builder.Services.AddHttpContextAccessor();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        //replce with our stuff
        builder.Services.AddScoped(typeof(IRecipeRepository), typeof(RecipeRepository));
        builder.Services.AddScoped(typeof(IUserRepository), typeof(UserRepository));
        builder.Services.AddScoped(typeof(IPhotoRepository), typeof(PhotoRepository));
        builder.Services.AddScoped(typeof(IIngredientRepository), typeof(IngredientRepository));


        builder.Services.AddScoped<IRecipeService, RecipeService>();
        builder.Services.AddScoped<IFilesService, FilesService>();
        builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
        builder.Services.AddScoped<IUserService, UserService>();


        builder.Services.AddDbContext<MyDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();

        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}