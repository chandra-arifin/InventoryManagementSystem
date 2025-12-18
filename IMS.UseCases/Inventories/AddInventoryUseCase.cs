using IMS.CoreBusiness;
using IMS.UseCases.PluginInterfaces;

namespace IMS.UseCases.Inventories;

public class AddInventoryUseCase : IAddInventoryUseCase
{
    private readonly IInventoryRepository _inventory;

    public AddInventoryUseCase(IInventoryRepository inventory)
    {
        _inventory = inventory;
    }
    
    public async Task ExecuteAsync(Inventory inventory)
    {
        await _inventory.AddInventoryAsync(inventory);
    }
}