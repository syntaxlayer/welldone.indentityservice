using IdentityService.DataAccess.Postgress.Context;
using IdentityService.Entities;
using IdentityService.Interfaces.DataAccessInterfaces;
using Microsoft.EntityFrameworkCore;

namespace IdentityService.DataAccess.Postgress.Repository
{
    public class UserRepository(DataContext db) : IRepositoryBase<User, Guid>
    {
        public async Task<Guid> Create(User entity)
        {
            await db.Users.AddAsync(entity);
            await db.SaveChangesAsync();
            return entity.Id;
        }

        //TODO rename to SoftDelete?

        public async Task Delete(User entity)
        {
            var user = db.Users.FirstOrDefault(u => u.Id == entity.Id);
            if (user is null) return;
            user.IsActive = false;
            await db.SaveChangesAsync();
        }

        public async Task<ICollection<User>> Get(IQuery<User> query)
        {
            var userQuery = db.Users.AsQueryable();

            if (query?.Filter != null)
            {
                userQuery = userQuery.Where(query.Filter);
            }

            if (query.Offset > 0)
            {
                userQuery = userQuery.Skip(query.Offset);
            }

            if (query.Limit > 0)
            {
                userQuery = userQuery.Take(query.Limit);
            }

            return await userQuery.ToListAsync();
        }

        public async Task<User> GetById(Guid id)
        {
            var entity = await db.Users.FirstOrDefaultAsync(u => u.Id == id);
            return entity;
        }

        public async Task<Guid> Update(User entity)
        {
            db.Users.Update(entity);
            return entity.Id;
        }
    }
}
