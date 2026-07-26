using Microsoft.EntityFrameworkCore;
using SP2026.Infrastructure.Entities;

namespace SP2026.Infrastructure;

public class MyDbContext : DbContext
{
    public MyDbContext(DbContextOptions<MyDbContext> options) : base(options)
    {
    }

    public DbSet<RecipeEntity> Recipes { get; set; } = null!;
    public DbSet<IngredientEntity> Ingredients { get; set; } = null!;
    public DbSet<RecipeIngredientEntity> RecipeIngredients { get; set; } = null!;
    public DbSet<RecipePhotoEntity> RecipePhotos { get; set; } = null!;
    public DbSet<RecipeCommentEntity> RecipeComments { get; set; } = null!; 
    public DbSet<UserEntity> Users { get; set; } = null!;

    public DbSet<RefreshTokenEntity> RefreshTokens { get; set; } = null!;

    public DbSet<ResetPasswordTokenEntity> ResetPasswordTokens { get; set; } = null;



    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<RecipeIngredientEntity>()
            .HasKey(ri => new { ri.RecipeId, ri.IngredientId });

        builder.Entity<RecipeIngredientEntity>()
            .HasOne(ri => ri.Recipe)
            .WithMany(r => r.RecipeIngredients)
            .HasForeignKey(ri => ri.RecipeId);

        builder.Entity<RecipeIngredientEntity>()
            .HasOne(ri => ri.Ingredient)
            .WithMany(i => i.RecipeIngredients)
            .HasForeignKey(ri => ri.IngredientId);

        builder.Entity<RecipePhotoEntity>()
            .HasOne(rp => rp.Recipe)
            .WithMany(r => r.Photos)
            .HasForeignKey(rp => rp.RecipeId);

        builder.Entity<RecipePhotoEntity>()
            .HasOne(rp => rp.User)
            .WithMany(u => u.RecipePhotos)
            .HasForeignKey(rp => rp.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<RecipeCommentEntity>()
           .HasOne(rc => rc.Recipe)
           .WithMany(c => c.Comments)
           .HasForeignKey(rc => rc.RecipeId);

        builder.Entity<RecipeCommentEntity>()
            .HasOne(rc => rc.User)
            .WithMany(u => u.Comments)
            .HasForeignKey(rc => rc.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<RecipeEntity>()
            .HasOne(r => r.User)
            .WithMany(u => u.Recipes)
            .HasForeignKey(r => r.UserId);

        builder.Entity<RefreshTokenEntity>()
            .HasOne(rt => rt.User)
            .WithMany(u => u.RefreshTokens)
            .HasForeignKey(rt => rt.UserId);
    }

}