using Retail_and_Wholesale.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Retail_and_Wholesale.Service.Interface
{
    public interface IReportingService
    {
        Task<IEnumerable<Invoice>> GetCustomerLedgerAsync(int customerId);
    }
}
