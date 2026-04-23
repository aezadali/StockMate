using System.Collections.Generic;
using SIMS.Models;

namespace SIMS.Services.Interfaces
{
    public interface IProductService
    {
        List<Product> GetAllProducts();
        void AddProduct(Product p);
        void UpdateProduct(Product p);
        void DeleteProduct(int id);
    }
}
