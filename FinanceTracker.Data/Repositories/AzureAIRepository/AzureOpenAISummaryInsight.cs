using Azure.AI.OpenAI;             // AzureOpenAIClient
using FinanceTracker.Application.DTOs.Summary;
using FinanceTracker.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using OpenAI.Chat;
using System;
using System.ClientModel;          // ApiKeyCredential
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace FinanceTracker.Data.Repositories.AzureAIRepository
{
    public class AzureOpenAISummaryInsight : IAISummaryClient
    {
        private readonly ChatClient _chatClient;
        public AzureOpenAISummaryInsight(IConfiguration configuration)
        {
            var endpoint = configuration["AzureOpenAI:Endpoint"] ?? throw new InvalidOperationException("AzureOpenAI:Endpoint is not configured.");
            var apiKey = configuration["AzureOpenAI:ApiKey"] ?? throw new InvalidOperationException("AzureOpenAI:ApiKey is not configured.");
            var deploymentName = configuration["AzureOpenAI:DeploymentName"] ?? throw new InvalidOperationException("AzureOpenAI:DeploymentName is not configured.");
            var azureOpenAIClient = new AzureOpenAIClient(new Uri(endpoint), new ApiKeyCredential(apiKey));
            _chatClient = azureOpenAIClient.GetChatClient(deploymentName);
        }

            public async Task<string> GetSummaryAsync(string prompt)
              {
            ChatCompletion completion = await _chatClient.CompleteChatAsync
                (new SystemChatMessage("You summarise personal spending in plain UK English. Use only the numbers given."),
                new UserChatMessage(prompt));  // (3) what keyword?
            return completion.Content[0].Text;


           
        }
    }
        

}

