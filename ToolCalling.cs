using System;
using System.ComponentModel;
using System.Threading.Tasks;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.OpenAI;

namespace MasteringDotNetRAGandAgents
{
    public class ToolCalling
    {
        public static async Task RunAsync(string apiKey, string model, string orgId)
        {
            Console.WriteLine("Running Tool Calling example...");

            var kernel = Kernel.CreateBuilder()
                .AddOpenAIChatCompletion(model, apiKey, orgId)
                .Build();

            // Add the weather tool
            kernel.ImportPluginFromObject(new WeatherPlugin(),"GetWeather");

            // Create a prompt that requires tool calling
            var prompt = "Do I need a raincoat if I'm going to Paris today?";

            // Execute the prompt
            var result = await kernel.InvokePromptAsync(prompt);

            // Print the result
            Console.WriteLine(result);
        }
    }

    public class WeatherPlugin
    {
        [KernelFunction, Description("Get the weather for a city")]
        public static string GetWeather(string city)
        {
            return "It's 72° F and raining";
        }
    }
}


