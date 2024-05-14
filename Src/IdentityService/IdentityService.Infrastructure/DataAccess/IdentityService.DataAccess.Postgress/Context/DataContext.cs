using IdentityService.Entities.Entites;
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
            modelBuilder.Entity<User>().HasKey(x => x.Id);
            modelBuilder.Entity<User>().HasData(
                  new User()
                  {
                      Id = new Guid("a24ab827-10a5-47bf-86bd-39adeb89b6c1"),
                      UserName = "Admin",
                      Password = "Admin123",
                      Role = "Administrator",
                      Email = "admin@gmail.com"
                  },
                  new User()
                  {
                      Id = new Guid("a24ab827-10a5-47bf-86bd-39adeb89b6c2"),
                      UserName = "User",
                      Password = "User123",
                      Role = "User",
                      Email = "user@gmail.com"
                  }
                );
        }
    }
}
