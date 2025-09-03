using AutoMapper;
using DatabandTask.Common;
using DatabandTask.Common.Shared;
using DatabandTask.Data.Entities;
using DatabandTask.Dtos;
using DatabandTask.Repositories.Interfaces;
using DatabandTask.Services.Interfaces;
using System.Linq.Expressions;

namespace DatabandTask.Services
{
    public class DailyTaskService : IDailyTaskService
    {
        private readonly IMapper _mapper;
        private readonly IRepository<DailyTask> _repository;

        public DailyTaskService(IMapper mapper, IRepository<DailyTask> repository)
        {
            _mapper = mapper;
            _repository = repository;
        }

        public async Task<(DailyTaskDto task, bool result, string message)> CreateTask(CreateTaskDto dto)
        {
            try
            {
                var entity = _mapper.Map<DailyTask>(dto);
                await _repository.AddAsync(entity);
                await _repository.SaveChangesAsync();
                var newTask = _mapper.Map<DailyTaskDto>(entity);
                return (newTask, true, Consts.SUCCESS_MSG);
            }
            catch (Exception ex)
            {
                return (null, false, Consts.FAILURE_MSG);
            }

        }
        public async Task<(DailyTaskDto task, bool result, string message)> UpdateTask(UpdateTaskDto dto)
        {
            try
            {
                var entity = await _repository.GetByIdAsync(dto.Id);
                if (entity != null)
                {
                    _mapper.Map(dto, entity);
                    _repository.Update(entity);
                    await _repository.SaveChangesAsync();
                    var updatedTask = _mapper.Map<DailyTaskDto>(entity);
                    return (updatedTask, true, Consts.SUCCESS_MSG);
                }
                else
                    return (null, false, Consts.NOT_FOUND_MSG);
            }
            catch (Exception ex)
            {
                return (null, false, Consts.FAILURE_MSG);
            }
        }
        public async Task<( PagedResponse tasks, bool result, string message)> GetAllTasks(GetTasksRequest request)
        {
            try
            {
                var queryParameters = new QueryParameters<DailyTask>
                {
                    Page = request.PageNumber,
                    PageSize = request.PageSize,
                    Includes = null,

                };
                Expression<Func<DailyTask, bool>> expression = null;
                if (request.FilterByStatus.HasValue)
                {
                    expression = a => a.Status == request.FilterByStatus;
                }
                if (request.FilterByPiority.HasValue)
                {
                    expression = expression == null ? a => a.Piority == request.FilterByPiority : expression.AndAlso(a => a.Piority == request.FilterByPiority);
                }

                queryParameters.Filter = expression;

                var result = await _repository.GetAllAsync(queryParameters);

                var tasksList = _mapper.Map<IEnumerable<TaskListDto>>(result.Items);
                var pagedResult = new PagedResponse { Items = tasksList ,TotalCount = result.TotalCount, Page = result.Page,PageSize = result.PageSize};
                return (pagedResult, true, Consts.SUCCESS_MSG);
            }
            catch (Exception ex)
            {
                return (null, false, Consts.FAILURE_MSG);
            }
        }
        public async Task<(bool result, string message)> DeleteTask(int id)
        {
            try
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                    return (false, Consts.NOT_FOUND_MSG);

                _repository.Delete(entity);
                await _repository.SaveChangesAsync();

                return (true, Consts.SUCCESS_MSG);
            }
            catch (Exception ex)
            {
                return (false, Consts.FAILURE_MSG);
            }
        }
        public async Task<(DailyTaskDto task, bool result, string message)> GetById(int id)
        {
            try
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity != null)
                {
                    var task = _mapper.Map<DailyTaskDto>(entity);
                    return (task, true, Consts.SUCCESS_MSG);
                }
                else
                    return (null, false, Consts.NOT_FOUND_MSG);
            }
            catch (Exception ex)
            {
                return (null, false, Consts.FAILURE_MSG);
            }
        }

    }
}
