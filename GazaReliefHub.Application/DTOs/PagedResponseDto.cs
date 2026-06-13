namespace GazaReliefHub.Application.DTOs.Common
{
    public class PagedResponseDto<T>
    {
        public IEnumerable<T> Data { get; set; } = new List<T>();
        public int PageNumber { get; set; }    // الصفحة الحالية
        public int PageSize { get; set; }      // عدد العناصر في الصفحة
        public int TotalCount { get; set; }    // إجمالي العناصر
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize); // إجمالي الصفحات
        public bool HasPreviousPage => PageNumber > 1;
        public bool HasNextPage => PageNumber < TotalPages;
    }
}