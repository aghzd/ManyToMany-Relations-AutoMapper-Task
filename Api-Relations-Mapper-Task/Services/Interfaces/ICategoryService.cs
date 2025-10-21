using Api_Relations_Mapper_Task.DTOs.Category;

namespace Api_Relations_Mapper_Task.Services.Interfaces
{
    public interface ICategoryService
    {
        Task CreateAsync(CategoryCreateDto model);
        Task<IEnumerable<CategoryDto>> GetAllAsync();
        Task<CategoryDto> GetByIdAsync(int id);
        Task EditAsync(int id,CategoryEditDto request);
        Task DeleteAsync(int id);
    }
}
