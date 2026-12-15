using System;
using System.Collections.Generic;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.Data.Repositories;

namespace Ordlist.Business.Services
{
    public class MenuService
    {
        private readonly MenuRepository _repo;

        public MenuService(MenuRepository repo)
        {
            _repo = repo;
        }

        public List<Category> GetCategories() => _repo.GetCategories();

        public List<MenuItem> GetMenuItems(string? keyword = null, int? categoryId = null, MenuItemStatus? status = null)
            => _repo.GetMenuItems(keyword, categoryId, status);

        public (bool Success, string Message) SaveMenuItem(MenuItem item)
        {
            if (string.IsNullOrWhiteSpace(item.ItemCode))
                return (false, "Mã món không được để trống!");
            if (string.IsNullOrWhiteSpace(item.ItemName))
                return (false, "Tên món không được để trống!");
            if (item.UnitPrice < 0)
                return (false, "Đơn giá không được âm!");
            if (item.CategoryId <= 0)
                return (false, "Vui lòng chọn nhóm món!");

            try
            {
                if (item.MenuItemId <= 0)
                {
                    item.MenuItemId = _repo.AddMenuItem(item);
                    return (true, $"Đã thêm món [{item.ItemCode}] {item.ItemName}.");
                }
                else
                {
                    _repo.UpdateMenuItem(item);
                    return (true, $"Đã cập nhật món [{item.ItemCode}] {item.ItemName}.");
                }
            }
            catch (Exception ex) when (ex.Message.Contains("UNIQUE"))
            {
                return (false, $"Mã món '{item.ItemCode}' đã tồn tại!");
            }
        }

        public void ToggleStatus(int menuItemId, MenuItemStatus currentStatus)
        {
            var next = currentStatus == MenuItemStatus.Available
                ? MenuItemStatus.OutOfStock
                : MenuItemStatus.Available;
            _repo.ToggleStatus(menuItemId, next);
        }

        public void DeleteMenuItem(int menuItemId) => _repo.SoftDeleteMenuItem(menuItemId);
    }
}
