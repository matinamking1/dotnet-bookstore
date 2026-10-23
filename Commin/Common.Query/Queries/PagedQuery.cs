using Common.Query.Pagination;

namespace Common.Query
{
    public abstract class PagedQuery<TResponse, TParameters> : IQuery<TResponse>
        where TResponse : PagedFilterResult
        where TParameters : PaginationParameters
    {
        private TParameters _filterParams;

        public TParameters FilterParams
        {
            get => _filterParams;
            set
            {
                ArgumentNullException.ThrowIfNull(value);
                _filterParams = value;
            }
        }

        protected PagedQuery(TParameters filterParams)
        {
            ArgumentNullException.ThrowIfNull(filterParams);
            _filterParams = filterParams;
        }
    }
}
