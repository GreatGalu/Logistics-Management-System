using Logistics_Management_System.Domain.Entities;
using Logistics_Management_System.Domain.Enums;

namespace Logistics_Management_System.Algorithms;

/// <summary>
/// Ordena arreglos de <see cref="Package"/> usando QuickSort in-place.
/// Complejidad promedio: O(n log n). No usa Array.Sort() ni colecciones nativas.
/// </summary>
public sealed class PackageQuickSorter
{
    /// <summary>Criterios disponibles para ordenar los paquetes.</summary>
    public enum SortCriteria
    {
        /// <summary>Ordena por peso en kilogramos (ascendente).</summary>
        WeightAscending,

        /// <summary>Ordena por código postal de destino (lexicográfico ascendente).</summary>
        PostalCodeAscending,

        /// <summary>Ordena por prioridad de envío (Express primero, luego Standard).</summary>
        PriorityAscending
    }

    // ── Métodos públicos ─────────────────────────────────────────────────────

    /// <summary>
    /// Ordena el arreglo <paramref name="packages"/> in-place con QuickSort
    /// usando el criterio indicado.
    /// </summary>
    /// <param name="packages">Arreglo a ordenar (se modifica directamente).</param>
    /// <param name="criteria">Criterio de ordenamiento.</param>
    public void Sort(Package[] packages, SortCriteria criteria)
    {
        if (packages is null || packages.Length < 2) return;
        QuickSort(packages, 0, packages.Length - 1, criteria);
    }

    // ── QuickSort interno ────────────────────────────────────────────────────

    /// <summary>
    /// QuickSort recursivo in-place. Estrategia de pivote: último elemento del subarreglo.
    /// </summary>
    private void QuickSort(Package[] arr, int low, int high, SortCriteria criteria)
    {
        if (low >= high) return;

        int pivotIndex = Partition(arr, low, high, criteria);
        QuickSort(arr, low,          pivotIndex - 1, criteria);
        QuickSort(arr, pivotIndex + 1, high,         criteria);
    }

    /// <summary>
    /// Particiona el subarreglo usando el último elemento como pivote.
    /// Devuelve el índice final del pivote.
    /// </summary>
    private int Partition(Package[] arr, int low, int high, SortCriteria criteria)
    {
        Package pivot = arr[high]; // Pivote: último elemento
        int     i     = low - 1;  // Índice del último elemento menor que el pivote

        for (int j = low; j < high; j++)
        {
            if (Compare(arr[j], pivot, criteria) <= 0)
            {
                i++;
                Swap(arr, i, j); // Mover elemento menor al lado izquierdo
            }
        }

        Swap(arr, i + 1, high); // Colocar el pivote en su posición correcta
        return i + 1;
    }

    /// <summary>
    /// Compara dos paquetes según el criterio de ordenamiento seleccionado.
    /// </summary>
    /// <returns>Negativo si a &lt; b, 0 si a == b, positivo si a &gt; b.</returns>
    private int Compare(Package a, Package b, SortCriteria criteria)
    {
        return criteria switch
        {
            SortCriteria.WeightAscending =>
                a.WeightKg.CompareTo(b.WeightKg),

            SortCriteria.PostalCodeAscending =>
                string.Compare(a.DestinationPostalCode, b.DestinationPostalCode,
                               StringComparison.Ordinal),

            SortCriteria.PriorityAscending =>
                ((int)a.Priority).CompareTo((int)b.Priority),

            _ => 0
        };
    }

    /// <summary>
    /// Intercambia dos elementos del arreglo.
    /// </summary>
    private static void Swap(Package[] arr, int i, int j)
    {
        Package temp = arr[i];
        arr[i]       = arr[j];
        arr[j]       = temp;
    }
}
