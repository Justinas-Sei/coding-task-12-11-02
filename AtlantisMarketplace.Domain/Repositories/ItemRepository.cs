using System.Threading.Tasks;
using AtlantisMarketplace.Domain.DataModels;
using AtlantisMarketplace.Domain.Models;

namespace AtlantisMarketplace.Domain.Repositories;

public class ItemRepository
{
    private AtlantisContext context;
    
    public ItemRepository(AtlantisContext context)
    {
        this.context = context;
    }

    public async Task<Item> GetItem(int id)
    {
        return await context.Items.FindAsync(id);
    }

    public async Task<Item> AddItem(Item item)
    {
        var addedItem = context.Items.AddAsync(item);
        await context.SaveChangesAsync();

        return addedItem.Result.Entity;
    }

    public async void DeleteItem(Item item)
    {
        context.Items.Remove(item);
        await context.SaveChangesAsync();
    }
}