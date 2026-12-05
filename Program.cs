using System.Text;
using Sorting;

// La consola SOLO muestra resultados: datos, algoritmo y benchmark viven en la carpeta Shared.
Console.OutputEncoding = Encoding.UTF8;
Console.WriteLine("=== Benchmark Cocktail Sort (C# .NET 10) ===\n");
Console.WriteLine("Tamaños a probar (Enter = 100,1000,10000,50000). Ej: 100,1000,10000,100000");
Console.Write("> ");
string? line = Console.ReadLine();
int[] sizes = string.IsNullOrWhiteSpace(line)
    ? new[] { 100, 1_000, 10_000, 50_000 }
    : line.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Select(int.Parse).ToArray();

Console.WriteLine("\n--- PARTE 1: int, ascendente, distintos tamaños y escenarios ---\n");
PrintHeader();
int lastSize = -1;
foreach (BenchmarkResult r in BenchmarkRunner.RunSizesAndScenarios(sizes))
{
    if (lastSize != -1 && r.Size != lastSize) Console.WriteLine(new string('-', 112));
    lastSize = r.Size;
    PrintRow(r);
}

Console.WriteLine("\n--- PARTE 2: todos los tipos, ambos sentidos, n = 5,000 aleatorio ---\n");
PrintHeader();
SortDirection? lastDir = null;
foreach (BenchmarkResult r in BenchmarkRunner.RunAllTypes(5_000))
{
    if (lastDir != null && r.Direction != lastDir) Console.WriteLine(new string('-', 112));
    lastDir = r.Direction;
    PrintRow(r);
}

Console.WriteLine("\nBenchmark finalizado. Presiona una tecla para salir...");
Console.ReadKey();

static void PrintHeader()
{
    Console.WriteLine($"{"Tipo",-8}{"N",9}  {"Escenario",-10}{"Sentido",-12}{"Tiempo (ms)",13}{"Ticks",14}{"Comparaciones",17}{"Intercambios",16}{"Valida",8}");
    Console.WriteLine(new string('=', 112));
}

static void PrintRow(BenchmarkResult r) =>
    Console.WriteLine($"{r.Type.ToString().ToLower(),-8}{r.Size,9:N0}  {r.Scenario.ToSpanish(),-10}{r.Direction.ToSpanish(),-12}" +
                      $"{r.Metrics.ElapsedMs,13:F3}{r.Metrics.ElapsedTicks,14:N0}{r.Metrics.Comparisons,17:N0}{r.Metrics.Swaps,16:N0}{(r.IsValid ? "OK" : "ERROR"),8}");
