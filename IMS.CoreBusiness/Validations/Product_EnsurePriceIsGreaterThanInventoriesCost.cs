using System.ComponentModel.DataAnnotations;

namespace IMS.CoreBusiness.Validations;

public class Product_EnsurePriceIsGreaterThanInventoriesCost : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        var product = validationContext.ObjectInstance as Product;

        if (product is not null)
        {
            if(!ValidatingPrice(product))
                return new ValidationResult($"The Product's price is less than inventory costs: {TotalInventoriesCost(product)}!",
                    new List<string>() { validationContext.MemberName });
        }
        return ValidationResult.Success;
    }

    private double TotalInventoriesCost(Product product)
    {
        if (product is null || product.ProductInventories is null) return 0;

        return product.ProductInventories.Sum(x => x.Inventory?.Price * x.InventoryQty ?? 0);
    }

    private bool ValidatingPrice(Product product)
    {
        if (product.ProductInventories is null || product.ProductInventories.Count <= 0) return false;

        if (TotalInventoriesCost(product) > product.Price) return false;

        return true;
    }
}