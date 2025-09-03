using DatabandTask.Enums;
using System.ComponentModel.DataAnnotations;

namespace DatabandTask.Data.Entities
{
    public class DailyTask
    {
        [Key]
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DueDate { get; set; }
        public TaskPiority Piority { get; set; } 
        public Status Status {  get; set; }

    }
}
