using IMS.UseCases.PluginInterfaces;

namespace IMS.UseCases.Products;

public class DeleteProductUseCase : IDeleteProductUseCase
{
    private readonly IProductRepository _productRepository;

    public DeleteProductUseCase(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }
    
    public async Task ExecuteAsync(int id)
    {
        await _productRepository.DeleteProductByIdAsync(id);
    }
}