using Ordlist.Core.Entities;
using Ordlist.Core.Interfaces;

namespace Ordlist.Business.Services;

public class MenuService
{
    private readonly IMenuRepository _menuRepository;

    public MenuService(IMenuRepository menuRepository)
    {
        _menuRepository = menuRepository;
    }

    public IReadOnlyList<Category> GetCategories() => _menuRepository.GetCategories();

    public IReadOnlyList<Product> GetAvailableProducts() =>
        _menuRepository.GetProducts().Where(p => p.IsAvailable).ToList();

    public int SaveProduct(Product product) => _menuRepository.SaveProduct(product);
}
