//using POSSystem.Models;
//using System.Collections.Generic;

//namespace POSSystem.Repositories
//{
//    public interface IProductRepository
//    {
//        List<Product> GetAllActiveProducts();
//        Product GetById(int id);
//    }
//}
using POSSystem.Models;

namespace POSSystem.Repositories
{
    public interface IProductRepository
    {
        IEnumerable<Product> GetAll();
        IEnumerable<Product> GetAllActiveProducts();
        Product GetById(int id);
        void Add(Product product);
        void Update(Product product);
        void Delete(int id);
        void Save();
    }
}
