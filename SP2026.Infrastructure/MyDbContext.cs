using Microsoft.EntityFrameworkCore;
using SP2026.Infrastructure.Entities;

namespace SP2026.Infrastructure;

public class MyDbContext : DbContext
{
    public MyDbContext(DbContextOptions<MyDbContext> options) : base(options)
    {
    }

    public DbSet<RecipeEntity> TestModels { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
    }

}