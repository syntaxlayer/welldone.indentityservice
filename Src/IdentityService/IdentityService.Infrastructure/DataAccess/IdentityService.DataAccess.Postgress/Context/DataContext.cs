using IdentityService.DataAccess.Postgress.EntityConfiguration;
using IdentityService.Entities;
using Microsoft.EntityFrameworkCore;

namespace IdentityService.DataAccess.Postgress.Context
{
    public class DataContext: DbContext
    {
        public DbSet<User> Users { get; set; }

        public DataContext(DbContextOptions<DataContext> options)
        : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new UserEntityTypeConfiguration());
            modelBuilder.ApplyConfiguration(new UserDefaultDataConfiguration());
        }
    }
}
