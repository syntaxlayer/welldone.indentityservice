using IdentityService.Web.DtoModels;

namespace IdentityService.Interfaces.DataAccessInterfaces
{
    public interface IRepositoryBase<T, TId> where T : class
    {
        public Task<T> Get(IQuery<T> query);
        public Task<T> GetById(TId id);
        public Task<TId> Create(T entity);
        public Task<TId> Update(T entity);
        public Task Delete(T entity);
        public Task<JwtTokenDto?> AuthorizeUser(LogInUserDto user);
    }
}
