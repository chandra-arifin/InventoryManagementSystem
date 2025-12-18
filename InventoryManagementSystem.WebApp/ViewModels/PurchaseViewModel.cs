using System.ComponentModel.DataAnnotations;

namespace InventoryManagementSystem.WebApp.ViewModels;

public class PurchaseViewModel
{
    [Required]
    public string  PONo { get; set; } = string.Empty;
    
    [Range(minimum:1, maximum:int.MaxValue, ErrorMessage = "You Have to select an Inventory")]
    public int InventoryId { get; set; }
    
    [Range(minimum:1, maximum:int.MaxValue, ErrorMessage = "Qty Has to be greater or equal to 1")]
    public int Qty { get; set; }

    public double Price { get; set; }

}