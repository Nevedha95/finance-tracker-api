using FinanceTracker.Application.DTOs.Summary;
using FinanceTracker.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceTracker.Application.Service
{
    public class InsightService : IInsightService
    {
        private readonly IAISummaryClient _aiSummaryClient;
        public InsightService(IAISummaryClient aiSummaryClient)
        {
            _aiSummaryClient = aiSummaryClient;
        }
        public async Task<ResponseSummaryDto> GetSpendingSummaryAsync(string prompt)
        {
           // await Task.Delay(1000); // simulate work; must be awaited
            var promptResult = await _aiSummaryClient.GetSummaryAsync(prompt); // simulate calling an AI service
            return new ResponseSummaryDto { Summary = promptResult };
        }
    }
}
