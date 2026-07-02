using System.Diagnostics;
using Algoritimos.Models;

namespace Algoritimos.Algorithms;

public sealed class BubbleSortAlgorithm : ISortAlgorithm
{
    public string Name => "Bubble Sort";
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

            for (int j = 0; j < length - i - 1; j++)
            {
                comparisons++;
                if (array[j] > array[j + 1])
                {
                    (array[j], array[j + 1]) = (array[j + 1], array[j]);
                    swaps++;
                }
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
