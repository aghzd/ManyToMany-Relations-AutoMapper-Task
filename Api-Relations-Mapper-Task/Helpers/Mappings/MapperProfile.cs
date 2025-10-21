using Api_Relations_Mapper_Task.DTOs.Category;
using Api_Relations_Mapper_Task.Models;
using AutoMapper;

namespace Api_Relations_Mapper_Task.Helpers.Mappings
{
    public class MapperProfile:Profile
    {
        public MapperProfile()
        {
            CreateMap<CategoryCreateDto, Category>();
            CreateMap<Category  , CategoryDto>();


        }
    }
}
