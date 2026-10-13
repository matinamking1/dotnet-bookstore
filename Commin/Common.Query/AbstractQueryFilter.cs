using Common.Query.Filter;

namespace Common.Query
{
    public abstract class AbstractQueryFilter<TResponse, TParam> : IQuery<TResponse>
        where TResponse : AbstractBaseFilter
        where TParam : AbstractBaseFilterParam
    {
        public TParam FilterParams { get; set; }

        public AbstractQueryFilter(TParam filterParams)
        {
            FilterParams = filterParams;
        }
    }
}