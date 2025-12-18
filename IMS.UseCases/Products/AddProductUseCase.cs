using IMS.CoreBusiness;
using IMS.UseCases.PluginInterfaces;

namespace IMS.UseCases.Products;

public class AddProductUseCase : IAddProductUseCase
{
    private readonly IProductRepository _product;

    public AddProductUseCase(IProductRepository product)
    {
        _product = product;
    }
    
    public async Task ExecuteAsync(Product product)
    {
        await _product.AddProductAsync(product);
    }
}