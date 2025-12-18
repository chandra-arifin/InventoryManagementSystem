using IMS.CoreBusiness;

namespace IMS.UseCases.Activities;

public interface IPurchaseInventoryUseCase
{
    Task ExecuteAsync(string poNo, Inventory inventory, int qty, string doneBy);
}