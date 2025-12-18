using IMS.CoreBusiness;
using IMS.UseCases.PluginInterfaces;

namespace IMS.Plugins.InMemory;

public class InventoryRepository : IInventoryRepository
{
    private List<Inventory> _inventories;

    public InventoryRepository()
    {
        _inventories = new()
        {
            new()
            {
                Id = 1,
                Name = "Bike Seat",
                Qty = 10,
                Price = 1
            },
            new ()
            {
                Id = 2,
                Name = "Bike Body",
                Qty = 16,
                Price = 2
            },
            new ()
            {
                Id = 3,
                Name = "Bike Wheels",
                Qty = 20,
                Price = 50
            },
            new ()
            {
                Id = 4,
                Name = "Bike Pedels",
                Qty = 18,
                Price = 8
            },
        };
    }
    
    public async Task<IEnumerable<Inventory>> GetInventoriesByNameAsync(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return await Task.FromResult(_inventories);
        
        return _inventories.Where(x => x.Name.Contains(name,  StringComparison.OrdinalIgnoreCase));
    }

    public Task AddInventoryAsync(Inventory inventory)
    {
        if (_inventories.Any(x => x.Name.Equals(inventory.Name, StringComparison.OrdinalIgnoreCase)))
        {
            return Task.CompletedTask;
        }
        
        int maxId =  _inventories.Count == 0 ? 0 : _inventories.Max(x => x.Id);
        inventory.Id = maxId + 1;
        
        _inventories.Add(inventory);
        
        return Task.CompletedTask;
    }

    public Task UpdateInventoryAsync(Inventory inventory)
    {
        if (_inventories.Any(x =>
                x.Id != inventory.Id && x.Name.Equals(inventory.Name, StringComparison.OrdinalIgnoreCase)))
            return Task.CompletedTask;
        
        var invToUpdate = _inventories.FirstOrDefault(x => x.Id == inventory.Id);
        if (invToUpdate is not null)
        {
            invToUpdate.Name = inventory.Name;
            invToUpdate.Qty = inventory.Qty;
            invToUpdate.Price = inventory.Price;
        }

        return Task.CompletedTask;
    }

    public async Task<Inventory?> GetInventoryByIdAsync(int id)
    {
        return await Task.FromResult( _inventories.FirstOrDefault(x => x.Id == id) );
    }

    public Task DeleteInventoryByIdAsync(int id)
    {
        var inv = _inventories.FirstOrDefault(x => x.Id == id);

        if (inv is not null)
        {
            _inventories.Remove(inv);
        }

        return Task.CompletedTask;
    }
}