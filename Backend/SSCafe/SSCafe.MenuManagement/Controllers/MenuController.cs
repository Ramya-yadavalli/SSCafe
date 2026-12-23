
using Microsoft.AspNetCore.Mvc;
using SSCafe.MenuManagement.Application.DTOs;
using SSCafe.MenuManagement.Application.Services;

namespace SSCafe.MenuManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MenuController : ControllerBase
    {
        private readonly MenuService _menuService;

        public MenuController(MenuService menuService)
        {
            _menuService = menuService;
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
            {
                return NotFound(new
                {
                    message = "Menu not found."
                });
            }

            return Ok(menu);
        }

        [HttpPost]
        public async Task<IActionResult> AddMenu(
            [FromBody] MenuDto menuDto)
        {
            await _menuService.AddMenuAsync(menuDto);

            return Ok(new
            {
                message = "Menu added successfully."
            });
        }

        [HttpPut]
        public async Task<IActionResult> UpdateMenu(
            [FromBody] MenuDto menuDto)
        {
            try
            {
                await _menuService.UpdateMenuAsync(menuDto);

                return Ok(new
                {
                    message = "Menu updated successfully."
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new
                {
                    message = ex.Message
                });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMenu(int id)
        {
            try
            {
                await _menuService.DeleteMenuAsync(id);

                return Ok(new
                {
                    message = "Menu deleted successfully."
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new
                {
                    message = ex.Message
                });
            }
        }
    }
}
