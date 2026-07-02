using System.Diagnostics;
using Algoritimos.Models;

namespace Algoritimos.Algorithms;

public sealed class SelectionSortAlgorithm : ISortAlgorithm
{
    public string Name => "Selection Sort";
    public bool HasDeterministicProgress => true;

    public SortResult Sort(int[] array, IProgress<int>? progress, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        int comparisons = 0;
        int swaps = 0;
        int length = array.Length;
        int reportEvery = Math.Max(1, length / 100);

        for (int i = 0; i < length - 1; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            int minIndex = i;
            for (int j = i + 1; j < length; j++)
            {
                comparisons++;
                if (array[j] < array[minIndex])
                {
                    minIndex = j;
                }
            }

            if (minIndex != i)
            {
                (array[i], array[minIndex]) = (array[minIndex], array[i]);
                swaps++;
            }

            if (i % reportEvery == 0)
            {
                progress?.Report((i + 1) * 100 / length);
            }
        }

        stopwatch.Stop();
        return new SortResult(comparisons, swaps, stopwatch.ElapsedMilliseconds);
    }
}
