using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Diagnostics;
using AsyncPerformanceTest.Models;

namespace ConsoleClient;

public class Program
{
    private static readonly HttpClient httpClient = new HttpClient();
    private static ILogger<Program>? logger;

    public static async Task Main(string[] args)
    {
        // Setup logging
        var serviceProvider = new ServiceCollection()
            .AddLogging(builder => builder.AddConsole())
            .BuildServiceProvider();

        logger = serviceProvider.GetService<ILogger<Program>>();

        // Configure HttpClient
        httpClient.BaseAddress = new Uri("http://localhost:5000/api/");
        httpClient.Timeout = TimeSpan.FromSeconds(30);

        Console.WriteLine("Performance Test Console Client");
        Console.WriteLine("===============================");
        Console.WriteLine();

        if (args.Length > 0 && args[0].ToLower() == "auto")
        {
            await RunAutomatedTests();
        }
        else
        {
            await RunInteractiveMode();
        }
    }

    private static async Task RunInteractiveMode()
    {
        while (true)
        {
            Console.WriteLine("\nSelect an option:");
            Console.WriteLine("1. Test Sync Controller");
            Console.WriteLine("2. Test Async Controller");
            Console.WriteLine("3. Compare Performance (10 requests each)");
            Console.WriteLine("4. Load Test (100 requests each)");
            Console.WriteLine("5. Exit");
            Console.Write("\nEnter your choice (1-5): ");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    await TestSyncController();
                    break;
                case "2":
                    await TestAsyncController();
                    break;
                case "3":
                    await ComparePerformance(10);
                    break;
                case "4":
                    await ComparePerformance(100);
                    break;
                case "5":
                    Console.WriteLine("Goodbye!");
                    return;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }
    }

    private static async Task RunAutomatedTests()
    {
        Console.WriteLine("Running automated tests...");

        await TestSyncController();
        await TestAsyncController();
        await ComparePerformance(50);

        Console.WriteLine("\nAutomated tests completed!");
    }

    private static async Task TestSyncController()
    {
        Console.WriteLine("\n--- Testing Sync Controller ---");

        try
        {
            var stopwatch = Stopwatch.StartNew();
            var response = await httpClient.GetAsync("sync/products");
            stopwatch.Stop();

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var products = JsonConvert.DeserializeObject<List<Product>>(content);

                Console.WriteLine($"✓ Success! Retrieved {products?.Count ?? 0} products");
                Console.WriteLine($"Response time: {stopwatch.ElapsedMilliseconds}ms");
                Console.WriteLine($"Status: {response.StatusCode}");

                if (products?.Any() == true)
                {
                    Console.WriteLine($"Sample product: {products.First().Name}");
                }
            }
            else
            {
                Console.WriteLine($"✗ Failed with status: {response.StatusCode}");
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Error: {errorContent}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✗ Exception occurred: {ex.Message}");
            logger?.LogError(ex, "Error testing sync controller");
        }
    }

    private static async Task TestAsyncController()
    {
        Console.WriteLine("\n--- Testing Async Controller ---");

        try
        {
            var stopwatch = Stopwatch.StartNew();
            var response = await httpClient.GetAsync("async/products");
            stopwatch.Stop();

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var products = JsonConvert.DeserializeObject<List<Product>>(content);

                Console.WriteLine($"✓ Success! Retrieved {products?.Count ?? 0} products");
                Console.WriteLine($"Response time: {stopwatch.ElapsedMilliseconds}ms");
                Console.WriteLine($"Status: {response.StatusCode}");

                if (products?.Any() == true)
                {
                    Console.WriteLine($"Sample product: {products.First().Name}");
                }
            }
            else
            {
                Console.WriteLine($"✗ Failed with status: {response.StatusCode}");
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Error: {errorContent}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✗ Exception occurred: {ex.Message}");
            logger?.LogError(ex, "Error testing async controller");
        }
    }

