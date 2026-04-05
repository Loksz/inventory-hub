using InventoryHub.Models;
using InventoryHub.DTOs;

namespace InventoryHub.Services;

public interface IInventoryService
{
    IEnumerable<Product> GetAll(string? search = null, int? categoryId = null);
    Product? GetById(int id);
    Product Create(CreateProductDto dto);
    Product? Update(int id, UpdateProductDto dto);
    bool Delete(int id);
    bool SkuExists(string sku, int? excludeId = null);
    IEnumerable<Category> GetCategories();
    IEnumerable<Product> GetLowStock();
}

public class InventoryService : IInventoryService
{
    private readonly List<Category> _categories = new()
    {
        new Category { Id = 1, Name = "Electrónica",    Description = "Dispositivos y accesorios electrónicos" },
        new Category { Id = 2, Name = "Ropa",           Description = "Prendas de vestir y accesorios" },
        new Category { Id = 3, Name = "Alimentos",      Description = "Productos alimenticios y bebidas" },
        new Category { Id = 4, Name = "Hogar",          Description = "Artículos para el hogar" },
        new Category { Id = 5, Name = "Deportes",       Description = "Equipos y ropa deportiva" },
    };

    private readonly List<Product> _products = new()
    {
        new Product { Id=1, Name="Laptop Pro 15",      CategoryId=1, Price=1299.99m, Stock=25,  MinStock=5,  Sku="ELEC-001", Description="Laptop de alto rendimiento" },
        new Product { Id=2, Name="Teclado Inalámbrico",CategoryId=1, Price=49.99m,   Stock=8,   MinStock=10, Sku="ELEC-002", Description="Teclado bluetooth compacto" },
        new Product { Id=3, Name="Monitor 27\"",        CategoryId=1, Price=349.99m,  Stock=15,  MinStock=5,  Sku="ELEC-003", Description="Monitor Full HD" },
        new Product { Id=4, Name="Camiseta Deportiva",  CategoryId=2, Price=24.99m,   Stock=120, MinStock=20, Sku="ROPA-001", Description="Tela transpirable" },
        new Product { Id=5, Name="Pantalón Jogger",     CategoryId=2, Price=39.99m,   Stock=75,  MinStock=15, Sku="ROPA-002", Description="Pantalón deportivo cómodo" },
        new Product { Id=6, Name="Café Molido 500g",    CategoryId=3, Price=12.99m,   Stock=200, MinStock=50, Sku="ALIM-001", Description="Café de origen colombiano" },
        new Product { Id=7, Name="Aceite de Oliva 1L",  CategoryId=3, Price=8.99m,    Stock=6,   MinStock=30, Sku="ALIM-002", Description="Aceite extra virgen" },
        new Product { Id=8, Name="Silla Ergonómica",    CategoryId=4, Price=289.99m,  Stock=12,  MinStock=5,  Sku="HOGAR-001",Description="Silla de oficina ajustable" },
        new Product { Id=9, Name="Lámpara LED",         CategoryId=4, Price=34.99m,   Stock=3,   MinStock=10, Sku="HOGAR-002",Description="Lámpara de escritorio" },
        new Product { Id=10,Name="Balón de Fútbol",     CategoryId=5, Price=29.99m,   Stock=45,  MinStock=10, Sku="DEP-001",  Description="Balón oficial tamaño 5" },
    };

    private int _nextId = 11;

    public IEnumerable<Product> GetAll(string? search = null, int? categoryId = null)
    {
        var query = _products.Where(p => p.IsActive);
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p =>
                p.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                p.Sku.Contains(search, StringComparison.OrdinalIgnoreCase));
        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId.Value);
        return query.ToList();
    }

    public Product? GetById(int id) => _products.FirstOrDefault(p => p.Id == id);

    public Product Create(CreateProductDto dto)
    {
        var product = new Product
        {
            Id = _nextId++,
            Name = dto.Name,
            Description = dto.Description,
            CategoryId = dto.CategoryId,
            Price = dto.Price,
            Stock = dto.Stock,
            MinStock = dto.MinStock,
            Sku = dto.Sku.ToUpper(),
            CreatedAt = DateTime.UtcNow
        };
        _products.Add(product);
        return product;
    }

    public Product? Update(int id, UpdateProductDto dto)
    {
        var product = GetById(id);
        if (product == null) return null;
        product.Name = dto.Name;
        product.Description = dto.Description;
        product.CategoryId = dto.CategoryId;
        product.Price = dto.Price;
        product.Stock = dto.Stock;
        product.MinStock = dto.MinStock;
        product.Sku = dto.Sku.ToUpper();
        product.IsActive = dto.IsActive;
        return product;
    }

    public bool Delete(int id)
    {
        var product = GetById(id);
        if (product == null) return false;
        product.IsActive = false;
        return true;
    }

    public bool SkuExists(string sku, int? excludeId = null) =>
        _products.Any(p => p.Sku.Equals(sku, StringComparison.OrdinalIgnoreCase) && p.Id != excludeId);

    public IEnumerable<Category> GetCategories() => _categories.ToList();

    public IEnumerable<Product> GetLowStock() =>
        _products.Where(p => p.IsActive && p.Stock < p.MinStock).ToList();
}
