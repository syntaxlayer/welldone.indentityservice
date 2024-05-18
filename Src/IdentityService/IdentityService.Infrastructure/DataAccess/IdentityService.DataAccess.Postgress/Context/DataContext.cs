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
                      Salt = "RlooVG8iQKP645SkrEWN6g==",
                      PasswordHash = "qKsHCVxmj9xw8NXxQTbM+7oIHgArmo+g7kq36V2XFb4=",
                      Role = "Administrator",
                      Email = "admin@gmail.com",
                      IsActive = true,
                  },
                  new User()
                  {
                      Id = new Guid("a24ab827-10a5-47bf-86bd-39adeb89b6c2"),
                      UserName = "User",
                      PasswordHash = "aSAU+4Dqb/hh4QmFlfUxEYTxGPWivyVufvKZVJZpLlA=",
                      Salt = "Aj+9bk3PidngW6J5FCl5Gg==",
                      Role = "User",
                      Email = "user@gmail.com",
                      IsActive = true,
                  }
                );
        }
    }
}
