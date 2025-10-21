using Api_Relations_Mapper_Task.Data;
using Api_Relations_Mapper_Task.DTOs.Category;
using Api_Relations_Mapper_Task.Helpers.Exceptions;
using Api_Relations_Mapper_Task.Models;
using Api_Relations_Mapper_Task.Services.Interfaces;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Api_Relations_Mapper_Task.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        public CategoryService(AppDbContext context,IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task CreateAsync(CategoryCreateDto model)
        {
            var category = _mapper.Map<Category>(model);
            await _context.AddAsync(category);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null) throw new NotFoundException("Category notfound");

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
        }

        public async Task EditAsync(int id, CategoryEditDto request)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null) throw new NotFoundException("Category notfound");

            category.Name = request.Name;
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<CategoryDto>> GetAllAsync()
        {
            var cagetories =  await _context.Categories.ToListAsync();
            return _mapper.Map<IEnumerable<CategoryDto>>(cagetories);
        }

        public async Task<CategoryDto> GetByIdAsync(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null) throw new NotFoundException("Category notfound");

            return new CategoryDto { Id=category.Id, Name = category.Name };
        }

    }
}