using POSSystem.Data;
using POSSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace POSSystem.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext _context;

        public CategoryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Category> GetAll()
        {
            return _context.Categories.Include(c => c.Products).ToList();
        }

        public IEnumerable<Category> GetActiveCategories()
        {
            return _context.Categories.Where(c => c.IsActive).ToList();
        }

        public Category GetById(int id)
        {
            return _context.Categories.Find(id);
        }
    }
}
