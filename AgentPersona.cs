using System;
using System.Threading.Tasks;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.OpenAI;

namespace MasteringDotNetRAGandAgents
{
    public class AgentPersona
    {
        public static async Task RunAsync(string apiKey, string model, string orgId)
        {
            Console.WriteLine("Running Agent Persona example...");

            var kernel = Kernel.CreateBuilder()
                .AddOpenAIChatCompletion(model, apiKey, orgId)
                .Build();

            var blogWriter = kernel.CreateFunctionFromPrompt("Write a blog post on the topic of {{$input}}.");
            var seoExpert = kernel.CreateFunctionFromPrompt("Given the blog post, provide SEO suggestions.\n{{$input}}");
            var complianceOfficer = kernel.CreateFunctionFromPrompt("Given the blog post, remove any bad language or words.\n{{$input}}");

            var topic = "The future of AI";
            var blogPost = await kernel.InvokeAsync(blogWriter, new() {{ "input", topic }});
            Console.WriteLine($"Blog Writer's draft:\n{blogPost}\n");

            var seoSuggestions = await kernel.InvokeAsync(seoExpert, new() {{ "input", blogPost.ToString() }});
            Console.WriteLine($"SEO Expert's suggestions:\n{seoSuggestions}\n");

            var compliantBlogPost = await kernel.InvokeAsync(complianceOfficer, new() {{ "input", blogPost.ToString() }});
            Console.WriteLine($"Compliance Officer's version:\n{compliantBlogPost}\n");

            // Manager decides the final version
            // In this simple example, we'll just use the compliant version.
            var finalBlogPost = compliantBlogPost;

            Console.WriteLine($"Final Blog Post:\n{finalBlogPost}");
        }
    }
}


