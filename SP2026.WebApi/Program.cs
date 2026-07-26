using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.OData;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using SP2026.Business.Mappings;
using SP2026.Business.Models.Auth;
using SP2026.Business.Models.Comments;
using SP2026.Business.Models.Files;
using SP2026.Business.Models.Models;
using SP2026.Business.Services;
using SP2026.Business.Services.Interfaces;
using SP2026.Business.Validations;
using SP2026.Infrastructure;
using SP2026.Infrastructure.Repositories;
using SP2026.Infrastructure.Repositories.Interfaces;
using SP2026.WebApi.Middleware;
using SP2026.WebApi.Validations;
using System.Text;

public class Program
{
    private static void Main(string[] args)
    {

        var builder = WebApplication.CreateBuilder(args);
        MapsterConfig.RegisterMapping();

        // Add services to the container.
        builder.Services.AddControllers()
           .AddOData(options => options
               .Select()
               .Filter()
               .OrderBy()
               .Count()
               .SetMaxTop(100));

        
        builder.Services.AddControllers();
        builder.Services.AddHttpContextAccessor();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();
        builder.Services.AddValidatorsFromAssemblyContaining<Program>();

        //replce with our stuff
        builder.Services.AddScoped(typeof(IRecipeRepository), typeof(RecipeRepository));
        builder.Services.AddScoped(typeof(IUserRepository), typeof(UserRepository));
        builder.Services.AddScoped(typeof(IPhotoRepository), typeof(PhotoRepository));
        builder.Services.AddScoped(typeof(IIngredientRepository), typeof(IngredientRepository));
        builder.Services.AddScoped(typeof(IRefreshTokenRepository), typeof(RefreshTokenRepository));
        builder.Services.AddScoped(typeof(IIngredientRepository), typeof(IngredientRepository));
        builder.Services.AddScoped(typeof(ICommentRepository),typeof(CommentRepository));
        builder.Services.AddScoped(typeof(IResetPasswordTokenRepository), typeof(ResetPasswordTokenRepository));

        builder.Services.AddScoped<IRecipeService, RecipeService>();
        builder.Services.AddScoped<IIngredientService, IngredientService>();
        builder.Services.AddScoped<IFilesService, FilesService>();
        builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
        builder.Services.AddScoped<IUserService, UserService>();
        builder.Services.AddScoped<IUserInfoService, UserService>();
        builder.Services.AddScoped<ICommentService,CommentService>();
        builder.Services.AddScoped<IEmailService, EmailService>();
        builder.Services.AddScoped<IValidator<CreateRecipeRequest>, CreateRecipeValidator>();
        builder.Services.AddScoped<IValidator<EditRecipeRequest>, EditRecipeValidator>();
        builder.Services.AddScoped<IValidator<RegisterRequest>, RegisterValidator>();
        builder.Services.AddScoped<IValidator<LoginRequest>, LoginValidator>();
        builder.Services.AddScoped<IValidator<UpdateUserRequest>, UpdateUserValidator>();
        builder.Services.AddScoped<IValidator<EditRecipeRequest>, EditRecipeValidator>();
        builder.Services.AddScoped<IValidator<PhotoUploadRequest>, PhotoUploadValidator>();
        builder.Services.AddScoped<IValidator<CreateCommentRequest>, CreateCommentValidator>();
        builder.Services.AddScoped<IValidator<EditCommentRequest>, EditCommentValidator>();
        builder.Services.AddScoped<IValidator<ResetPasswordRequest>, ResetPasswordValidator>();
        builder.Services.AddScoped<IValidator<ForgotPasswordRequest>, ForgotPasswordValidator>();


        builder.Services.AddDbContext<MyDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

        builder.Services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = builder.Configuration["Jwt:Issuer"],
                ValidAudience = builder.Configuration["Jwt:Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
            };
        });

        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AllowFrontend",
                policy =>
                {
                    policy.WithOrigins("http://localhost:4200")
                          .AllowAnyHeader()
                          .AllowAnyMethod()
                          .AllowCredentials();
                });
        });

        builder.Services.AddAuthorizationBuilder()
           .AddPolicy("RequireAdminRole", policy =>
               policy.RequireRole("Admin"))
           .AddPolicy("RequireAuthenticatedUser", policy =>
               policy.RequireAuthenticatedUser());

        builder.Services.AddSwaggerGen(options =>
        {
            options.AddSecurityDefinition("bearer", new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Description = "JWT Authorization header using the Bearer scheme."
            });

            options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("bearer", document)] = []
            });
        });


        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }


        app.UseMiddleware<ErrorHandlingMiddleware>();
        app.UseStaticFiles();

        app.UseHttpsRedirection();
       

        app.UseCors("AllowFrontend");


        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}