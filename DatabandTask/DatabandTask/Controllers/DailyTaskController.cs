using DatabandTask.Common.Shared;
using DatabandTask.Dtos;
using DatabandTask.Services;
using DatabandTask.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DatabandTask.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DailyTaskController : ControllerBase
    {
        private readonly IDailyTaskService _taskService;
        public DailyTaskController(IDailyTaskService taskService)
        {
            _taskService = taskService;
        }

        [HttpPost("Create")]
        public async Task<IActionResult> Create( CreateTaskDto dto)
        {
            var result = await _taskService.CreateTask(dto);
            if (!result.result)
                return BadRequest(BaseResponse<string>.Fail(result.message));

            return Ok(BaseResponse<DailyTaskDto>.Ok(result.task, result.message));
        }

        [HttpPost("GetAll")]
        public async Task<IActionResult> GetAll(GetTasksRequest request)
        {
            var result = await _taskService.GetAllTasks(request);

            if (!result.result)
                return BadRequest(BaseResponse<string>.Fail(result.message));

            return Ok(BaseResponse<PagedResponse>.Ok(result.tasks, result.message));
        }
        [HttpGet("GetById")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _taskService.GetById(id);

            if (!result.result)
                return BadRequest(BaseResponse<string>.Fail(result.message));

            return Ok(BaseResponse<DailyTaskDto>.Ok(result.task, result.message));
        }
        [HttpDelete("Delete")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _taskService.DeleteTask(id);

            if (!result.result)
                return BadRequest(BaseResponse<string>.Fail(result.message));

            return Ok(BaseResponse<string>.Ok(null, result.message));
        }

        [HttpPut("Update")]
        public async Task<IActionResult> Update(UpdateTaskDto dto)
        {
            var result = await _taskService.UpdateTask(dto);

            if (!result.result)
                return BadRequest(BaseResponse<string>.Fail(result.message));

            return Ok(BaseResponse<DailyTaskDto>.Ok(result.task, result.message));
        }

    }
}
