using Microsoft.EntityFrameworkCore;
using Retail_and_Wholesale.Configurations;
using Retail_and_Wholesale.Domain.Models;
using Retail_and_Wholesale.Service.Interface;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Retail_and_Wholesale.Service.Implementation
{
    public class ReportingService : IReportingService
    {
        private readonly ApplicationDbContext _context;

        public ReportingService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Invoice>> GetCustomerLedgerAsync(int customerId)
        {
            return await _context.Invoices
                .Include(i => i.OrderDetails)
                .Where(i => i.CustomerId == customerId)
                .OrderByDescending(i => i.OrderDate)
                .ToListAsync();
        }
    }
}
