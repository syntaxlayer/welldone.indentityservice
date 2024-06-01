using System.Linq.Expressions;
using IdentityService.Entities;

namespace IdentityService.Interfaces.DataAccessInterfaces;

public class UserQuery : IQuery<User>
{
    public Expression<Func<User, bool>> Filter { get; set; } 
    public int Offset { get; set; }
    public int Limit { get; set; }
}