using Microsoft.EntityFrameworkCore;
using Retail_and_Wholesale.Configurations;
using Retail_and_Wholesale.Domain.Enums;
using Retail_and_Wholesale.Domain.Models;
using Retail_and_Wholesale.DTOs.Request;
using Retail_and_Wholesale.Service.Interface;

namespace Retail_and_Wholesale.Service.Implementation
{
    public class OrderService : IOrderService
    {
        private readonly ApplicationDbContext _context;

        public OrderService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Invoice> CreateOrderAsync(OrderCreateRequestDto dto)
        {
            var customer = await _context.Customers.FindAsync(dto.CustomerId) ?? throw new Exception("Customer not found");
            var order = new Invoice
            {
                StoreId = dto.StoreId,
                CustomerId = dto.CustomerId,
                ChannelType = dto.ChannelType,
                OrderDate = DateTime.UtcNow,
                Status = OrderStatus.Pending
            };

            foreach (var detailDto in dto.Details)
            {
                var item = await _context.ItemMasters.FindAsync(detailDto.ItemId) ?? throw new Exception($"Item {detailDto.ItemId} not found");
                if (!item.IsActive)
                {
                    throw new Exception($"Item {item.ItemName} is inactive and cannot be ordered");
                }

                var lineChannel = detailDto.ChannelType ?? dto.ChannelType;
                var priceInfo = await _context.ItemPrices
                    .FirstOrDefaultAsync(ip => ip.ItemId == detailDto.ItemId && ip.ChannelType == lineChannel && ip.UnitOfMeasure == detailDto.UnitOfMeasure)
                    ?? throw new Exception($"Price not found for item {item.ItemName} with UoM {detailDto.UnitOfMeasure} in channel {lineChannel}");

                if (customer.CustomerType == CustomerType.Wholesale && detailDto.Qty < priceInfo.MinOrderQty)
                {
                    throw new Exception($"Order quantity {detailDto.Qty} is below minimum {priceInfo.MinOrderQty} for wholesale item {item.ItemName}");
                }

                order.OrderDetails.Add(new OrderDetail
                {
                    ItemId = detailDto.ItemId,
                    UnitOfMeasure = detailDto.UnitOfMeasure,
                    Qty = detailDto.Qty,
                    ConversionFactor = priceInfo.ConversionFactor,
                    UnitPrice = priceInfo.Price,
                    LineTotal = detailDto.Qty * priceInfo.Price
                });
            }

            _context.Invoices.Add(order);
            await _context.SaveChangesAsync();
            return order;
        }

        public async Task ConfirmOrderAsync(int orderId)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var order = await _context.Invoices
                    .Include(o => o.OrderDetails)
                    .Include(o => o.Customer)
                    .FirstOrDefaultAsync(o => o.OrderId == orderId) ?? throw new Exception("Order not found");

                if (order.Status != OrderStatus.Pending) throw new Exception("Only pending orders can be confirmed");

                decimal orderTotal = order.OrderDetails.Sum(d => d.LineTotal);

                // Credit Limit check for Wholesale
                if (order.Customer!.CustomerType == CustomerType.Wholesale)
                {
                    if (order.Customer.CurrentBalance + orderTotal > order.Customer.CreditLimit)
                    {
                        throw new Exception("Credit limit exceeded");
                    }
                    order.Customer.CurrentBalance += orderTotal;
                }

                // Deduct Stock
                foreach (var detail in order.OrderDetails)
                {
                    decimal baseQty = detail.Qty * detail.ConversionFactor;
                    
                    var stock = await GetStockForUpdateAsync(detail.ItemId, order.StoreId) 
                        ?? throw new Exception($"Stock record not found for item {detail.ItemId} at store {order.StoreId}");

                    if (stock.QtyOnHand < baseQty)
                    {
                        throw new Exception($"Insufficient stock for item {detail.ItemId}");
                    }

                    stock.QtyOnHand -= baseQty;

                    _context.StockTransactions.Add(new StockTransaction
                    {
                        ItemId = detail.ItemId,
                        StoreId = order.StoreId,
                        TransactionType = order.ChannelType == ChannelType.Retail ? TransactionType.SaleRetail : TransactionType.SaleWholesale,
                        Qty = -baseQty,
                        RefNo = $"Order {orderId}",
                        CreatedAt = DateTime.UtcNow
                    });
                }

                order.Status = OrderStatus.Confirmed;
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task CancelOrderAsync(int orderId)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var order = await _context.Invoices
                    .Include(o => o.OrderDetails)
                    .Include(o => o.Customer)
                    .FirstOrDefaultAsync(o => o.OrderId == orderId) ?? throw new Exception("Order not found");

                if (order.Status == OrderStatus.Canceled) throw new Exception("Order is already canceled");

                if (order.Status == OrderStatus.Confirmed)
                {
                    decimal orderTotal = order.OrderDetails.Sum(d => d.LineTotal);

                    // Reverse Credit
                    if (order.Customer!.CustomerType == CustomerType.Wholesale)
                    {
                        order.Customer.CurrentBalance -= orderTotal;
                    }

                    // Reverse Stock
                    foreach (var detail in order.OrderDetails)
                    {
                        decimal baseQty = detail.Qty * detail.ConversionFactor;
                        
                        var stock = await GetStockForUpdateAsync(detail.ItemId, order.StoreId) 
                            ?? throw new Exception($"Stock record not found for item {detail.ItemId}");

                        stock.QtyOnHand += baseQty;

                        _context.StockTransactions.Add(new StockTransaction
                        {
                            ItemId = detail.ItemId,
                            StoreId = order.StoreId,
                            TransactionType = TransactionType.Adjustment,
                            Qty = baseQty,
                            RefNo = $"Cancel Order {orderId}",
                            CreatedAt = DateTime.UtcNow
                        });
                    }
                }

                order.Status = OrderStatus.Canceled;
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<IEnumerable<Invoice>> GetAllOrdersAsync()
        {
            return await _context.Invoices
                .Include(o => o.Customer)
                .Include(o => o.Store)
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Item)
                .OrderByDescending(o => o.OrderDate)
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
