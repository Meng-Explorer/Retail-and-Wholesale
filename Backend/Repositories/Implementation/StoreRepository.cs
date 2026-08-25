using Retail_and_Wholesale.Configurations;
using Retail_and_Wholesale.Domain.Models;
using Retail_and_Wholesale.Repositories.Interface;

namespace Retail_and_Wholesale.Repositories.Implementation
{
    public class StoreRepository : GenericRepository<Store>, IStoreRepository
    {
        public StoreRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
