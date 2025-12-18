using System.ComponentModel.DataAnnotations;

namespace IMS.CoreBusiness;

public class ProductTransaction
{
    public int Id { get; set; }

    public string SONo { get; set; } = string.Empty;

    public string ProductionNo { get; set; } = string.Empty;

    public string ProductTransactionId { get; set; } = string.Empty;
    
    public int ProductId { get; set; }

    [Required]
    public int InventoryId { get; set; }

    [Required]
    public int QtyBefore { get; set; }

    [Required]
    public int QtyAfter { get; set; }

    public double? Price { get; set; }

    [Required]
    public DateTime TransactionDate { get; set; }

    [Required]
    public string DoneBy { get; set; } = string.Empty;

    [Required]
    public ProductTransactionType ActivityType { get; set; }

    public Product? Product { get; set; }
}


