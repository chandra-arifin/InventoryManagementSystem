using IMS.CoreBusiness;

namespace IMS.UseCases.PluginInterfaces;

public interface IProductTransactionRepository
{
    Task ProduceAsync(Product product, string productionNo, int qty, double price, string doneBy);
    Task SellProductAsync(string soNo, Product product, int qty, double price, string doneBy);
    Task<IEnumerable<ProductTransaction>> GetProductTransactionAsync(string productName, DateTime? fromDate, DateTime? toDate, ProductTransactionType? activityType);
}