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
    public class StoresController : ControllerBase
    {
        private readonly IMasterDataService _service;

        public StoresController(IMasterDataService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var result = await _service.GetStoresAsync(pageNumber, pageSize);
            return ApiResponse.Success(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await _service.GetStoreByIdAsync(id);
            if (result == null) return NotFound();
            return ApiResponse.Success(result);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] StoreRequestDto request)
        {
            var result = await _service.CreateStoreAsync(request);
            return ApiResponse.Success(result, "Store created successfully");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] StoreRequestDto request)
        {
            await _service.UpdateStoreAsync(id, request);
            return ApiResponse.Success(true, "Store updated successfully");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteStoreAsync(id);
            return ApiResponse.Success(true, "Store deleted successfully");
        }
    }
}
