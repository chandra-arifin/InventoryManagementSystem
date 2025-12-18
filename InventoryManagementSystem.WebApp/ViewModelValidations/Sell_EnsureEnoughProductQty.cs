using System.ComponentModel.DataAnnotations;
using InventoryManagementSystem.WebApp.ViewModels;

namespace InventoryManagementSystem.WebApp.ViewModelValidations;

public class Sell_EnsureEnoughProductQty : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        var sellViewModel = validationContext.ObjectInstance as SellViewModel;

        if (sellViewModel is not null)
        {
            if (sellViewModel.Product is not null)
            {
                if (sellViewModel.Product.Qty < sellViewModel.Qty)
                {
                    return new ValidationResult(
                        $"There isn't enough product. There is only {sellViewModel.Product.Qty} in the warehouse.",
                        new[] { validationContext.MemberName });
                }
            }
        }
        
        return ValidationResult.Success;
    }
}