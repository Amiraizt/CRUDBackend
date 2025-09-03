using DatabandTask.Common.Shared;
using DatabandTask.Data.Entities;
using DatabandTask.Dtos;

namespace DatabandTask.Services.Interfaces
{
    public interface IDailyTaskService
    {
        Task<(PagedResponse tasks, bool result, string message)> GetAllTasks(GetTasksRequest request);
        Task<(DailyTaskDto task, bool result, string message)> UpdateTask(UpdateTaskDto dto);
        Task<(bool result, string message)> DeleteTask(int id);
        Task<(DailyTaskDto task, bool result, string message)> CreateTask(CreateTaskDto dto);
        Task<(DailyTaskDto task, bool result, string message)> GetById(int id);


    }
}
