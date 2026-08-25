using Retail_and_Wholesale.Configurations;
using Retail_and_Wholesale.Domain.Models;
using Retail_and_Wholesale.Repositories.Interface;

namespace Retail_and_Wholesale.Repositories.Implementation
{
    public class ItemPriceRepository : GenericRepository<ItemPrice>, IItemPriceRepository
    {
        public ItemPriceRepository(ApplicationDbContext context) : base(context) { }
    }

    public class StockBalanceRepository : GenericRepository<StockBalance>, IStockBalanceRepository
    {
        public StockBalanceRepository(ApplicationDbContext context) : base(context) { }
    }

    public class StockTransactionRepository : GenericRepository<StockTransaction>, IStockTransactionRepository
    {
        public StockTransactionRepository(ApplicationDbContext context) : base(context) { }
    }

    public class StockTransferRepository : GenericRepository<StockTransfer>, IStockTransferRepository
    {
        public StockTransferRepository(ApplicationDbContext context) : base(context) { }
    }

    public class OrderDetailRepository : GenericRepository<OrderDetail>, IOrderDetailRepository
    {
        public OrderDetailRepository(ApplicationDbContext context) : base(context) { }
    }

    public class InvoiceRepository : GenericRepository<Invoice>, IInvoiceRepository
    {
        public InvoiceRepository(ApplicationDbContext context) : base(context) { }
    }
}
