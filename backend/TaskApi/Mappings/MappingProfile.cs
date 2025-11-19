using AutoMapper;
using TaskApi.DTOs;
using TaskApi.Models;

namespace TaskApi.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // TaskItem -> TaskResponseDto
            CreateMap<TaskItem, TaskResponseDto>();

            // TaskCreateDto -> TaskItem
            CreateMap<TaskCreateDto, TaskItem>()
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.Now));

            // TaskUpdateDto -> TaskItem
            CreateMap<TaskUpdateDto, TaskItem>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());
        }
    }
}