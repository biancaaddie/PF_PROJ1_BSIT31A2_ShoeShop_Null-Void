using ShoeShop.Services.DTOs;

namespace ShoeShop.Services.Interfaces;

public interface IInventoryService
{
    // Shoe Management
    Task<ShoeDto?> GetShoeByIdAsync(int id);
    Task<IEnumerable<ShoeDto>> GetAllShoesAsync();
    Task<IEnumerable<ShoeDto>> GetShoesByBrandAsync(string brand);
    Task<IEnumerable<ShoeDto>> GetActiveShoesAsync();
    Task<ShoeDto> CreateShoeAsync(CreateShoeDto createShoeDto);
    Task<ShoeDto> UpdateShoeAsync(int id, CreateShoeDto updateShoeDto);
    Task<bool> DeleteShoeAsync(int id);
    Task<bool> ToggleShoeStatusAsync(int id);

    // Color Variation Management
    Task<ShoeColorVariationDto?> GetColorVariationByIdAsync(int id);
    Task<IEnumerable<ShoeColorVariationDto>> GetColorVariationsByShoeIdAsync(int shoeId);
    Task<IEnumerable<ShoeColorVariationDto>> GetAllColorVariationsAsync();
    Task<ShoeColorVariationDto> CreateColorVariationAsync(int shoeId, CreateColorVariationDto createColorVariationDto);
    Task<ShoeColorVariationDto> UpdateColorVariationAsync(int id, CreateColorVariationDto updateColorVariationDto);
    Task<bool> DeleteColorVariationAsync(int id);

    // Stock Management
    Task<bool> AdjustStockAsync(int colorVariationId, int quantity, string reason, string adjustedBy);
    Task<bool> UpdateStockQuantityAsync(int colorVariationId, int newQuantity, string reason, string updatedBy);
    Task<bool> UpdateReorderLevelAsync(int colorVariationId, int newReorderLevel);

    // Stock Queries
    Task<IEnumerable<ShoeColorVariationDto>> GetLowStockItemsAsync();
    Task<IEnumerable<ShoeColorVariationDto>> GetOutOfStockItemsAsync();
    Task<IEnumerable<ShoeColorVariationDto>> GetItemsNeedingReorderAsync();
    Task<int> GetTotalStockQuantityAsync();
    Task<decimal> GetTotalInventoryValueAsync();

    // Business Logic Queries
    Task<bool> HasSufficientStockAsync(int colorVariationId, int requiredQuantity);
    Task<decimal> CalculateInventoryValueByBrandAsync(string brand);
    Task<IEnumerable<BrandPerformanceDto>> GetBrandPerformanceAsync();

    // Search and Filtering
    Task<IEnumerable<ShoeDto>> SearchShoesAsync(string searchTerm);
    Task<IEnumerable<ShoeColorVariationDto>> SearchColorVariationsAsync(string searchTerm);
    Task<IEnumerable<ShoeDto>> GetShoesByPriceRangeAsync(decimal minPrice, decimal maxPrice);

    // Supplier Management
    Task<SupplierDto?> GetSupplierByIdAsync(int id);
    Task<IEnumerable<SupplierDto>> GetAllSuppliersAsync();
    Task<IEnumerable<SupplierDto>> GetActiveSuppliersAsync();
    Task<SupplierDto> CreateSupplierAsync(CreateSupplierDto createSupplierDto);
    Task<SupplierDto> UpdateSupplierAsync(int id, CreateSupplierDto updateSupplierDto);
    Task<bool> DeleteSupplierAsync(int id);
    Task<bool> ToggleSupplierStatusAsync(int id);
}

// Supporting DTOs for the interface
public class CreateColorVariationDto
{
    public string ColorName { get; set; } = string.Empty;
    public string? HexCode { get; set; }
    public int StockQuantity { get; set; } = 0;
    public int ReorderLevel { get; set; } = 5;
    public bool IsActive { get; set; } = true;
}

public class CreateSupplierDto
{
    public string Name { get; set; } = string.Empty;
    public string? ContactEmail { get; set; }
    public string? ContactPhone { get; set; }
    public string? Address { get; set; }
    public bool IsActive { get; set; } = true;
}
