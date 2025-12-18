using System.ComponentModel.DataAnnotations;
using InventoryManagementSystem.WebApp.ViewModels;

namespace InventoryManagementSystem.WebApp.ViewModelValidations;

public class Produce_EnsureEnoughInventoryQty : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        var produceViewModel = validationContext.ObjectInstance as ProduceViewModel;
        
        if(produceViewModel is not null)
        {
            if (produceViewModel.Product is not null)
            {
                foreach (var productInventory in produceViewModel.Product.ProductInventories)
                {
                    if (productInventory is not null && 
                        productInventory.InventoryQty * produceViewModel.Qty > productInventory.Inventory.Qty)
                    {
                        return new ValidationResult($"The Inventory ({productInventory.Inventory.Name}) is not enough to produce {produceViewModel.Qty}!",
                            new[]  { validationContext.MemberName });
                    }
                }
            }
        }
        
        return ValidationResult.Success;
    }
}