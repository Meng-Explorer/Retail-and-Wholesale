using Microsoft.EntityFrameworkCore;
using Retail_and_Wholesale.Configurations;
using Retail_and_Wholesale.Domain.Enums;
using Retail_and_Wholesale.Domain.Models;
using Retail_and_Wholesale.DTOs.Request;
using Retail_and_Wholesale.Service.Interface;

namespace Retail_and_Wholesale.Service.Implementation
{
    public class StockService : IStockService
    {
        private readonly ApplicationDbContext _context;

        public StockService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<StockBalance?> GetStockBalanceAsync(int storeId, int itemId)
        {
            return await _context.StockBalances
                .Include(sb => sb.Item)
                .Include(sb => sb.Store)
                .FirstOrDefaultAsync(sb => sb.StoreId == storeId && sb.ItemId == itemId);
        }

        public async Task<IEnumerable<StockBalance>> GetStoreStockAsync(int storeId)
        {
            return await _context.StockBalances
                .Include(sb => sb.Item)
                .Where(sb => sb.StoreId == storeId)
                .ToListAsync();
        }

        public async Task AdjustStockAsync(StockAdjustmentDto dto)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var stock = await GetStockForUpdateAsync(dto.ItemId, dto.StoreId);

                if (stock == null)
                {
                    stock = new StockBalance { ItemId = dto.ItemId, StoreId = dto.StoreId, QtyOnHand = 0, ReorderLevel = 0 };
                    _context.StockBalances.Add(stock);
                    await _context.SaveChangesAsync();
                }
                
                stock.QtyOnHand += dto.Qty;
                if (stock.QtyOnHand < 0) throw new InvalidOperationException("Adjustment would result in negative stock.");

                var transactionLog = new StockTransaction
                {
                    ItemId = dto.ItemId,
                    StoreId = dto.StoreId,
                    TransactionType = TransactionType.Adjustment,
                    Qty = dto.Qty,
                    RefNo = dto.Reason,
                    CreatedAt = DateTime.UtcNow
                };

                _context.StockTransactions.Add(transactionLog);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<StockTransfer> RequestTransferAsync(StockTransferRequestDto dto)
        {
            var transfer = new StockTransfer
            {
                FromStoreId = dto.FromStoreId,
                ToStoreId = dto.ToStoreId,
                ItemId = dto.ItemId,
                Qty = dto.Qty,
                Status = TransferStatus.Pending,
                RequestedDate = DateTime.UtcNow
            };

            _context.StockTransfers.Add(transfer);
            await _context.SaveChangesAsync();
            return transfer;
        }

        public async Task ShipTransferAsync(int transferId)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var transfer = await _context.StockTransfers.FindAsync(transferId) ?? throw new KeyNotFoundException("Transfer not found");
                if (transfer.Status != TransferStatus.Pending) throw new InvalidOperationException("Only pending transfers can be shipped");

                // Row-lock on source store
                var sourceStock = await GetStockForUpdateAsync(transfer.ItemId, transfer.FromStoreId) 
                    ?? throw new InvalidOperationException("Source stock not found");

                if (sourceStock.QtyOnHand < transfer.Qty)
                    throw new InvalidOperationException("Insufficient stock at source store");

                sourceStock.QtyOnHand -= transfer.Qty;
                transfer.Status = TransferStatus.InTransit;

                _context.StockTransactions.Add(new StockTransaction
                {
                    ItemId = transfer.ItemId,
                    StoreId = transfer.FromStoreId,
                    TransactionType = TransactionType.TransferOut,
                    Qty = -transfer.Qty,
                    RefNo = $"Transfer {transferId}",
                    CreatedAt = DateTime.UtcNow
                });

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task ReceiveTransferAsync(int transferId)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var transfer = await _context.StockTransfers.FindAsync(transferId) ?? throw new KeyNotFoundException("Transfer not found");
                if (transfer.Status != TransferStatus.InTransit) throw new InvalidOperationException("Only in-transit transfers can be received");

                // Row-lock on destination store
                var destStock = await GetStockForUpdateAsync(transfer.ItemId, transfer.ToStoreId);
                
                if (destStock == null)
                {
                    destStock = new StockBalance { ItemId = transfer.ItemId, StoreId = transfer.ToStoreId, QtyOnHand = 0, ReorderLevel = 0 };
                    _context.StockBalances.Add(destStock);
                    await _context.SaveChangesAsync();
                }

                destStock.QtyOnHand += transfer.Qty;
                transfer.Status = TransferStatus.Received;
                transfer.ReceivedDate = DateTime.UtcNow;

                _context.StockTransactions.Add(new StockTransaction
                {
                    ItemId = transfer.ItemId,
                    StoreId = transfer.ToStoreId,
                    TransactionType = TransactionType.TransferIn,
                    Qty = transfer.Qty,
                    RefNo = $"Transfer {transferId}",
                    CreatedAt = DateTime.UtcNow
                });

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<IEnumerable<StockTransfer>> GetAllTransfersAsync()
        {
            return await _context.StockTransfers
                .Include(st => st.Item)
                .Include(st => st.FromStore)
                .Include(st => st.ToStore)
                .OrderByDescending(st => st.RequestedDate)
                .ToListAsync();
        }

        private async Task<StockBalance?> GetStockForUpdateAsync(int itemId, int storeId)
        {
            if (_context.Database.IsNpgsql())
            {
                return await _context.StockBalances
                    .FromSqlRaw("SELECT * FROM \"StockBalances\" WHERE \"ItemId\" = {0} AND \"StoreId\" = {1} FOR UPDATE", itemId, storeId)
                    .SingleOrDefaultAsync();
            }
            
            return await _context.StockBalances
                .SingleOrDefaultAsync(sb => sb.ItemId == itemId && sb.StoreId == storeId);
        }
    }
}
