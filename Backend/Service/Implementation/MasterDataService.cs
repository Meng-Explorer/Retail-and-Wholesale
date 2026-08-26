using Retail_and_Wholesale.Domain.Models;
using Retail_and_Wholesale.DTOs.Request;
using Retail_and_Wholesale.DTOs.Response;
using Retail_and_Wholesale.Repositories.Interface;
using Retail_and_Wholesale.Service.Interface;
using Retail_and_Wholscale.Helpers;
using System.Linq;
using System.Threading.Tasks;

namespace Retail_and_Wholesale.Service.Implementation
{
    public class MasterDataService : IMasterDataService
    {
        private readonly IStoreRepository _storeRepo;
        private readonly ICustomerRepository _customerRepo;
        private readonly IItemMasterRepository _itemRepo;
        private readonly IItemPriceRepository _priceRepo;

        public MasterDataService(IStoreRepository storeRepo, ICustomerRepository customerRepo, IItemMasterRepository itemRepo, IItemPriceRepository priceRepo)
        {
            _storeRepo = storeRepo;
            _customerRepo = customerRepo;
            _itemRepo = itemRepo;
            _priceRepo = priceRepo;
        }

        public async Task<PageResult<StoreResponseDto>> GetStoresAsync(int pageNumber, int pageSize)
        {
            var pagedData = await _storeRepo.GetByPageAsync(pageNumber, pageSize);
            return new PageResult<StoreResponseDto>
            {
                TotalPages = pagedData.TotalPages,
                TotalRecords = pagedData.TotalRecords,
                PageNumber = pagedData.PageNumber,
                PageSize = pagedData.PageSize,
                Data = pagedData.Data.Select(s => new StoreResponseDto
                {
                    StoreId = s.StoreId,
                    StoreCode = s.StoreCode,
                    StoreName = s.StoreName,
                    StoreType = s.StoreType,
                    Address = s.Address,
                    Province = s.Province,
                    Phone = s.Phone,
                    IsActive = s.IsActive
                }).ToList()
            };
        }

        public async Task<StoreResponseDto?> GetStoreByIdAsync(int id)
        {
            var s = await _storeRepo.GetByIdAsync(id);
            if (s == null) return null;
            return new StoreResponseDto
            {
                StoreId = s.StoreId,
                StoreCode = s.StoreCode,
                StoreName = s.StoreName,
                StoreType = s.StoreType,
                Address = s.Address,
                Province = s.Province,
                Phone = s.Phone,
                IsActive = s.IsActive
            };
        }

        public async Task<StoreResponseDto> CreateStoreAsync(StoreRequestDto request)
        {
            var store = new Store
            {
                StoreCode = request.StoreCode,
                StoreName = request.StoreName,
                StoreType = request.StoreType,
                Address = request.Address,
                Province = request.Province,
                Phone = request.Phone,
                IsActive = request.IsActive
            };
            await _storeRepo.AddAsync(store);
            await _storeRepo.SaveChangesAsync();

            return await GetStoreByIdAsync(store.StoreId) ?? throw new System.Exception("Failed to create store");
        }

        public async Task UpdateStoreAsync(int id, StoreRequestDto request)
        {
            var store = await _storeRepo.GetByIdAsync(id) ?? throw new System.Exception("Store not found");
            store.StoreCode = request.StoreCode;
            store.StoreName = request.StoreName;
            store.StoreType = request.StoreType;
            store.Address = request.Address;
            store.Province = request.Province;
            store.Phone = request.Phone;
            store.IsActive = request.IsActive;

            _storeRepo.Update(store);
            await _storeRepo.SaveChangesAsync();
        }

        public async Task DeleteStoreAsync(int id)
        {
            var store = await _storeRepo.GetByIdAsync(id) ?? throw new System.Exception("Store not found");
            _storeRepo.Delete(store);
            await _storeRepo.SaveChangesAsync();
        }

        public async Task<PageResult<CustomerResponseDto>> GetCustomersAsync(int pageNumber, int pageSize)
        {
            var pagedData = await _customerRepo.GetByPageAsync(pageNumber, pageSize);
            return new PageResult<CustomerResponseDto>
            {
                TotalPages = pagedData.TotalPages,
                TotalRecords = pagedData.TotalRecords,
                PageNumber = pagedData.PageNumber,
                PageSize = pagedData.PageSize,
                Data = pagedData.Data.Select(c => new CustomerResponseDto
                {
                    CustomerId = c.CustomerId,
                    CustomerCode = c.CustomerCode,
                    CustomerName = c.CustomerName,
                    CustomerType = c.CustomerType,
                    Phone = c.Phone,
                    Email = c.Email,
                    Address = c.Address,
                    TaxId = c.TaxId,
                    CreditLimit = c.CreditLimit,
                    CreditTerms = c.CreditTerms,
                    CurrentBalance = c.CurrentBalance,
                    DefaultStoreId = c.DefaultStoreId,
                    IsActive = c.IsActive
                }).ToList()
            };
        }

