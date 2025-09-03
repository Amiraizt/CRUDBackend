using DatabandTask.Enums;

namespace DatabandTask.Dtos
{
    public class TaskListDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string DueDate { get; set; }
        public string Piority { get; set; }
        public string Status { get; set; }
    }
}