    private static async Task ComparePerformance(int requestCount)
    {
        Console.WriteLine($"\n--- Performance Comparison ({requestCount} requests each) ---");

        // Test Sync Controller
        Console.WriteLine("Testing Sync Controller...");
        var syncResults = await MeasurePerformance("sync/products", requestCount);

        // Test Async Controller
        Console.WriteLine("Testing Async Controller...");
        var asyncResults = await MeasurePerformance("async/products", requestCount);

        // Display results
        Console.WriteLine("\n=== PERFORMANCE COMPARISON RESULTS ===");
        Console.WriteLine($"Requests per controller: {requestCount}");
        Console.WriteLine();

        Console.WriteLine("SYNC Controller:");
        DisplayResults(syncResults);

        Console.WriteLine("\nASYNC Controller:");
        DisplayResults(asyncResults);

        Console.WriteLine("\n=== SUMMARY ===");
        var syncAvg = syncResults.Where(r => r > 0).Average();
        var asyncAvg = asyncResults.Where(r => r > 0).Average();

        Console.WriteLine($"Sync Average:  {syncAvg:F2}ms");
        Console.WriteLine($"Async Average: {asyncAvg:F2}ms");

        if (asyncAvg < syncAvg)
        {
            var improvement = ((syncAvg - asyncAvg) / syncAvg) * 100;
            Console.WriteLine($"Async is {improvement:F1}% faster");
        }
        else if (syncAvg < asyncAvg)
        {
            var degradation = ((asyncAvg - syncAvg) / asyncAvg) * 100;
            Console.WriteLine($"Sync is {degradation:F1}% faster");
        }
        else
        {
            Console.WriteLine("Performance is similar");
        }
    }

    private static async Task<List<double>> MeasurePerformance(string endpoint, int requestCount)
    {
        var results = new List<double>();
        var semaphore = new SemaphoreSlim(10, 10); // Limit concurrent requests
        var tasks = new List<Task>();

        for (int i = 0; i < requestCount; i++)
        {
            tasks.Add(Task.Run(async () =>
            {
                await semaphore.WaitAsync();
                try
                {
                    var stopwatch = Stopwatch.StartNew();
                    var response = await httpClient.GetAsync(endpoint);
                    stopwatch.Stop();

                    lock (results)
                    {
                        if (response.IsSuccessStatusCode)
                        {
                            results.Add(stopwatch.Elapsed.TotalMilliseconds);
                        }
                        else
                        {
                            results.Add(-1); // Mark as error
                        }
                    }
                }
                catch
                {
                    lock (results)
                    {
                        results.Add(-1); // Mark as error
                    }
                }
                finally
                {
                    semaphore.Release();
                }
            }));
        }

        await Task.WhenAll(tasks);
        return results;
    }

    private static void DisplayResults(List<double> results)
    {
        var successfulResults = results.Where(r => r > 0).ToList();
        var errorCount = results.Count(r => r <= 0);

        if (successfulResults.Any())
        {
            Console.WriteLine($"  Successful requests: {successfulResults.Count}");
            Console.WriteLine($"  Failed requests: {errorCount}");
            Console.WriteLine($"  Average time: {successfulResults.Average():F2}ms");
            Console.WriteLine($"  Min time: {successfulResults.Min():F2}ms");
            Console.WriteLine($"  Max time: {successfulResults.Max():F2}ms");
            Console.WriteLine($"  Median time: {GetMedian(successfulResults):F2}ms");
        }
        else
        {
            Console.WriteLine($"  All {results.Count} requests failed!");
        }
    }

    private static double GetMedian(List<double> values)
    {
        var sorted = values.OrderBy(x => x).ToList();
        int count = sorted.Count;

        if (count % 2 == 0)
        {
            return (sorted[count / 2 - 1] + sorted[count / 2]) / 2.0;
        }
        else
        {
            return sorted[count / 2];
        }
    }
}