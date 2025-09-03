using DatabandTask.Enums;

namespace DatabandTask.Dtos
{
    public class DailyTaskDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DueDate { get; set; }
        public TaskPiority Piority { get; set; }
        public Status Status { get; set; }
    }
}
