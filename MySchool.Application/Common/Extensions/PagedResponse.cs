using MySchool.Shared.Wrappers;

namespace MySchool.Application.Common.Extensions
{
    public class PagedResponse<T> : Response<List<T>>
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
        public int TotalCount { get; set; }
        public bool HasPreviousPage => PageNumber > 1;
        public bool HasNextPage => PageNumber < TotalPages;

        public PagedResponse()
        {
            Data = new List<T>();
        }

        public PagedResponse(List<T> data, int totalCount, int pageNumber, int pageSize)
        {
            Data = data;
            TotalCount = totalCount;
            PageNumber = pageNumber;
            PageSize = pageSize;
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            Code = BusinessCode.Success;
            Succeeded = true;
            Timestamp = DateTime.UtcNow;
        }
    }
}
