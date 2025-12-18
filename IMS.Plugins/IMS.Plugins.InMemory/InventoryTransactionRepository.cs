using IMS.CoreBusiness;
using IMS.UseCases.PluginInterfaces;

namespace IMS.Plugins.InMemory;

public class InventoryTransactionRepository : IInventoryTransactionRepository
{
    private readonly IInventoryRepository _inventoryRepository;
    public List<InventoryTransaction> _inventoryTransactions = new();

    public InventoryTransactionRepository(IInventoryRepository inventoryRepository)
    {
        _inventoryRepository = inventoryRepository;
    }

    public Task PurchaseAsync(string poNo, Inventory inventory, int qty, string doneBy, double inventoryPrice)
    {
        _inventoryTransactions.Add(new()
        {
            PONo = poNo,
            InventoryId = inventory.Id,
            QtyBefore = inventory.Qty,
            QtyAfter = inventory.Qty + qty,
            ActivityType = InventoryTransactionType.PurchaseInventory,
            TransactionDate = DateTime.Now,
            DoneBy = doneBy,
            Price = inventoryPrice,
            Inventory = inventory,
        });

        return Task.CompletedTask;
    }

    public Task ProduceAsync(string productionNo, Inventory inventory, int qty, string doneBy, double inventoryPrice)
    {
        _inventoryTransactions.Add(new()
        {
            ProductionNo = productionNo,
            InventoryId = inventory.Id,
            QtyBefore = inventory.Qty,
            QtyAfter = inventory.Qty - qty,
            ActivityType = InventoryTransactionType.ProduceProduct,
            TransactionDate = DateTime.Now,
            DoneBy = doneBy,
            Price = inventoryPrice,
        });

        return Task.CompletedTask;
    }

    public async Task<IEnumerable<InventoryTransaction>> GetInventoryTransactionAsync(string inventoryName,
        DateTime? fromDate, DateTime? toDate,
        InventoryTransactionType? activityType)
    {
        var inventories = (await _inventoryRepository.GetInventoriesByNameAsync(string.Empty)).ToList();


        var query = from it in _inventoryTransactions
            join inv in inventories on it.InventoryId equals inv.Id
            where (string.IsNullOrWhiteSpace(inventoryName) ||
                   inv.Name.ToLower().IndexOf(inventoryName.ToLower()) >= 0) &&
                  (!fromDate.HasValue || it.TransactionDate >= fromDate.Value.Date) &&
                  (!toDate.HasValue || it.TransactionDate <= toDate.Value.Date) &&
                  (!activityType.HasValue || it.ActivityType == activityType)
                  select new InventoryTransaction()
            {
                Inventory = inv,
                InventoryTransactionId = it.InventoryTransactionId,
                ProductionNo = it.ProductionNo,
                PONo = it.PONo,
                InventoryId =  it.InventoryId,
                QtyBefore =  it.QtyBefore,
                ActivityType =  it.ActivityType,
                QtyAfter =   it.QtyAfter,
                TransactionDate =  it.TransactionDate,
                DoneBy = it.DoneBy,
                Price = it.Price,
            };

        return query;
    }
}