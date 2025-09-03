using System.Linq.Expressions;

namespace DatabandTask.Common.Shared
{
    public class QueryParameters<T>
    {
        public int Page { get; set; } = 1;      
        public int PageSize { get; set; } = 10; 
        public Expression<Func<T, bool>>? Filter { get; set; } = null;
        public string[]? Includes { get; set; } = null;
    }
}
