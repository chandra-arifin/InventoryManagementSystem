using System.ComponentModel.DataAnnotations;

namespace IMS.CoreBusiness;

public class InventoryTransaction
{
    public int Id { get; set; }

    public string PONo { get; set; } = string.Empty;

    public string ProductionNo { get; set; } = string.Empty;

    public int InventoryTransactionId { get; set; }

    [Required]
    public int InventoryId { get; set; }

    [Required]
    public int QtyBefore { get; set; }

    [Required]
    public int QtyAfter { get; set; }

    public double Price { get; set; }

    [Required]
    public DateTime TransactionDate { get; set; }

    [Required]
    public string DoneBy { get; set; } = string.Empty;

    [Required]
    public InventoryTransactionType ActivityType { get; set; }

    public Inventory? Inventory { get; set; }
}


