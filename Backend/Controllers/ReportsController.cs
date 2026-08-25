using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Retail_and_Wholesale.Service.Interface;
using Retail_and_Wholscale.Helpers;
using System.Threading.Tasks;

namespace Retail_and_Wholesale.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class ReportsController : ControllerBase
    {
        private readonly IReportingService _reportingService;

        public ReportsController(IReportingService reportingService)
        {
            _reportingService = reportingService;
        }

        [HttpGet("customer-ledger/{customerId}")]
        public async Task<IActionResult> GetCustomerLedger(int customerId)
        {
            var result = await _reportingService.GetCustomerLedgerAsync(customerId);
            return ApiResponse.Success(result);
        }
    }
}
