namespace DatabandTask.Common.Shared
{
    public class PagedResponse
    {
        public object Items { get; set; } = new object();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
    }
}
