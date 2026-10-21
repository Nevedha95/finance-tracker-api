using FinanceTracker.Application.DTOs.Summary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceTracker.Application.Interfaces
{
    public interface IInsightService 
    {
         Task<ResponseSummaryDto> GetSpendingSummaryAsync(string prompt);
    }
}
