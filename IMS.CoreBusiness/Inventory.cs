using System.ComponentModel.DataAnnotations;
using IMS.CoreBusiness.Validations;

namespace IMS.CoreBusiness;

public class Inventory
{
    public int Id { get; set; }

    [Required]
    [StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [Range(0, int.MaxValue, ErrorMessage =  "Quantity must be greater than or equal to 0")]
    public int Qty { get; set; }

    [Range(0, int.MaxValue, ErrorMessage =  "Price must be greater than or equal to 0")]
    public double Price { get; set; }
    
    [Product_EnsurePriceIsGreaterThanInventoriesCost]
    public List<ProductInventory> ProductInventories { get; set; } = new();

}

