using IdentityService.DataAccess.Postgress.Context;
using IdentityService.Entities.Entites;
using IdentityService.Interfaces.DataAccessInterfaces;
using IdentityService.Web.DtoModels;
using Microsoft.EntityFrameworkCore;

namespace IdentityService.DataAccess.Postgress.Repository
{
    public class UserRepository : IRepositoryBase<User, Guid>
    {
        private readonly DataContext _db;

        public UserRepository(DataContext db)
        {
            _db = db;
        }
        public async Task<Guid> Create(User entity)
        {
            await _db.Users.AddAsync(entity);
            await _db.SaveChangesAsync();
            return entity.Id;
        }

        public async Task Delete(User entity)
        {
            throw new NotImplementedException();
        }

        public Task<User> Get(IQuery<User> query)
        {
            var userQuery = _db.Users.AsQueryable();

            if (query.Filter != null)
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

            // TODO решить что возвращать список или одну сущность, тогда лимит не нужен.
            return Task.FromResult(userQuery.FirstOrDefault());
        }

        public async Task<User> GetById(Guid id)
        {
            var entity = await _db.Users.FirstOrDefaultAsync(u => u.Id == id);
            return entity;
        }

        public async Task<Guid> Update(User entity)
        {
            throw new NotImplementedException();
        }

        public async Task<JwtTokenDto?> AuthorizeUser(LogInUserDto user)
        {
            var entity = await _db.Users.FirstOrDefaultAsync(a => a.UserName == user.UserName);

            if (entity != null && user.Password == entity.Password)
            {
                return new JwtTokenDto
                {
                    UserName = entity.UserName,
                    Email = entity.Email,
                    Id = entity.Id,
                    Role = entity.Role,
                };
            }
            return null;
        }
    }
}
