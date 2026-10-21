using FinanceTracker.Application.DTOs.Summary;
using FinanceTracker.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinanceTracker.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class InsightController : ControllerBase
    {
        private readonly IInsightService _insightService;
        public InsightController(IInsightService insightService)
        {
            _insightService = insightService;
        }
        [HttpGet("Summary")]
        public async Task<ActionResult<ResponseSummaryDto>> GetSummary(string prompt)
        {
            var summary= await _insightService.GetSpendingSummaryAsync(prompt);
            if (prompt.Length > 500)
            {
                {
                    throw new BadHttpRequestException("The prompt has Exceeded the length");
                }
            }
            return Ok(summary);

        }
    }
}
