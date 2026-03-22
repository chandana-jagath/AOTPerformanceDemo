using System.Diagnostics;

Console.WriteLine("App starting...");
var sw = Stopwatch.StartNew();
var result = HeavyComputation();

sw.Stop();
Console.WriteLine($"Result: {result}");
Console.WriteLine($"Execution Time: {sw.ElapsedMilliseconds} ms");

static long HeavyComputation()
{
    long sum = 0; for (int i = 0; i < 10_000_000; i++)
    {
        sum += i;
    }
    return sum;
}