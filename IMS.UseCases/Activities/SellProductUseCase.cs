using IMS.CoreBusiness;
using IMS.UseCases.PluginInterfaces;

namespace IMS.UseCases.Activities;

public class SellProductUseCase : ISellProductUseCase
{
    private readonly IProductTransactionRepository _productTransactionRepository;
    private readonly IProductRepository _productRepository;

    public SellProductUseCase(IProductTransactionRepository productTransactionRepository,
        IProductRepository productRepository)
    {
        _productTransactionRepository = productTransactionRepository;
        _productRepository = productRepository;
    }
    
    public async Task ExecuteAsync(string SONo, Product product, int qty, double price, string doneBy)
    {
        await _productTransactionRepository.SellProductAsync(SONo, product, qty, price, doneBy);

        product.Qty -= qty;
        _productRepository.UpdateProductAsync(product);
    }
}