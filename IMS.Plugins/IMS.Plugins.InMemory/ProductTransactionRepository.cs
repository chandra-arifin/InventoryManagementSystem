using IMS.CoreBusiness;
using IMS.UseCases.PluginInterfaces;

namespace IMS.Plugins.InMemory;

public class ProductTransactionRepository : IProductTransactionRepository
{
    private List<ProductTransaction> _productTransactions = new();
    
    private readonly IProductRepository _productRepository;
    private readonly IInventoryTransactionRepository _inventoryTransactionRepository;
    private readonly IInventoryRepository _inventoryRepository;

    public ProductTransactionRepository(IProductRepository productRepository,
        IInventoryTransactionRepository inventoryTransactionRepository,
        IInventoryRepository inventoryRepository)
    {
        _productRepository = productRepository;
        _inventoryTransactionRepository = inventoryTransactionRepository;
        _inventoryRepository = inventoryRepository;
    }
    
    public async Task ProduceAsync(Product product, string productionNo, int qty, double price, string doneBy)
    {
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
        _productTransactions.Add(new()
        {
            ProductionNo = productionNo,
            Id = product.Id,
            QtyBefore = product.Qty,
            ActivityType = ProductTransactionType.ProduceProduct,
            QtyAfter =  product.Qty + qty,
            TransactionDate = DateTime.Now,
            DoneBy =  doneBy,
        });
        
        
    }

    public Task SellProductAsync(string soNo, Product product, int qty, double price, string doneBy)
    {
        _productTransactions.Add(new()
        {
            Id =  product.Id,
            ActivityType = ProductTransactionType.SellProduct,
            SONo =  soNo,
            QtyBefore =  product.Qty,
            QtyAfter =   product.Qty - qty,
            TransactionDate =  DateTime.Now,
            DoneBy =  doneBy,
            Price =  price,
        });
        
        return Task.CompletedTask;
    }

    public async Task<IEnumerable<ProductTransaction>> GetProductTransactionAsync(string productName, DateTime? fromDate, DateTime? toDate,
        ProductTransactionType? activityType)
    {
        var products = (await _productRepository.GetProductsByNameAsync(string.Empty)).ToList();


        var query = from it in _productTransactions
            join inv in products on it.Id equals inv.Id
            where (string.IsNullOrWhiteSpace(productName) ||
                   inv.Name.ToLower().IndexOf(productName.ToLower()) >= 0) &&
                  (!fromDate.HasValue || it.TransactionDate >= fromDate.Value.Date) &&
                  (!toDate.HasValue || it.TransactionDate <= toDate.Value.Date) &&
                  (!activityType.HasValue || it.ActivityType == activityType)
            select new ProductTransaction()
            {
                Product = inv,
                ProductTransactionId = it.ProductTransactionId,
                ProductionNo = it.ProductionNo,
                SONo = it.SONo,
                ProductId =  it.ProductId,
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