using MediatR;

namespace Common.Query
{
    public interface IQueryHandler<TRequest, TResponse> : IRequestHandler<TRequest, TResponse>
        where TRequest : IQuery<TResponse> where TResponse : class
    {
        public Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken);
    }
}