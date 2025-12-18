using IMS.CoreBusiness;

namespace IMS.UseCases.Activities;

public interface ISellProductUseCase
{
    Task ExecuteAsync(string SONo, Product product, int qty, double price, string doneBy);
}