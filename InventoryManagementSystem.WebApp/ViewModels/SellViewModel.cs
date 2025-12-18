using System.ComponentModel.DataAnnotations;
using IMS.CoreBusiness;
using InventoryManagementSystem.WebApp.ViewModelValidations;

namespace InventoryManagementSystem.WebApp.ViewModels;

public class SellViewModel
{
    [Required]
    public string SONo { get; set; }

    [Range(minimum:1, maximum:int.MaxValue, ErrorMessage = "You Have to select a Product")]
    public int ProductId { get; set; }

    [Range(minimum:1, maximum:int.MaxValue, ErrorMessage = "Qty Has to be greater or equal to 1")]
    [Sell_EnsureEnoughProductQty]
    public int Qty { get; set; }

    [Range(minimum:0, maximum:int.MaxValue, ErrorMessage = "Price Has to be greater or equal to 0")]
    public double Price { get; set; }
    
    public Product? Product { get; set; } 
}

