using System.Diagnostics;
using Algoritimos.Models;

namespace Algoritimos.Algorithms;

public sealed class HeapSortAlgorithm : ISortAlgorithm
{
    public string Name => "Heap Sort";
    public bool HasDeterministicProgress => true;

    public SortResult Sort(int[] array, IProgress<int>? progress, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        int comparisons = 0;
        int swaps = 0;
        int length = array.Length;
        int reportEvery = Math.Max(1, length / 100);

        for (int i = length / 2 - 1; i >= 0; i--)
        {
            Heapify(array, length, i, ref comparisons, ref swaps);
        }

        for (int i = length - 1; i >= 1; i--)
        {
            cancellationToken.ThrowIfCancellationRequested();

            Swap(array, 0, i, ref swaps);
            Heapify(array, i, 0, ref comparisons, ref swaps);

            if (i % reportEvery == 0)
            {
                progress?.Report((length - i) * 100 / length);
            }
        }

        stopwatch.Stop();
        return new SortResult(comparisons, swaps, stopwatch.ElapsedMilliseconds);
    }

    private static void Heapify(int[] array, int size, int rootIndex, ref int comparisons, ref int swaps)
    {
        int largest = rootIndex;
        int left = 2 * rootIndex + 1;
        int right = 2 * rootIndex + 2;

        if (left < size)
        {
            comparisons++;
            if (array[left] > array[largest])
            {
                largest = left;
            }
        }

        if (right < size)
        {
            comparisons++;
            if (array[right] > array[largest])
            {
                largest = right;
            }
        }

        if (largest != rootIndex)
        {
            Swap(array, rootIndex, largest, ref swaps);
            Heapify(array, size, largest, ref comparisons, ref swaps);
        }
    }

    private static void Swap(int[] array, int i, int j, ref int swaps)
    {
        (array[i], array[j]) = (array[j], array[i]);
        swaps++;
    }
}
