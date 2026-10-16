using Common.Query.Filter;

namespace Common.Query
{
    public abstract class AbstractQueryFilter<TResponse, TParam> : IQuery<TResponse>
        where TResponse : AbstractFilter
        where TParam : AbstractFilterParam
    {
        public TParam FilterParams { get; set; }

        public AbstractQueryFilter(TParam filterParams)
        {
            ArgumentNullException.ThrowIfNull(filterParams);
            FilterParams = filterParams;
        }
    }
}