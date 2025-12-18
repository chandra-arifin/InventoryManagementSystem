using IMS.CoreBusiness;
using IMS.UseCases.PluginInterfaces;
using Microsoft.EntityFrameworkCore;

namespace IMS.Plugins.EFCoreSqlServer;

public class ProductTransactionEFCoreRepository : IProductTransactionRepository
{
    private readonly IDbContextFactory<IMSContext> _contextFactory;
    private readonly IProductRepository _productRepository;
    private readonly IInventoryTransactionRepository _inventoryTransactionRepository;
    private readonly IInventoryRepository _inventoryRepository;

    public ProductTransactionEFCoreRepository(IDbContextFactory<IMSContext>  contextFactory,
        IProductRepository productRepository,
        IInventoryTransactionRepository inventoryTransactionRepository,
        IInventoryRepository inventoryRepository)
    {
        _contextFactory = contextFactory;
        _productRepository = productRepository;
        _inventoryTransactionRepository = inventoryTransactionRepository;
        _inventoryRepository = inventoryRepository;
    }

    public async Task ProduceAsync(Product product, string productionNo, int qty, double price, string doneBy)
    {
        using var db = _contextFactory.CreateDbContext();

        var prod = await _productRepository.GetProductByIdAsync(product.Id);
        if (prod is not null)
        {
            foreach (var productInventory in prod.ProductInventories)
            {
                if (productInventory.Inventory is not null)
                {
                    //adding inventory trx
                    await _inventoryTransactionRepository.ProduceAsync(productionNo,
                        productInventory.Inventory,
                        productInventory.InventoryQty * qty,
                        doneBy,
                        -1);

                    //decrese inventory
                    var inv = await _inventoryRepository.GetInventoryByIdAsync(productInventory.InventoryId);
                    inv?.Qty -= productInventory.InventoryQty * qty;

                    await _inventoryRepository.UpdateInventoryAsync(inv);
                }
            }
        }

        //add product trx
        db.ProductTransactions?.Add(new()
        {
            ProductionNo = productionNo,
            ProductId = product.Id,
            QtyBefore = product.Qty,
            ActivityType = ProductTransactionType.ProduceProduct,
            QtyAfter = product.Qty + qty,
            TransactionDate = DateTime.Now,
            DoneBy = doneBy,
        });
        await db.SaveChangesAsync();

    }

    public async Task SellProductAsync(string soNo, Product product, int qty, double price, string doneBy)
    {
        using var db = _contextFactory.CreateDbContext();
        
        db.ProductTransactions?.Add(new()
        {
            ProductId =  product.Id,
            ActivityType = ProductTransactionType.SellProduct,
            SONo =  soNo,
            QtyBefore =  product.Qty,
            QtyAfter =   product.Qty - qty,
            TransactionDate =  DateTime.Now,
            DoneBy =  doneBy,
            Price =  price,
        });
        
        await db.SaveChangesAsync();
    }

    public async Task<IEnumerable<ProductTransaction>> GetProductTransactionAsync(string productName, DateTime? fromDate, DateTime? toDate,
        ProductTransactionType? activityType)
    {
        using var db = _contextFactory.CreateDbContext();
        
        var query = from it in db.ProductTransactions
            join inv in db.Products on it.Id equals inv.Id
            where (string.IsNullOrWhiteSpace(productName) ||
                   inv.Name.ToLower().IndexOf(productName.ToLower()) >= 0) &&
                  (!fromDate.HasValue || it.TransactionDate >= fromDate.Value.Date) &&
                  (!toDate.HasValue || it.TransactionDate <= toDate.Value.Date) &&
                  (!activityType.HasValue || it.ActivityType == activityType)
            select it;

        return await query.Include(x => x.Product).ToListAsync();
    }
}