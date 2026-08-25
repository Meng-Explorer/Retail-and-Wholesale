using Retail_and_Wholesale.Domain.Models;
using Retail_and_Wholesale.DTOs.Request;

namespace Retail_and_Wholesale.Service.Interface
{
    public interface IOrderService
    {
        Task<Invoice> CreateOrderAsync(OrderCreateRequestDto dto);
        Task ConfirmOrderAsync(int orderId);
        Task CancelOrderAsync(int orderId);
        Task<IEnumerable<Invoice>> GetAllOrdersAsync();
    }
}
