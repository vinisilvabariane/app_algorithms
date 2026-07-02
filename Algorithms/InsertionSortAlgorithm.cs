using System.Diagnostics;
using Algoritimos.Models;

namespace Algoritimos.Algorithms;

public sealed class InsertionSortAlgorithm : ISortAlgorithm
{
    public string Name => "Insertion Sort";
    public bool HasDeterministicProgress => true;

    public SortResult Sort(int[] array, IProgress<int>? progress, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        int comparisons = 0;
        int swaps = 0;
        int length = array.Length;
        int reportEvery = Math.Max(1, length / 100);

        for (int i = 1; i < length; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            int key = array[i];
            int j = i - 1;

            while (j >= 0)
            {
                comparisons++;
                if (array[j] > key)
                {
                    array[j + 1] = array[j];
                    j--;
                    swaps++;
                }
                else
                {
                    break;
                }
            }
            array[j + 1] = key;

            if (i % reportEvery == 0)
            {
                progress?.Report(i * 100 / length);
            }
        }

        stopwatch.Stop();
        return new SortResult(comparisons, swaps, stopwatch.ElapsedMilliseconds);
    }
}
