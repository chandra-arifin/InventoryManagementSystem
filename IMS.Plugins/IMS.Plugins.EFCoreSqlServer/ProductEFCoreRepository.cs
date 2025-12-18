using IMS.CoreBusiness;
using IMS.UseCases.PluginInterfaces;
using Microsoft.EntityFrameworkCore;

namespace IMS.Plugins.EFCoreSqlServer;

public class ProductEFCoreRepository : IProductRepository
{
    private readonly IDbContextFactory<IMSContext> _contextFactory;

    public ProductEFCoreRepository(IDbContextFactory<IMSContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    private void FlagInventoryUnchanged(Product product, IMSContext db)
    {
        if (product.ProductInventories is not null &&
            product.ProductInventories.Count > 0)
        {
            foreach (var prodInv in product.ProductInventories)
            {
                if (prodInv.Inventory is not null)
                {
                    db.Entry(prodInv.Inventory).State = EntityState.Unchanged;
                }
            }
        }
    }
    
    public async Task<IEnumerable<Product>> GetProductsByNameAsync(string name)
    {
        using var db = _contextFactory.CreateDbContext();
        return await db.Products.Where(x => x.Name.ToLower().IndexOf(name.ToLower()) >= 0).ToListAsync();
    }

    public async Task AddProductAsync(Product product)
    {
        using var db =  _contextFactory.CreateDbContext();
        db.Products?.Add(product);
        FlagInventoryUnchanged(product, db);
        
        await db.SaveChangesAsync();
    }

    public async Task UpdateProductAsync(Product product)
    {
        using var db = _contextFactory.CreateDbContext();
        var prod = await db.Products.Include(x => x.ProductInventories)
            .FirstOrDefaultAsync(x => x.Id == product.Id);;

        if (prod is not null)
        {
            prod.Name = product.Name;
            prod.Qty = product.Qty;
            prod.Price = product.Price;
            prod.ProductInventories = product.ProductInventories;
            FlagInventoryUnchanged(product, db);
            
            await db.SaveChangesAsync();
        }
    }

    public async Task<Product?> GetProductByIdAsync(int id)
    {
        using var db = _contextFactory.CreateDbContext();
        return await db.Products.Include(x => x.ProductInventories)
            .ThenInclude(x => x.Inventory)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task DeleteProductByIdAsync(int id)
    {
        using var db = _contextFactory.CreateDbContext();
        var item = db.Products?.Find(id);

        if (item == null) return;
        
        db.Products?.Remove(item);
        await db.SaveChangesAsync();
    }
}