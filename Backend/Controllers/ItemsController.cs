using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Retail_and_Wholesale.DTOs.Request;
using Retail_and_Wholesale.Service.Interface;
using Retail_and_Wholscale.Helpers;
using System.Threading.Tasks;

namespace Retail_and_Wholesale.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class ItemsController : ControllerBase
    {
        private readonly IMasterDataService _service;

        public ItemsController(IMasterDataService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var result = await _service.GetItemsAsync(pageNumber, pageSize);
            return ApiResponse.Success(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await _service.GetItemByIdAsync(id);
            if (result == null) return NotFound();
            return ApiResponse.Success(result);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] ItemMasterRequestDto request)
        {
            var result = await _service.CreateItemAsync(request);
            return ApiResponse.Success(result, "Item created successfully");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] ItemMasterRequestDto request)
        {
            await _service.UpdateItemAsync(id, request);
            return ApiResponse.Success(true, "Item updated successfully");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteItemAsync(id);
            return ApiResponse.Success(true, "Item deleted successfully");
        }

        [HttpGet("{id}/prices")]
        public async Task<IActionResult> GetPrices(int id)
        {
            var result = await _service.GetItemPricesAsync(id);
            return ApiResponse.Success(result);
        }

        [HttpPost("{id}/prices")]
        public async Task<IActionResult> PostPrice(int id, [FromBody] ItemPriceRequestDto request)
        {
            var result = await _service.AddItemPriceAsync(id, request);
            return ApiResponse.Success(result, "Item price added successfully");
        }

        [HttpPut("{id}/prices/{priceId}")]
        public async Task<IActionResult> PutPrice(int id, int priceId, [FromBody] ItemPriceRequestDto request)
        {
            await _service.UpdateItemPriceAsync(id, priceId, request);
            return ApiResponse.Success(true, "Item price updated successfully");
        }

        [HttpDelete("{id}/prices/{priceId}")]
        public async Task<IActionResult> DeletePrice(int id, int priceId)
        {
            await _service.DeleteItemPriceAsync(id, priceId);
            return ApiResponse.Success(true, "Item price deleted successfully");
        }
    }
}
