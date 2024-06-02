using IdentityService.DataAccess.Postgress.Context;
using IdentityService.Entities;
using IdentityService.Interfaces.DataAccessInterfaces;
using IdentityService.Interfaces.HttpContext;
using Microsoft.EntityFrameworkCore;

namespace IdentityService.DataAccess.Implemetation
{
    public class UserRepository(DataContext db, IUserContextService userContextService) : IRepositoryBase<User, Guid>
    {
        public async Task<Guid> Create(User entity)
        {
            await db.Users.AddAsync(entity);
            TrackEntities();
            return entity.Id;
        }

        //TODO rename to SoftDelete?

        public async Task Delete(User entity)
        {
            var user = db.Users.SingleOrDefault(u => u.Id == entity.Id);
            if (user is null) return;
            TrackEntities();
            user.IsActive = false;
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
            TrackEntities();
            return entity.Id;
        }

        private void TrackEntities()
        {
            var initiator = userContextService.GetCurrentUserName() ?? "Undefined";

            var entities = db.ChangeTracker
                .Entries<ITrackable>()
                .Where(e => 
                    e.State == EntityState.Added ||
                    e.State == EntityState.Modified ||
                    e.State == EntityState.Deleted)
                .ToList();

            foreach (var entity in entities)
            {
                ChangeStatus status;
                switch (entity.State)
                {
                    case EntityState.Added:
                        status = ChangeStatus.Created;
                        break;
                    case EntityState.Modified:
                        status = ChangeStatus.Updated;
                        break;
                    case EntityState.Deleted:
                        status = ChangeStatus.Deleted;
                        break;
                    default:
                        continue;
                }

                entity.Entity.AddTimeStamp(initiator, status);
            }
        }
    }
}
