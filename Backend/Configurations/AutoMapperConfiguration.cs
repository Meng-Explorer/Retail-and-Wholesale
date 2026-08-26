using AutoMapper;
using Retail_and_Wholesale.Domain.Models;
using Retail_and_Wholesale.DTOs.Request;
using Retail_and_Wholesale.DTOs.Response;

namespace Retail_and_Wholesale.Configurations
{
    public class AutoMapperConfiguration : Profile
    {
        public AutoMapperConfiguration()
        {
            CreateMap<ApplicationUser, ApplicationUserResponseDto>();

            // Request to Entity mappings
            CreateMap<CustomerRequestDto, Customer>();
            CreateMap<StoreRequestDto, Store>();
            CreateMap<ItemMasterRequestDto, ItemMaster>();
            CreateMap<ItemPriceRequestDto, ItemPrice>();
            CreateMap<OrderCreateRequestDto, Invoice>();
            CreateMap<OrderDetailRequestDto, OrderDetail>();

            // Entity to Response mappings
            CreateMap<Customer, CustomerResponseDto>();
            CreateMap<Store, StoreResponseDto>();
            CreateMap<ItemMaster, ItemMasterResponseDto>();
            CreateMap<ItemPrice, ItemPriceResponseDto>();
        }
    }
}