        public async Task<CustomerResponseDto?> GetCustomerByIdAsync(int id)
        {
            var c = await _customerRepo.GetByIdAsync(id);
            if (c == null) return null;
            return new CustomerResponseDto
            {
                CustomerId = c.CustomerId,
                CustomerCode = c.CustomerCode,
                CustomerName = c.CustomerName,
                CustomerType = c.CustomerType,
                Phone = c.Phone,
                Email = c.Email,
                Address = c.Address,
                TaxId = c.TaxId,
                CreditLimit = c.CreditLimit,
                CreditTerms = c.CreditTerms,
                CurrentBalance = c.CurrentBalance,
                DefaultStoreId = c.DefaultStoreId,
                IsActive = c.IsActive
            };
        }

        public async Task<CustomerResponseDto> CreateCustomerAsync(CustomerRequestDto request)
        {
            var customer = new Customer
            {
                CustomerCode = request.CustomerCode,
                CustomerName = request.CustomerName,
                CustomerType = request.CustomerType,
                Phone = request.Phone,
                Email = request.Email,
                Address = request.Address,
                TaxId = request.TaxId,
                CreditLimit = request.CreditLimit,
                CreditTerms = request.CreditTerms,
                CurrentBalance = 0,
                DefaultStoreId = request.DefaultStoreId,
                IsActive = request.IsActive
            };
            await _customerRepo.AddAsync(customer);
            await _customerRepo.SaveChangesAsync();

            return await GetCustomerByIdAsync(customer.CustomerId) ?? throw new System.Exception("Failed to create customer");
        }

        public async Task UpdateCustomerAsync(int id, CustomerRequestDto request)
        {
            var customer = await _customerRepo.GetByIdAsync(id) ?? throw new System.Exception("Customer not found");
            customer.CustomerCode = request.CustomerCode;
            customer.CustomerName = request.CustomerName;
            customer.CustomerType = request.CustomerType;
            customer.Phone = request.Phone;
            customer.Email = request.Email;
            customer.Address = request.Address;
            customer.TaxId = request.TaxId;
            customer.CreditLimit = request.CreditLimit;
            customer.CreditTerms = request.CreditTerms;
            customer.DefaultStoreId = request.DefaultStoreId;
            customer.IsActive = request.IsActive;

            _customerRepo.Update(customer);
            await _customerRepo.SaveChangesAsync();
        }

        public async Task DeleteCustomerAsync(int id)
        {
            var customer = await _customerRepo.GetByIdAsync(id) ?? throw new System.Exception("Customer not found");
            _customerRepo.Delete(customer);
            await _customerRepo.SaveChangesAsync();
        }

        public async Task<PageResult<ItemMasterResponseDto>> GetItemsAsync(int pageNumber, int pageSize)
        {
            var pagedData = await _itemRepo.GetByPageAsync(pageNumber, pageSize);
            return new PageResult<ItemMasterResponseDto>
            {
                TotalPages = pagedData.TotalPages,
                TotalRecords = pagedData.TotalRecords,
                PageNumber = pagedData.PageNumber,
                PageSize = pagedData.PageSize,
                Data = pagedData.Data.Select(i => new ItemMasterResponseDto
                {
                    ItemId = i.ItemId,
                    ItemCode = i.ItemCode,
                    ItemName = i.ItemName,
                    Category = i.Category,
                    BaseUnit = i.BaseUnit,
                    Barcode = i.Barcode,
                    IsActive = i.IsActive
                }).ToList()
            };
        }

        public async Task<ItemMasterResponseDto?> GetItemByIdAsync(int id)
        {
            var i = await _itemRepo.GetByIdAsync(id);
            if (i == null) return null;
            return new ItemMasterResponseDto
            {
                ItemId = i.ItemId,
                ItemCode = i.ItemCode,
                ItemName = i.ItemName,
                Category = i.Category,
                BaseUnit = i.BaseUnit,
                Barcode = i.Barcode,
                IsActive = i.IsActive
            };
        }

