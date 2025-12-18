using IMS.CoreBusiness;
using IMS.UseCases.PluginInterfaces;

namespace IMS.UseCases.Activities;

public class PurchaseInventoryUseCase : IPurchaseInventoryUseCase
{
    private readonly IInventoryTransactionRepository _inventoryTransactionRepository;
    private readonly IInventoryRepository _inventoryRepository;

    public PurchaseInventoryUseCase(IInventoryTransactionRepository inventoryTransactionRepository,
        IInventoryRepository inventoryRepository)
    {
        _inventoryTransactionRepository = inventoryTransactionRepository;
        _inventoryRepository = inventoryRepository;
    }
    
    public async Task ExecuteAsync(string poNo, Inventory inventory, int qty, string doneBy)
    {
        await _inventoryTransactionRepository.PurchaseAsync(poNo, inventory, qty, doneBy, inventory.Price);
        
        inventory.Qty += qty;
        await _inventoryRepository.UpdateInventoryAsync(inventory);
    }
}