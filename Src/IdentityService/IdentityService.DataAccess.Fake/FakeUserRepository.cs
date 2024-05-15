using IdentityService.Entities.Entites;
using IdentityService.Interfaces.DataAccessInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IdentityService.DataAccess.Fake
{
    public class FakeUserRepository : IRepositoryBase<User, Guid>
    {
        private static List<User> _fakeDb = new()
        {
            new User
            {
                Id = Guid.Parse("7DD1D127-B1CA-414A-B542-3A45031563C7"),
                UserName="Admin",
                Password="Admin123",
                Email="admin@gmail.com",
            },
            new User
            {
                Id = Guid.Parse("7DD1D127-B1CA-414A-B542-3A45031563C8"),
                UserName="User",
                Password="User123",
                Email="user@gmail.com",
            }            
        };

    public Task<Guid> Create(User entity)
        {
            entity.Id = Guid.NewGuid();
            _fakeDb.Add(entity);
            return Task.FromResult(entity.Id);
        }

        public Task Delete(User entity)
        {
            _fakeDb.Remove(entity);
            return Task.CompletedTask;
        }

        public Task<User> Get(IQuery<User> query)
        {
            throw new NotImplementedException();
        }

        public Task<User> GetById(Guid id)
        {
            return Task.FromResult(result: _fakeDb.FirstOrDefault(u => u.Id == id));
        }

        public Task<Guid> Update(User entity)
        {
            throw new NotImplementedException();
        }
    }
}
