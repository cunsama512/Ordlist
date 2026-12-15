using Ordlist.Core.Entities;

namespace Ordlist.Core.Interfaces;

public interface IMenuRepository
{
    IReadOnlyList<Category> GetCategories();
    IReadOnlyList<Product> GetProducts();
    Product? GetProductById(int id);
    int SaveProduct(Product product);
}
