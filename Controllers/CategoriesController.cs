using Microsoft.AspNetCore.Mvc;
using InventoryHub.DTOs;
using InventoryHub.Services;

namespace InventoryHub.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly IInventoryService _service;

    public CategoriesController(IInventoryService service) => _service = service;

    // GET api/categories
    [HttpGet]
    public IActionResult GetAll()
    {
        var categories = _service.GetCategories().ToList();
        return Ok(ApiResponse<object>.Ok(categories, "Categorías obtenidas.", categories.Count));
    }
}
