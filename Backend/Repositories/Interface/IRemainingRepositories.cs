using Retail_and_Wholesale.Domain.Models;

namespace Retail_and_Wholesale.Repositories.Interface
{
    public interface IItemPriceRepository : IGenericRepository<ItemPrice>
    {
    }

    public interface IStockBalanceRepository : IGenericRepository<StockBalance>
    {
    }

    public interface IStockTransactionRepository : IGenericRepository<StockTransaction>
    {
    }

    public interface IStockTransferRepository : IGenericRepository<StockTransfer>
    {
    }

    public interface IOrderDetailRepository : IGenericRepository<OrderDetail>
    {
    }

    public interface IInvoiceRepository : IGenericRepository<Invoice>
    {
    }
}
