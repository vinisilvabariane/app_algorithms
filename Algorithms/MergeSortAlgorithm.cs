using System.Diagnostics;
using Algoritimos.Models;

namespace Algoritimos.Algorithms;

public sealed class MergeSortAlgorithm : ISortAlgorithm
{
    public string Name => "Merge Sort";
    public bool HasDeterministicProgress => false;

    public SortResult Sort(int[] array, IProgress<int>? progress, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        int comparisons = 0;
        int swaps = 0;

        MergeSortRecursive(array, 0, array.Length - 1, cancellationToken, ref comparisons, ref swaps);

        stopwatch.Stop();
        return new SortResult(comparisons, swaps, stopwatch.ElapsedMilliseconds);
    }

    private static void MergeSortRecursive(int[] array, int left, int right, CancellationToken cancellationToken, ref int comparisons, ref int swaps)
    {
        if (left >= right)
        {
            return;
        }

        cancellationToken.ThrowIfCancellationRequested();

        int middle = left + (right - left) / 2;
        MergeSortRecursive(array, left, middle, cancellationToken, ref comparisons, ref swaps);
        MergeSortRecursive(array, middle + 1, right, cancellationToken, ref comparisons, ref swaps);
        Merge(array, left, middle, right, ref comparisons, ref swaps);
    }

    private static void Merge(int[] array, int left, int middle, int right, ref int comparisons, ref int swaps)
    {
        int leftSize = middle - left + 1;
        int rightSize = right - middle;
        var leftArray = new int[leftSize];
        var rightArray = new int[rightSize];
        Array.Copy(array, left, leftArray, 0, leftSize);
        Array.Copy(array, middle + 1, rightArray, 0, rightSize);

        int i = 0, j = 0, k = left;

        while (i < leftSize && j < rightSize)
        {
            comparisons++;
            if (leftArray[i] <= rightArray[j])
            {
                array[k] = leftArray[i];
                i++;
            }
            else
            {
                array[k] = rightArray[j];
                j++;
            }
            k++;
            swaps++;
        }

        while (i < leftSize)
        {
            array[k] = leftArray[i];
            i++;
            k++;
            swaps++;
        }

        while (j < rightSize)
        {
            array[k] = rightArray[j];
            j++;
            k++;
            swaps++;
        }
    }
}
