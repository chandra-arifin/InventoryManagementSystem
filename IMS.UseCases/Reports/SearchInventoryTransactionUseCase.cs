using IMS.CoreBusiness;
using IMS.UseCases.PluginInterfaces;

namespace IMS.UseCases.Reports;

public class SearchInventoryTransactionUseCase : ISearchInventoryTransactionUseCase
{
    private readonly IInventoryTransactionRepository _inventoryTransactionRepository;

    public SearchInventoryTransactionUseCase(IInventoryTransactionRepository inventoryTransactionRepository)
    {
        _inventoryTransactionRepository = inventoryTransactionRepository;
    }
    
    public async Task<IEnumerable<InventoryTransaction>> ExecuteAsync(
        string inventoryName,
        DateTime? fromDate,
        DateTime? toDate,
        InventoryTransactionType? activityType)
    {
        if (toDate.HasValue)
            toDate = toDate.Value.AddDays(1);
        
        return await _inventoryTransactionRepository.GetInventoryTransactionAsync(
            inventoryName, fromDate, toDate, activityType);
    }
}