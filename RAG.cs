using System;
using System.Threading.Tasks;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using Microsoft.SemanticKernel.Plugins.Web;
using Microsoft.SemanticKernel.Plugins.Web.Bing;

namespace MasteringDotNetRAGandAgents
{
    public class RAG
    {
        public static async Task RunAsync(string apiKey, string model, string orgId, string bingApiKey)
        {
            Console.WriteLine("Running RAG example...");

            var kernel = Kernel.CreateBuilder()
                .AddOpenAIChatCompletion(model, apiKey, orgId)
                .Build();

            // Create a web search plugin
            var webSearchPlugin = new WebSearchEnginePlugin(new BingConnector(bingApiKey));
            kernel.ImportPluginFromObject(webSearchPlugin, "bing");

            // The URL to fetch content from
            var url = "https://seedcoffeehouse.com/pages/menu";

            // The question to ask
            var question = "what kind of coffee's do you have?";

            // Create a prompt that uses the web content to answer the user's question
            var prompt = @$"
Use the content from the following URL to answer the question.
URL: {url}
Question: {question}

Content: {{""bing.search[URL: {url}]""}}

Answer:
";

            // Execute the prompt
            var result = await kernel.InvokePromptAsync(prompt);

            // Print the result
            Console.WriteLine(result);
        }
    }
}


