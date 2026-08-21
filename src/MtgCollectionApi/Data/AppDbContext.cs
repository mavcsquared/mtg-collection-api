using Microsoft.EntityFrameworkCore;

namespace MtgCollectionApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<CollectionCard> CollectionCards => Set<CollectionCard>();
}
