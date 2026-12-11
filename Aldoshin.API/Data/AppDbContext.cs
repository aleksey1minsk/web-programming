using Aldoshin.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Aldoshin.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Dish> Dishes { get; set; }
    public DbSet<Category> Categories { get; set; }
}
