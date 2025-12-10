using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using Microsoft.SemanticKernel.Embeddings;
using UglyToad.PdfPig;

namespace MasteringDotNetRAGandAgents
{
    public class RAG
    {
        public static async Task RunAsync(string apiKey, string model, string orgId)
        {
            Console.WriteLine("Running RAG example...");

            var kernel = Kernel.CreateBuilder()
                .AddOpenAIChatCompletion(model, apiKey, orgId)
                .Build();

            // Create embedding generator
            var embeddingGenerator = new OpenAI.Embeddings.EmbeddingClient("text-embedding-ada-002", apiKey);

            // The PDF file to load
            var pdfPath = "./Accounting-Interview-questions.pdf";

            if (!File.Exists(pdfPath))
            {
                Console.WriteLine($"Error: PDF file not found at {pdfPath}");
                Console.WriteLine("Please place a 'Accounting-Interview-questions.pdf' file in the application directory.");
                return;
            }

            // Extract text from PDF
            string pdfText = ExtractTextFromPdf(pdfPath);
            Console.WriteLine($"Extracted {pdfText.Length} characters from PDF.\n");

            // Split text into chunks for better retrieval
            var chunks = SplitIntoChunks(pdfText, 500);
            Console.WriteLine($"Split into {chunks.Count} chunks.\n");

            // The question to ask
            var question = "how many chapters are in the document?";

            // Generate embedding for the question
            var questionEmbeddingResponse = await embeddingGenerator.GenerateEmbeddingAsync(question);
            var questionEmbedding = questionEmbeddingResponse.Value.ToFloats().ToArray();

            // Generate embeddings for all chunks and find most relevant
            var chunkEmbeddings = new List<(string chunk, float[] embedding)>();
            foreach (var chunk in chunks)
            {
                var embeddingResponse = await embeddingGenerator.GenerateEmbeddingAsync(chunk);
                var embedding = embeddingResponse.Value.ToFloats().ToArray();
                chunkEmbeddings.Add((chunk, embedding));
            }

            // Calculate similarity and get top 3 most relevant chunks
            var relevantChunks = chunkEmbeddings
                .Select(ce => (chunk: ce.chunk, similarity: CosineSimilarity(questionEmbedding, ce.embedding)))
                .OrderByDescending(x => x.similarity)
                .Take(3)
                .Select(x => x.chunk)
                .ToList();

            Console.WriteLine("Retrieved most relevant content from PDF.\n");

            // Create a prompt that uses the PDF content to answer the user's question
            var context = string.Join("\n\n", relevantChunks);
            var prompt = $@"
Use the following context from a menu PDF to answer the question.

Context:
{context}

Question: {question}

Answer:
";

            // Execute the prompt
            var result = await kernel.InvokePromptAsync(prompt);

            // Print the result
            Console.WriteLine("Answer:");
            Console.WriteLine(result);
        }

        private static string ExtractTextFromPdf(string pdfPath)
        {
            using var document = PdfDocument.Open(pdfPath);
            var text = string.Join("\n", document.GetPages().Select(p => p.Text));
            return text;
        }

        private static List<string> SplitIntoChunks(string text, int chunkSize)
        {
            var chunks = new List<string>();
            var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            
            for (int i = 0; i < words.Length; i += chunkSize)
            {
                var chunk = string.Join(" ", words.Skip(i).Take(chunkSize));
                chunks.Add(chunk);
            }

            return chunks;
        }

        private static float CosineSimilarity(float[] vec1, float[] vec2)
        {
            float dotProduct = 0;
            float magnitudeA = 0;
            float magnitudeB = 0;

            for (int i = 0; i < vec1.Length; i++)
            {
                dotProduct += vec1[i] * vec2[i];
                magnitudeA += vec1[i] * vec1[i];
                magnitudeB += vec2[i] * vec2[i];
            }

            return dotProduct / (MathF.Sqrt(magnitudeA) * MathF.Sqrt(magnitudeB));
        }
    }
}


