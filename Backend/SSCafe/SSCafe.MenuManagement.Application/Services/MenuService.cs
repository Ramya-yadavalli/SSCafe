
using SSCafe.MenuManagement.Application.DTOs;
using SSCafe.MenuManagement.Application.Interfaces;
using SSCafe.MenuManagement.Domain.Entities;

namespace SSCafe.MenuManagement.Application.Services
{
    public class MenuService
    {
        private readonly IMenu _menuRepository;

        public MenuService(IMenu menuRepository)
        {
            _menuRepository = menuRepository;
        }

        public async Task<List<MenuDto>> GetAllMenusAsync()
        {
            var menus = await _menuRepository.GetAllMenusAsync();

            return menus.Select(menu => new MenuDto
            {
                Id = menu.Id,
                MenuTitle = menu.MenuTitle,
                Description = menu.Description,
                Price = menu.Price,
                ImagePath = menu.ImagePath
            }).ToList();
        }

        public async Task<MenuDto?> GetMenuByIdAsync(int menuId)
        {
            var menu = await _menuRepository.GetMenuByIdAsync(menuId);

            if (menu == null)
            {
                return null;
            }

            return new MenuDto
            {
                Id = menu.Id,
                MenuTitle = menu.MenuTitle,
                Description = menu.Description,
                Price = menu.Price,
                ImagePath = menu.ImagePath
            };
        }

        public async Task AddMenuAsync(MenuDto menuDto)
        {
            var menu = new Menu
            {
                MenuTitle = menuDto.MenuTitle,
                Description = menuDto.Description,
                Price = menuDto.Price,
                ImagePath = menuDto.ImagePath
            };

            await _menuRepository.AddMenuAsync(menu);
        }

        public async Task UpdateMenuAsync(MenuDto menuDto)
        {
            var menu = new Menu
            {
                Id = menuDto.Id,
                MenuTitle = menuDto.MenuTitle,
                Description = menuDto.Description,
                Price = menuDto.Price,
                ImagePath = menuDto.ImagePath
            };

            await _menuRepository.UpdateMenuAsync(menu);
        }

        public async Task DeleteMenuAsync(int menuId)
        {
            await _menuRepository.DeleteMenuAsync(menuId);
        }
    }
}
