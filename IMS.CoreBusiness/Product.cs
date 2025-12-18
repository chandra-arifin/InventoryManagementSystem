using System.ComponentModel.DataAnnotations;
using IMS.CoreBusiness.Validations;

namespace IMS.CoreBusiness;

public class Product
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
    
    public void AddInventory(Inventory inventory)
    {
        if (!ProductInventories.Any(x => x.Inventory is not null && x.Inventory.Name.Equals(inventory.Name)))
        {
            ProductInventories.Add(new()
            {
                InventoryId = inventory.Id,
                Inventory = inventory,
                InventoryQty = 1,
                ProductId = Id,
                Product = this
            });
        }
    }

    public void RemoveInventory(ProductInventory prodInv)
    {
        ProductInventories?.Remove(prodInv);
    }
    
}

