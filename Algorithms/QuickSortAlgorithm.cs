using System.Diagnostics;
using Algoritimos.Models;

namespace Algoritimos.Algorithms;

public sealed class QuickSortAlgorithm : ISortAlgorithm
{
    public string Name => "Quick Sort";
    public bool HasDeterministicProgress => false;

    public SortResult Sort(int[] array, IProgress<int>? progress, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        int comparisons = 0;
        int swaps = 0;

        QuickSortRecursive(array, 0, array.Length - 1, cancellationToken, ref comparisons, ref swaps);

        stopwatch.Stop();
        return new SortResult(comparisons, swaps, stopwatch.ElapsedMilliseconds);
    }

    private static void QuickSortRecursive(int[] array, int low, int high, CancellationToken cancellationToken, ref int comparisons, ref int swaps)
    {
        if (low >= high)
        {
            return;
        }

        cancellationToken.ThrowIfCancellationRequested();

        int pivotIndex = Partition(array, low, high, ref comparisons, ref swaps);
        QuickSortRecursive(array, low, pivotIndex - 1, cancellationToken, ref comparisons, ref swaps);
        QuickSortRecursive(array, pivotIndex + 1, high, cancellationToken, ref comparisons, ref swaps);
    }

    private static int Partition(int[] array, int low, int high, ref int comparisons, ref int swaps)
    {
        int pivot = array[high];
        int i = low - 1;

        for (int j = low; j < high; j++)
        {
            comparisons++;
            if (array[j] <= pivot)
            {
                i++;
                Swap(array, i, j, ref swaps);
            }
        }
        Swap(array, i + 1, high, ref swaps);
        return i + 1;
    }

    private static void Swap(int[] array, int i, int j, ref int swaps)
    {
        (array[i], array[j]) = (array[j], array[i]);
        swaps++;
    }
}
