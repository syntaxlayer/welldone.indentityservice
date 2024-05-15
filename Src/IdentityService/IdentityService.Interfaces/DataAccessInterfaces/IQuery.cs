using IdentityService.Entities.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IdentityService.Interfaces.DataAccessInterfaces
{
    public interface IQuery<T> where T : class
    {
        public Expression<Func<T, bool>> Filter { get; set; }
        public int Offset { get; set; }
        public int Limit { get; set; }
    }

    //TODO Убрать в отдельный класс
    public class UserQuery : IQuery<User>
    {
        public Expression<Func<User, bool>> Filter { get; set; }
        public int Offset { get; set; }
        public int Limit { get; set; }
    }
}
