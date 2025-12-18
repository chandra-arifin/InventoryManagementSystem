using IMS.CoreBusiness;
using IMS.UseCases.PluginInterfaces;
using Microsoft.EntityFrameworkCore;

namespace IMS.Plugins.EFCoreSqlServer;

public class InventoryTransactionEFCoreRepository : IInventoryTransactionRepository
{
    private readonly IDbContextFactory<IMSContext> _contextFactory;

    public InventoryTransactionEFCoreRepository(IDbContextFactory<IMSContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task PurchaseAsync(string poNo, Inventory inventory, int qty, string doneBy, double inventoryPrice)
    {
        using var db = _contextFactory.CreateDbContext();

        db.InventoryTransactions?.Add(new()
        {
            PONo = poNo,
            InventoryId = inventory.Id,
            QtyBefore = inventory.Qty,
            QtyAfter = inventory.Qty + qty,
            ActivityType = InventoryTransactionType.PurchaseInventory,
            TransactionDate = DateTime.Now,
            DoneBy = doneBy,
            Price = inventoryPrice,
        });

        await db.SaveChangesAsync();
    }

    public async Task ProduceAsync(string productionNo, Inventory inventory, int qty, string doneBy, double inventoryPrice)
    {
        using var db = _contextFactory.CreateDbContext(); 
        
        db.InventoryTransactions?.Add(new()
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

        await db.SaveChangesAsync();
    }

    public async Task<IEnumerable<InventoryTransaction>> GetInventoryTransactionAsync(string inventoryName,
        DateTime? fromDate, DateTime? toDate,
        InventoryTransactionType? activityType)
    {
        using var db = _contextFactory.CreateDbContext(); 
        
        var query = from it in db.InventoryTransactions
            join inv in db.Inventories on it.InventoryId equals inv.Id
            where (string.IsNullOrWhiteSpace(inventoryName) ||
                   inv.Name.ToLower().IndexOf(inventoryName.ToLower()) >= 0) &&
                  (!fromDate.HasValue || it.TransactionDate >= fromDate.Value.Date) &&
                  (!toDate.HasValue || it.TransactionDate <= toDate.Value.Date) &&
                  (!activityType.HasValue || it.ActivityType == activityType)
                  select it;

        return await query.Include(x => x.Inventory).ToListAsync();
    }
}