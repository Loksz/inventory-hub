using Microsoft.AspNetCore.Mvc;
using InventoryHub.DTOs;
using InventoryHub.Services;

namespace InventoryHub.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IInventoryService _service;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(IInventoryService service, ILogger<ProductsController> logger)
    {
        _service = service;
        _logger = logger;
    }

    // GET api/products?search=laptop&categoryId=1
    [HttpGet]
    public IActionResult GetAll([FromQuery] string? search, [FromQuery] int? categoryId)
    {
        var products = _service.GetAll(search, categoryId).ToList();
        _logger.LogInformation("Productos obtenidos: {Count}", products.Count);
        return Ok(ApiResponse<object>.Ok(products, "Productos obtenidos correctamente.", products.Count));
    }

    // GET api/products/low-stock
    [HttpGet("low-stock")]
    public IActionResult GetLowStock()
    {
        var products = _service.GetLowStock().ToList();
        return Ok(ApiResponse<object>.Ok(products, $"{products.Count} producto(s) con stock bajo.", products.Count));
    }

    // GET api/products/{id}
    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var product = _service.GetById(id);
        if (product == null)
            return NotFound(ApiResponse<object>.Fail($"No se encontró el producto con ID {id}."));
        return Ok(ApiResponse<object>.Ok(product));
    }

    // POST api/products
    [HttpPost]
    public IActionResult Create([FromBody] CreateProductDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        if (_service.SkuExists(dto.Sku))
            return Conflict(ApiResponse<object>.Fail($"Ya existe un producto con el SKU '{dto.Sku}'."));

        var product = _service.Create(dto);
        _logger.LogInformation("Producto creado: {Name} (ID {Id})", product.Name, product.Id);
        return CreatedAtAction(nameof(GetById), new { id = product.Id },
            ApiResponse<object>.Ok(product, "Producto creado correctamente."));
    }

    // PUT api/products/{id}
    [HttpPut("{id:int}")]
    public IActionResult Update(int id, [FromBody] UpdateProductDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        if (_service.SkuExists(dto.Sku, excludeId: id))
            return Conflict(ApiResponse<object>.Fail($"Ya existe otro producto con el SKU '{dto.Sku}'."));

        var product = _service.Update(id, dto);
        if (product == null)
            return NotFound(ApiResponse<object>.Fail($"No se encontró el producto con ID {id}."));

        _logger.LogInformation("Producto actualizado: ID {Id}", id);
        return Ok(ApiResponse<object>.Ok(product, "Producto actualizado correctamente."));
    }

    // DELETE api/products/{id}
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        if (!_service.Delete(id))
            return NotFound(ApiResponse<object>.Fail($"No se encontró el producto con ID {id}."));

        _logger.LogInformation("Producto eliminado: ID {Id}", id);
        return Ok(new ApiResponse<object> { Success = true, Message = "Producto eliminado correctamente." });
    }
}
