using System.ComponentModel.DataAnnotations;

namespace InventoryHub.DTOs;

// Estructura JSON estandarizada para todas las respuestas de la API
public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public int? Total { get; set; }

    public static ApiResponse<T> Ok(T data, string message = "Operación exitosa", int? total = null) =>
        new() { Success = true, Message = message, Data = data, Total = total };

    public static ApiResponse<T> Fail(string message) =>
        new() { Success = false, Message = message };
}

public class CreateProductDto
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(150, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "La categoría es obligatoria.")]
    public int CategoryId { get; set; }

    [Range(0.01, 99999.99, ErrorMessage = "El precio debe ser mayor a 0.")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo.")]
    public int Stock { get; set; }

    [Range(0, int.MaxValue)]
    public int MinStock { get; set; } = 10;

    [Required(ErrorMessage = "El SKU es obligatorio.")]
    public string Sku { get; set; } = string.Empty;
}

public class UpdateProductDto : CreateProductDto
{
    public bool IsActive { get; set; } = true;
}
