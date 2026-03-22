using System.Diagnostics;

RunTest("JIT App", @"C:\Users\Chandana.Jagath\source\repos\AOTPerformanceDemo\JitApp\bin\Release\net10.0\JitApp.exe");

RunTest("Native AOT App", @"C:\Users\Chandana.Jagath\source\repos\AOTPerformanceDemo\AotApp\bin\Release\net10.0\win-x64\publish\AotApp.exe");

static void RunTest(string name, string path)
{
    Console.WriteLine($"\nRunning {name}..."); 
    var sw = Stopwatch.StartNew(); 

    var process = new Process
    {
        StartInfo = new ProcessStartInfo
        {
            FileName = path,
            RedirectStandardOutput = true,
            UseShellExecute = false
        }
    }; 
    
    process.Start();
    process.WaitForExit(); 
    sw.Stop(); 
    
    Console.WriteLine($"{name} Total Time (including startup): {sw.ElapsedMilliseconds} ms");
}