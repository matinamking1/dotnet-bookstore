using Common.Query.Dtos;

namespace Common.Query.Pagination
{
    public abstract class PagedFilterResult<TData, TParameters> : PagedFilterResult
        where TData : BaseDto
        where TParameters : PaginationParameters, new()
    {
        private List<TData> _data = new();
        private TParameters _filterParams = new();

        public List<TData> Data
        {
            get => _data;
            set
            {
                ArgumentNullException.ThrowIfNull(value);
                _data = value;
            }
        }

        public TParameters FilterParams
        {
            get => _filterParams;
            set
            {
                ArgumentNullException.ThrowIfNull(value);
                _filterParams = value;
            }
        }
    }
}
