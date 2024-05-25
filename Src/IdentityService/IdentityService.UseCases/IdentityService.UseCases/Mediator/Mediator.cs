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
            dynamic handler = _serviceProvider.GetService(handlerType);
            if(handler == null)
            {
                throw new InvalidOperationException("");
            }

            return await handler.Handle((dynamic)request);
        }

    }

    public class GetUserQuery : IRequest<User>
    {
        public Guid UserId;
        public GetUserQuery(Guid userId)
        {
            UserId = userId;
        }
    }

    public class GetUserQueryHandler : IRequestHandler<GetUserQuery, User>
    {
        private readonly IRepositoryBase<User, Guid> _repository;

        public GetUserQueryHandler(IRepositoryBase<User, Guid> repository)
        {
            _repository = repository;
        }

        public async Task<User> Handle(GetUserQuery request)
        {
            return await _repository.GetById(request.UserId);
        }
    }
}
