using Logistics_Management_System.Algorithms;
using Logistics_Management_System.DataStructures;
using Logistics_Management_System.Domain.Entities;
using System.Diagnostics;

namespace Logistics_Management_System.Benchmarks;

/// <summary>
/// Ejecuta y mide el rendimiento de los algoritmos de ordenamiento y búsqueda
/// sobre los arreglos generados por <see cref="RandomPackageGenerator"/>.
/// Incluye calentamiento (warm-up) del JIT y mide tanto tiempo real (wall-clock)
/// como tiempo de CPU usando <see cref="Stopwatch"/> y
/// <see cref="Process.GetCurrentProcess()"/>.
/// </summary>
public sealed class PerformanceBenchmarkRunner
{
    // ── Resultado de una medición ────────────────────────────────────────────

    /// <summary>
    /// Resultado de un benchmark individual.
    /// </summary>
    public sealed class BenchmarkResult
    {
        /// <summary>Nombre identificador de la prueba.</summary>
        public string   TestName          { get; }

        /// <summary>Número de registros procesados.</summary>
        public int      RecordCount       { get; }

        /// <summary>Tiempo real transcurrido en milisegundos.</summary>
        public double   WallClockMs       { get; }

        /// <summary>Tiempo de CPU consumido en milisegundos.</summary>
        public double   CpuTimeMs         { get; }

        internal BenchmarkResult(string testName, int recordCount,
                                 double wallClockMs, double cpuTimeMs)
        {
            TestName    = testName;
            RecordCount = recordCount;
            WallClockMs = wallClockMs;
            CpuTimeMs   = cpuTimeMs;
        }

        /// <inheritdoc/>
        public override string ToString() =>
            $"{TestName} | {RecordCount:N0} reg | Tiempo: {WallClockMs:F2} ms | CPU: {CpuTimeMs:F2} ms";
    }

    // ── Dependencias ─────────────────────────────────────────────────────────

    private readonly RandomPackageGenerator _generator = new();
    private readonly PackageQuickSorter     _sorter    = new();

    // ── Método principal ─────────────────────────────────────────────────────

    /// <summary>
    /// Ejecuta el banco de pruebas completo sobre los tres tamaños de datos definidos
    /// (10k, 50k, 100k) y devuelve los resultados como arreglo.
    /// Realiza calentamiento del JIT antes de las mediciones reales.
    /// </summary>
    /// <returns>Arreglo con todos los resultados del benchmark.</returns>
    public BenchmarkResult[] RunAll()
    {
        // Calentamiento del JIT: forzar compilación de los métodos críticos
        WarmUpJit();

        int[] sizes = { RandomPackageGenerator.SizeSmall,
                         RandomPackageGenerator.SizeMedium,
                         RandomPackageGenerator.SizeLarge };

        // 2 pruebas por tamaño (QuickSort + Búsqueda ABB) × 3 tamaños = 6 resultados
        BenchmarkResult[] results = new BenchmarkResult[sizes.Length * 2];
        int               index   = 0;

        for (int s = 0; s < sizes.Length; s++)
        {
            int      count    = sizes[s];
            Package[] packages = _generator.Generate(count);

            // — Benchmark 1: QuickSort por peso —
            Package[] sortCopy = CopyArray(packages, count);
            results[index++] = Measure(
                $"QuickSort (Peso)",
                count,
                () => _sorter.Sort(sortCopy, PackageQuickSorter.SortCriteria.WeightAscending)
            );

            // — Benchmark 2: Inserción en ABB + búsqueda 100 guías aleatorias —
            results[index++] = Measure(
                $"ABB Insert+Search",
                count,
                () =>
                {
                    PackageBinarySearchTree bst = new();
                    for (int i = 0; i < count; i++)
                        bst.Insert(packages[i]);

                    // Buscar 100 guías distribuidas uniformemente
                    int step = count / 100;
                    for (int i = 0; i < count; i += step)
                        bst.Search(packages[i].TrackingNumber);
                }
            );
        }

        return results;
    }

    // ── Métodos privados ─────────────────────────────────────────────────────

    /// <summary>
    /// Mide el tiempo real y de CPU de la acción indicada.
    /// </summary>
    private BenchmarkResult Measure(string testName, int recordCount, Action action)
    {
        // Capturar el estado del proceso antes de la prueba
        Process   proc         = Process.GetCurrentProcess();
        TimeSpan  cpuBefore    = proc.TotalProcessorTime;
        Stopwatch sw           = Stopwatch.StartNew();

        action();

        sw.Stop();
        proc.Refresh();
        TimeSpan cpuAfter = proc.TotalProcessorTime;

        double wallMs = sw.Elapsed.TotalMilliseconds;
        double cpuMs  = (cpuAfter - cpuBefore).TotalMilliseconds;

        return new BenchmarkResult(testName, recordCount, wallMs, cpuMs);
    }

    /// <summary>
    /// Calentamiento del JIT: ejecuta operaciones sobre un conjunto pequeño
    /// para que el compilador JIT ya haya compilado todos los métodos críticos.
    /// </summary>
    private void WarmUpJit()
    {
        Package[] warmup = _generator.Generate(100);
        _sorter.Sort(warmup, PackageQuickSorter.SortCriteria.WeightAscending);

        PackageBinarySearchTree bst = new();
        for (int i = 0; i < warmup.Length; i++)
            bst.Insert(warmup[i]);
        bst.Search("TRK-0000000050");
    }

    /// <summary>
    /// Copia los primeros <paramref name="count"/> elementos del arreglo origen.
    /// </summary>
    private Package[] CopyArray(Package[] source, int count)
    {
        Package[] copy = new Package[count];
        for (int i = 0; i < count; i++)
            copy[i] = source[i];
        return copy;
    }
}
