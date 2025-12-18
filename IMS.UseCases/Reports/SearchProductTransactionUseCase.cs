using IMS.CoreBusiness;
using IMS.UseCases.PluginInterfaces;

namespace IMS.UseCases.Reports;

public class SearchProductTransactionUseCase : ISearchProductTransactionUseCase
{
    private readonly IProductTransactionRepository _productTransactionRepository;

    public SearchProductTransactionUseCase(IProductTransactionRepository productTransactionRepository)
    {
        _productTransactionRepository = productTransactionRepository;
    }
    
    public async Task<IEnumerable<ProductTransaction>> ExecuteAsync(
        string productName,
        DateTime? fromDate,
        DateTime? toDate,
        ProductTransactionType? activityType)
    {
        if (toDate.HasValue)
            toDate = toDate.Value.AddDays(1);
        
        return await _productTransactionRepository.GetProductTransactionAsync(
            productName, fromDate, toDate, activityType);
    }
}