using IMS.CoreBusiness;
using IMS.UseCases.PluginInterfaces;

namespace IMS.Plugins.InMemory;

public class ProductRepository : IProductRepository
{
    private readonly IInventoryRepository _inventoryRepository;
    private List<Product> _products;

    public ProductRepository(IInventoryRepository  inventoryRepository)
    {
        _inventoryRepository = inventoryRepository;
        
        _products = new()
        {
            new()
            {
                Id = 1,
                Name = "Bike",
                Qty = 4,
                Price = 50000
            },
            new ()
            {
                Id = 2,
                Name = "Car",
                Qty = 160,
                Price = 20000
            },
            new ()
            {
                Id = 3,
                Name = "Pasta",
                Qty = 20,
                Price = 50000
            },
            new ()
            {
                Id = 4,
                Name = "House",
                Qty = 18,
                Price = 8000
            },
        };
    }
    
    public async Task<IEnumerable<Product>> GetProductsByNameAsync(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return await Task.FromResult(_products);
        
        return _products.Where(x => x.Name.Contains(name,  StringComparison.OrdinalIgnoreCase));
    }

    public Task AddProductAsync(Product product)
    {
        if (_products.Any(x => x.Name.Equals(product.Name, StringComparison.OrdinalIgnoreCase)))
        {
            return Task.CompletedTask;
        }
        
        int maxId =  _products.Count == 0 ? 0 : _products.Max(x => x.Id);
        product.Id = maxId + 1;
        
        _products.Add(product);
        
        return Task.CompletedTask;
    }

    public Task UpdateProductAsync(Product product)
    {
        if (_products.Any(x =>
                x.Id != product.Id && x.Name.Equals(product.Name, StringComparison.OrdinalIgnoreCase)))
            return Task.CompletedTask;
        
        var invToUpdate = _products.FirstOrDefault(x => x.Id == product.Id);
        if (invToUpdate is not null)
        {
            invToUpdate.Name = product.Name;
            invToUpdate.Qty = product.Qty;
            invToUpdate.Price = product.Price;
            invToUpdate.ProductInventories = product.ProductInventories;
        }

        return Task.CompletedTask;
    }

    public async Task<Product?> GetProductByIdAsync(int id)
    {
       var product = _products.FirstOrDefault(x => x.Id == id);
       Product? newProduct = null;
       if (product is not null)
       {
           newProduct = new();
           newProduct.Id = product.Id;
           newProduct.Name = product.Name;
           newProduct.Price = product.Price;
           newProduct.Qty = product.Qty;
           newProduct.ProductInventories = new();
           if (product.ProductInventories is not null && product.ProductInventories.Count > 0)
           {
               foreach (var item in product.ProductInventories)
               {
                   ProductInventory newProdInv = new()
                   {
                       ProductId = item.ProductId,
                       InventoryId = item.InventoryId,
                       Product = product,
                       Inventory = new Inventory(),
                       InventoryQty = item.InventoryQty,
                   };

                   if (item.Inventory is not null)
                   {
                       var inv = await _inventoryRepository.GetInventoryByIdAsync(item.Inventory.Id);

                       if (inv is not null)
                       {
                           newProdInv.Inventory.Id = inv.Id;
                           newProdInv.Inventory.Name = inv.Name;
                           newProdInv.Inventory.Price = inv.Price;
                           newProdInv.Inventory.Qty = inv.Qty;
                       }
                   }
                   newProduct.ProductInventories.Add(newProdInv);
               }
           }
       }

       return await Task.FromResult(newProduct);
    }

    public Task DeleteProductByIdAsync(int id)
    {
        var inv = _products.FirstOrDefault(x => x.Id == id);

        if (inv is not null)
        {
            _products.Remove(inv);
        }

        return Task.CompletedTask;
    }
}