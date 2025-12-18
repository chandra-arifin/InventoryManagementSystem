using System.ComponentModel.DataAnnotations;
using IMS.CoreBusiness;
using InventoryManagementSystem.WebApp.ViewModelValidations;

namespace InventoryManagementSystem.WebApp.ViewModels;

public class ProduceViewModel
{
    
    [Required]
    public string  ProductionNo { get; set; } = string.Empty;
    
    [Range(minimum:1, maximum:int.MaxValue, ErrorMessage = "You Have to select an Product")]
    public int ProductId { get; set; }
    
    [Produce_EnsureEnoughInventoryQty]
    [Range(minimum:1, maximum:int.MaxValue, ErrorMessage = "Qty Has to be greater or equal to 1")]
    public int Qty { get; set; }

    public Product? Product { get; set; } = null;

}