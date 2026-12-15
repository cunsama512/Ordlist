using Ordlist.Core.Entities;
using Ordlist.Core.Interfaces;

namespace Ordlist.Data.Repositories;

public class MenuRepository : IMenuRepository
{
    private readonly DbHelper _dbHelper;
    private readonly List<Category> _categories = [];
    private readonly List<Product> _products = [];
    private int _nextProductId = 1;

    public MenuRepository(DbHelper dbHelper)
    {
        _dbHelper = dbHelper;
    }

    public IReadOnlyList<Category> GetCategories() => _categories.AsReadOnly();

    public IReadOnlyList<Product> GetProducts() => _products.AsReadOnly();

    public Product? GetProductById(int id) => _products.FirstOrDefault(p => p.Id == id);

    public int SaveProduct(Product product)
    {
        if (product.Id == 0)
        {
            product.Id = _nextProductId++;
            _products.Add(product);
        }
        return product.Id;
    }
}
