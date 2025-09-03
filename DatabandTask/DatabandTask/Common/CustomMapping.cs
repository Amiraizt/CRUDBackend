using AutoMapper;
using DatabandTask.Data.Entities;
using DatabandTask.Dtos;

namespace DatabandTask.Common
{
    public class CustomMapping : Profile
    {
        public CustomMapping()
        {
            CreateMap<CreateTaskDto, DailyTask>().ReverseMap();
            CreateMap<UpdateTaskDto, DailyTask>().ReverseMap();
            CreateMap<DailyTaskDto, DailyTask>()
                //.ForMember(a=>a.Status , c=>c.MapFrom(src=>src.Status.ToString()))
                //.ForMember(a=>a.Piority , c=>c.MapFrom(src=>src.Piority.ToString()))
                .ReverseMap();

            CreateMap<TaskListDto, DailyTask>()
               .ForMember(a => a.Status, c => c.MapFrom(src => src.Status.ToString()))
               .ForMember(a => a.Piority, c => c.MapFrom(src => src.Piority.ToString()))
               .ForMember(a => a.DueDate, c => c.MapFrom(src => src.DueDate.ToString()))
               .ReverseMap();
        }

        
    }
}
