using IMS.CoreBusiness;
using Microsoft.EntityFrameworkCore;

namespace IMS.Plugins.EFCoreSqlServer;

public class IMSContext : DbContext
{
    public DbSet<Inventory>? Inventories { get; set; }

    public DbSet<Product>? Products { get; set; }

    public DbSet<ProductInventory>? ProductInventories { get; set; }

    public DbSet<InventoryTransaction>? InventoryTransactions { get; set; }

    public DbSet<ProductTransaction>? ProductTransactions { get; set; }

    public IMSContext(DbContextOptions<IMSContext> options) : base(options)
    {
        
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ProductInventory>()
            .HasKey(x => new { x.ProductId, x.InventoryId });

        modelBuilder.Entity<ProductInventory>()
            .HasOne(x => x.Product)
            .WithMany(y => y.ProductInventories)
            .HasForeignKey(f => f.ProductId);
        
        modelBuilder.Entity<ProductInventory>()
            .HasOne(x => x.Inventory)
            .WithMany(y => y.ProductInventories)
            .HasForeignKey(f => f.InventoryId);
        
        //seeding data
        modelBuilder.Entity<Inventory>().HasData(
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
            });

        modelBuilder.Entity<Product>().HasData(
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
            }
            );

        modelBuilder.Entity<ProductInventory>().HasData(
            new()
            {
                ProductId = 1,
                InventoryId = 1,
                InventoryQty = 1
            }, //Seat
            new ()
            {
                ProductId = 1,
                InventoryId = 2,
                InventoryQty = 1
            }, //Body
            new ()
            {
                ProductId = 1,
                InventoryId = 3,
                InventoryQty = 2
            }, //wheels
            new ()
            {
                ProductId = 1,
                InventoryId = 4,
                InventoryQty = 2
            } //Pedels

            );
    }
}

