using IdentityService.Entities.Entites;
using IdentityService.Interfaces.DataAccessInterfaces;
using IdentityService.Interfaces.MediatRInterfaces;
using System.Net;

namespace IdentityService.UseCases.Mediator
{
    public class Mediator
    {
        private readonly IServiceProvider _serviceProvider;

        public Mediator(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public async Task<TResponse> Send<TResponse>(IRequest<TResponse> request)
        {
            var handlerType = typeof(IRequestHandler<,>).MakeGenericType(request.GetType(), typeof(TResponse));
            var handler = _serviceProvider.GetService(handlerType);
            if(handler == null)
            {
                throw new InvalidOperationException($"Handler for '{request.GetType().Name}' not found.");
            }
            var method = handler.GetType().GetMethod("Handle");
            if (method == null)
            {
                throw new InvalidOperationException($"Handle method not found for '{handlerType.Name}'.");
            }

            var task = (Task<TResponse>)method.Invoke(handler, new object[] { request });

            return await task;
        }
    }

    public class GetUserQuery(Guid userId) : IRequest<User>
    {
        public Guid UserId = userId;
    }

    public class GetUserQueryHandler(IRepositoryBase<User, Guid> repository) : IRequestHandler<GetUserQuery, User>
    {
        public async Task<User> Handle(GetUserQuery request)
        {
            return await repository.GetById(request.UserId);
        }
    }
}
