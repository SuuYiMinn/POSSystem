using POSSystem.Models;

namespace POSSystem.Repositories
{
    public interface ICategoryRepository
    {
        IEnumerable<Category> GetAll();
        IEnumerable<Category> GetActiveCategories();
        Category GetById(int id);
    }
}
