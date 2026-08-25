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
    public class StockController : ControllerBase
    {
        private readonly IStockService _stockService;

        public StockController(IStockService stockService)
        {
            _stockService = stockService;
        }

        [HttpGet("{storeId}")]
        public async Task<IActionResult> GetStoreStock(int storeId)
        {
            var result = await _stockService.GetStoreStockAsync(storeId);
            return ApiResponse.Success(result);
        }

        [HttpGet("{storeId}/item/{itemId}")]
        public async Task<IActionResult> GetStockBalance(int storeId, int itemId)
        {
            var result = await _stockService.GetStockBalanceAsync(storeId, itemId);
            if (result == null) return NotFound();
            return ApiResponse.Success(result);
        }

        [HttpPost("adjust")]
        public async Task<IActionResult> AdjustStock([FromBody] StockAdjustmentDto request)
        {
            await _stockService.AdjustStockAsync(request);
            return ApiResponse.Success(true, "Stock adjusted successfully");
        }

        [HttpPost("transfer/request")]
        public async Task<IActionResult> RequestTransfer([FromBody] StockTransferRequestDto request)
        {
            var result = await _stockService.RequestTransferAsync(request);
            return ApiResponse.Success(result, "Transfer requested successfully");
        }

        [HttpPost("transfer/{transferId}/ship")]
        public async Task<IActionResult> ShipTransfer(int transferId)
        {
            await _stockService.ShipTransferAsync(transferId);
            return ApiResponse.Success(true, "Transfer shipped successfully");
        }

        [HttpPost("transfer/{transferId}/receive")]
        public async Task<IActionResult> ReceiveTransfer(int transferId)
        {
            await _stockService.ReceiveTransferAsync(transferId);
            return ApiResponse.Success(true, "Transfer received successfully");
        }

        [HttpGet("transfers")]
        public async Task<IActionResult> GetTransfers()
        {
            var result = await _stockService.GetAllTransfersAsync();
            return ApiResponse.Success(result);
        }
    }
}
