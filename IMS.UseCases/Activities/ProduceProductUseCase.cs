using IMS.CoreBusiness;
using IMS.UseCases.PluginInterfaces;

namespace IMS.UseCases.Activities;

public class ProduceProductUseCase : IProduceProductUseCase
{
    private readonly IProductTransactionRepository _productTransactionRepository;
    private readonly IProductRepository _productRepository;

    public ProduceProductUseCase(IProductTransactionRepository productTransactionRepository,
        IProductRepository productRepository)
    {
        _productTransactionRepository = productTransactionRepository;
        _productRepository = productRepository;
    }
    
    public async Task ExecuteAsync(string productionNo, Product product, int qty, double price, string doneBy)
    {
        await _productTransactionRepository.ProduceAsync(product, productionNo, qty, price, doneBy);
        
        
        product.Qty += qty;
        await _productRepository.UpdateProductAsync(product);
    }
}