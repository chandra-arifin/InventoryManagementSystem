using IMS.CoreBusiness;

namespace IMS.UseCases.PluginInterfaces;

public interface IInventoryTransactionRepository
{
    Task PurchaseAsync(string poNo, Inventory inventory, int qty, string doneBy, double inventoryPrice);
    
    Task ProduceAsync(string productionNo, Inventory inventory, int qty, string doneBy, double inventoryPrice);
    Task<IEnumerable<InventoryTransaction>> GetInventoryTransactionAsync(string inventoryName, DateTime? fromDate, DateTime? toDate, InventoryTransactionType? activityType);
}