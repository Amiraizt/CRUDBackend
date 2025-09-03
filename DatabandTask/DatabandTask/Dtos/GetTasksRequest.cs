using DatabandTask.Common.Shared;
using DatabandTask.Enums;

namespace DatabandTask.Dtos
{
    public class GetTasksRequest : PaginationRequest
    {
        public Status? FilterByStatus { get; set; }
        public TaskPiority? FilterByPiority { get; set; }
    }
}
