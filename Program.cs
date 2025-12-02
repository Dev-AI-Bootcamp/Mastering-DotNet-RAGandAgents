using System;
using System.IO;
using System.Threading.Tasks;
using MasteringDotNetRAGandAgents;
using Microsoft.Extensions.Configuration;

class Program
{
    static async Task Main(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .Build();

        var apiKey = configuration["OPENAI_API_KEY"];
        var model = configuration["OPENAI_MODEL"];
        var orgId = configuration["OPENAI_ORG_ID"];
        var bingApiKey = configuration["BING_API_KEY"];

        if (string.IsNullOrEmpty(apiKey) || string.IsNullOrEmpty(model) || string.IsNullOrEmpty(bingApiKey))
        {
            Console.WriteLine("Please set the OPENAI_API_KEY, OPENAI_MODEL, and BING_API_KEY in appsettings.json.");
            return;
        }

        await RAG.RunAsync(apiKey, model, orgId, bingApiKey);
        await AgentPersona.RunAsync(apiKey, model, orgId);
        await ToolCalling.RunAsync(apiKey, model, orgId);
    }
}


