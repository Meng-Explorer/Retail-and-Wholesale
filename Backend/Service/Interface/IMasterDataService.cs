using Retail_and_Wholesale.DTOs.Request;
using Retail_and_Wholesale.DTOs.Response;
using Retail_and_Wholscale.Helpers;
using System.Threading.Tasks;

namespace Retail_and_Wholesale.Service.Interface
{
    public interface IMasterDataService
    {
        Task<PageResult<StoreResponseDto>> GetStoresAsync(int pageNumber, int pageSize);
        Task<StoreResponseDto?> GetStoreByIdAsync(int id);
        Task<StoreResponseDto> CreateStoreAsync(StoreRequestDto request);
        Task UpdateStoreAsync(int id, StoreRequestDto request);
        Task DeleteStoreAsync(int id);
        
        Task<PageResult<CustomerResponseDto>> GetCustomersAsync(int pageNumber, int pageSize);
        Task<CustomerResponseDto?> GetCustomerByIdAsync(int id);
        Task<CustomerResponseDto> CreateCustomerAsync(CustomerRequestDto request);
        Task UpdateCustomerAsync(int id, CustomerRequestDto request);
        Task DeleteCustomerAsync(int id);

        Task<PageResult<ItemMasterResponseDto>> GetItemsAsync(int pageNumber, int pageSize);
        Task<ItemMasterResponseDto?> GetItemByIdAsync(int id);
        Task<ItemMasterResponseDto> CreateItemAsync(ItemMasterRequestDto request);
        Task UpdateItemAsync(int id, ItemMasterRequestDto request);
        Task DeleteItemAsync(int id);

        Task<IEnumerable<ItemPriceResponseDto>> GetItemPricesAsync(int itemId);
        Task<ItemPriceResponseDto> AddItemPriceAsync(int itemId, ItemPriceRequestDto request);
        Task UpdateItemPriceAsync(int itemId, int priceId, ItemPriceRequestDto request);
        Task DeleteItemPriceAsync(int itemId, int priceId);
    }
}
