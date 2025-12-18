using IMS.CoreBusiness;

namespace IMS.UseCases.Activities;

public interface IProduceProductUseCase
{
    Task ExecuteAsync(string productionNo, Product product, int qty, double price, string doneBy);
}