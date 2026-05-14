using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;


namespace DotNet_AIAPICall
{
    internal static class Program
    {
        private static async Task<string> GetAIExplanationAsync(string errorMessage)
        {
            // Ollama API endpoint for local Llama model
            var apiUrl = "http://127.0.0.1:11434/api/generate";
            using var client = new HttpClient();
            var requestBody = new
            {
                model = "llama2", // Change to your model name if different
                prompt = $"Explain and fix this error: {errorMessage}",
                stream = false
            };
            var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

            try
            {
                var response = await client.PostAsync(apiUrl, content);
                response.EnsureSuccessStatusCode();
                var responseBody = await response.Content.ReadAsStringAsync();
                // Ollama returns: { "response": "..." }
                using var doc = JsonDocument.Parse(responseBody);
                return doc.RootElement.TryGetProperty("response", out var explanation)
                    ? explanation.GetString() ?? "No explanation provided."
                    : responseBody;
            }
            catch (Exception ex)
            {
                return $"Failed to get AI explanation: {ex.Message}";
            }
        }

        private static async Task Main()
        {
            var math = new MathOperations();

            int a = 15;
            int b = 3;

            Console.WriteLine($"Sample inputs: a = {a}, b = {b}");
            Console.WriteLine($"Add: {a} + {b} = {math.Add(a, b)}");
            Console.WriteLine($"Subtract: {a} - {b} = {math.Subtract(a, b)}");
            Console.WriteLine($"Multiply: {a} * {b} = {math.Multiply(a, b)}");

            try
            {
                Console.WriteLine($"Divide: {a} / {b} = {math.Divide(a, b)}");
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"Divide error: {ex.Message}");
                var aiResponse = await GetAIExplanationAsync(ex.Message);
                Console.WriteLine($"AI Explanation: {aiResponse}");
            }

            // Demonstrate divide-by-zero handling
            b = 0;
            Console.WriteLine($"\nNow demonstrating divide-by-zero with b = {b}:");
            try
            {
                Console.WriteLine($"Divide: {a} / {b} = {math.Divide(a, b)}");
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"Expected error: {ex.Message}");
                var aiResponse = await GetAIExplanationAsync(ex.Message);
                Console.WriteLine($"AI Explanation: {aiResponse}");
            }
        }
    }
}