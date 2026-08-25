using Retail_and_Wholesale.Domain.Models;
using Retail_and_Wholesale.DTOs.Request;

namespace Retail_and_Wholesale.Service.Interface
{
    public interface IStockService
    {
        Task<StockBalance?> GetStockBalanceAsync(int storeId, int itemId);
        Task<IEnumerable<StockBalance>> GetStoreStockAsync(int storeId);
        
        Task AdjustStockAsync(StockAdjustmentDto dto);
        
        Task<StockTransfer> RequestTransferAsync(StockTransferRequestDto dto);
        Task ShipTransferAsync(int transferId);
        Task ReceiveTransferAsync(int transferId);
        Task<IEnumerable<StockTransfer>> GetAllTransfersAsync();
    }
}
