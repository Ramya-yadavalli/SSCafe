
using Microsoft.AspNetCore.Mvc;
using SSCafe.MenuManagement.Application.DTOs;
using SSCafe.MenuManagement.Application.Interfaces;
using SSCafe.MenuManagement.Application.Services;

namespace SSCafe.MenuManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MenuController : ControllerBase
    {
        private readonly MenuService _menuService;
        private readonly IFileStorageService _fileStorageService;

        public MenuController(
            MenuService menuService,
            IFileStorageService fileStorageService)
        {
            _menuService = menuService;
            _fileStorageService = fileStorageService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllMenus()
        {
            var menus = await _menuService.GetAllMenusAsync();
            return Ok(menus);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetMenuById(int id)
        {
            var menu = await _menuService.GetMenuByIdAsync(id);

            if (menu == null)
                return NotFound(new { message = "Menu not found." });

            return Ok(menu);
        }

        [HttpPost]
        public async Task<IActionResult> AddMenu(
            [FromForm] MenuDto menuDto)
        {
            if (menuDto.Image == null || menuDto.Image.Length == 0)
                return BadRequest(new { message = "Menu image is required." });

            menuDto.ImagePath =
                await _fileStorageService.UploadFileAsync(
                    menuDto.Image,
                    "menu");

            try
            {
                await _menuService.AddMenuAsync(menuDto);

                return Ok(new
                {
                    message = "Menu added successfully.",
                    imagePath = menuDto.ImagePath
                });
            }
            catch
            {
                await _fileStorageService.DeleteFileAsync(
                    menuDto.ImagePath);

                throw;
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMenu(
            int id,
            [FromForm] MenuDto menuDto)
        {
            if (id != menuDto.Id)
                return BadRequest(new { message = "Menu ID mismatch." });

            var existingMenu =
                await _menuService.GetMenuByIdAsync(id);

            if (existingMenu == null)
                return NotFound(new { message = "Menu not found." });

            string? newImagePath = null;

            if (menuDto.Image != null && menuDto.Image.Length > 0)
            {
                newImagePath =
                    await _fileStorageService.UploadFileAsync(
                        menuDto.Image,
                        "menu");

                menuDto.ImagePath = newImagePath;
            }
            else
            {
                menuDto.ImagePath = existingMenu.ImagePath;
            }

            try
            {
                await _menuService.UpdateMenuAsync(menuDto);

                if (!string.IsNullOrEmpty(newImagePath) &&
                    !string.IsNullOrEmpty(existingMenu.ImagePath))
                {
                    await _fileStorageService.DeleteFileAsync(
                        existingMenu.ImagePath);
                }

                return Ok(new
                {
                    message = "Menu updated successfully.",
                    imagePath = menuDto.ImagePath
                });
            }
            catch
            {
                if (!string.IsNullOrEmpty(newImagePath))
                {
                    await _fileStorageService.DeleteFileAsync(
                        newImagePath);
                }

                throw;
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMenu(int id)
        {
            var existingMenu =
                await _menuService.GetMenuByIdAsync(id);

            if (existingMenu == null)
                return NotFound(new { message = "Menu not found." });

            await _menuService.DeleteMenuAsync(id);

            if (!string.IsNullOrEmpty(existingMenu.ImagePath))
            {
                await _fileStorageService.DeleteFileAsync(
                    existingMenu.ImagePath);
            }

            return Ok(new
            {
                message = "Menu deleted successfully."
            });
        }
    }
}