        public async Task<ItemMasterResponseDto> CreateItemAsync(ItemMasterRequestDto request)
        {
            var item = new ItemMaster
            {
                ItemCode = request.ItemCode,
                ItemName = request.ItemName,
                Category = request.Category,
                BaseUnit = request.BaseUnit,
                Barcode = request.Barcode,
                IsActive = request.IsActive
            };
            await _itemRepo.AddAsync(item);
            await _itemRepo.SaveChangesAsync();

            return await GetItemByIdAsync(item.ItemId) ?? throw new System.Exception("Failed to create item");
        }

        public async Task UpdateItemAsync(int id, ItemMasterRequestDto request)
        {
            var item = await _itemRepo.GetByIdAsync(id) ?? throw new System.Exception("Item not found");
            item.ItemCode = request.ItemCode;
            item.ItemName = request.ItemName;
            item.Category = request.Category;
            item.BaseUnit = request.BaseUnit;
            item.Barcode = request.Barcode;
            item.IsActive = request.IsActive;

            _itemRepo.Update(item);
            await _itemRepo.SaveChangesAsync();
        }

        public async Task DeleteItemAsync(int id)
        {
            var item = await _itemRepo.GetByIdAsync(id) ?? throw new System.Exception("Item not found");
            _itemRepo.Delete(item);
            await _itemRepo.SaveChangesAsync();
        }

        public async Task<IEnumerable<ItemPriceResponseDto>> GetItemPricesAsync(int itemId)
        {
            var prices = await _priceRepo.FindAsync(p => p.ItemId == itemId);
            return prices.Select(p => new ItemPriceResponseDto
            {
                ItemPriceId = p.ItemPriceId,
                ItemId = p.ItemId,
                ChannelType = p.ChannelType.ToString(),
                UnitOfMeasure = p.UnitOfMeasure,
                ConversionFactor = p.ConversionFactor,
                Price = p.Price,
                MinOrderQty = p.MinOrderQty
            }).ToList();
        }

        public async Task<ItemPriceResponseDto> AddItemPriceAsync(int itemId, ItemPriceRequestDto request)
        {
            var channelType = System.Enum.Parse<Domain.Enums.ChannelType>(request.ChannelType);
            
            var existingPrice = await _priceRepo.FindAsync(p => p.ItemId == itemId && p.ChannelType == channelType && p.UnitOfMeasure == request.UnitOfMeasure);
            if (existingPrice.Any())
            {
                throw new System.Exception("A price for this ChannelType and UnitOfMeasure already exists.");
            }

            var price = new ItemPrice
            {
                ItemId = itemId,
                ChannelType = channelType,
                UnitOfMeasure = request.UnitOfMeasure,
                ConversionFactor = request.ConversionFactor,
                Price = request.Price,
                MinOrderQty = request.MinOrderQty
            };
            await _priceRepo.AddAsync(price);
            await _priceRepo.SaveChangesAsync();

            return new ItemPriceResponseDto
            {
                ItemPriceId = price.ItemPriceId,
                ItemId = price.ItemId,
                ChannelType = price.ChannelType.ToString(),
                UnitOfMeasure = price.UnitOfMeasure,
                ConversionFactor = price.ConversionFactor,
                Price = price.Price,
                MinOrderQty = price.MinOrderQty
            };
        }

        public async Task UpdateItemPriceAsync(int itemId, int priceId, ItemPriceRequestDto request)
        {
            var price = await _priceRepo.GetByIdAsync(priceId) ?? throw new System.Exception("Price not found");
            if (price.ItemId != itemId) throw new System.Exception("Price does not belong to this item");

            price.ChannelType = System.Enum.Parse<Domain.Enums.ChannelType>(request.ChannelType);
            price.UnitOfMeasure = request.UnitOfMeasure;
            price.ConversionFactor = request.ConversionFactor;
            price.Price = request.Price;
            price.MinOrderQty = request.MinOrderQty;

            _priceRepo.Update(price);
            await _priceRepo.SaveChangesAsync();
        }

        public async Task DeleteItemPriceAsync(int itemId, int priceId)
        {
            var price = await _priceRepo.GetByIdAsync(priceId) ?? throw new System.Exception("Price not found");
            if (price.ItemId != itemId) throw new System.Exception("Price does not belong to this item");

            _priceRepo.Delete(price);
            await _priceRepo.SaveChangesAsync();
        }
    }
}
