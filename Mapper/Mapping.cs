using AutoMapper;
using Course.DTOs;
using Course.Model;

namespace Course.Mapping
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            // Entity -> Response DTO
            CreateMap<Course.Model.Course, CreateCourseDto>();
            CreateMap<Section, SectionCourseDto>();

            // Create DTO -> Entity
            CreateMap<CreateCourseDto, Course.Model.Course>();
            CreateMap<SectionCourseDto, Section>();

            // Update DTO -> Entity
            CreateMap<UpdateCourseDto, Course.Model.Course>();
            CreateMap<UpdateSectionDto, Section>();
        }
    }
}