using Retail_and_Wholesale.Configurations;
using Retail_and_Wholesale.Domain.Models;
using Retail_and_Wholesale.Repositories.Interface;

namespace Retail_and_Wholesale.Repositories.Implementation
{
    public class ItemMasterRepository : GenericRepository<ItemMaster>, IItemMasterRepository
    {
        public ItemMasterRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
