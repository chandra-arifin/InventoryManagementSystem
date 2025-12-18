namespace IMS.UseCases.Products;

public interface IDeleteProductUseCase
{
    Task ExecuteAsync(int id);
}