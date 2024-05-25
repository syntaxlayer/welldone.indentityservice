namespace IdentityService.Interfaces.MediatRInterfaces
{
    public interface IMediator
    {
        Task<TResponse> Send<TResponse>(IRequest<TResponse> request);
    }

    public interface IRequestHandler<TRequest, TResponse> 
        where TRequest: IRequest<TResponse>
    {
        Task<TResponse> Handle(TRequest request);
    }

    public interface IRequest<TResponse>
    {
    }
}
