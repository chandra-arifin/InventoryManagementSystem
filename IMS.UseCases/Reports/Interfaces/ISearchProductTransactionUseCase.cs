using IMS.CoreBusiness;

namespace IMS.UseCases.Reports;

public interface ISearchProductTransactionUseCase
{
    Task<IEnumerable<ProductTransaction>> ExecuteAsync(
        string productName,
        DateTime? fromDate,
        DateTime? toDate,
        ProductTransactionType? activityType);
}