using System.Diagnostics;
using System.Linq;
using Algoritimos.Models;

namespace Algoritimos.Algorithms;

public sealed class RadixSortAlgorithm : ISortAlgorithm
{
    public string Name => "Radix Sort";
    public bool HasDeterministicProgress => true;

    public SortResult Sort(int[] array, IProgress<int>? progress, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        int comparisons = 0;
        const int swaps = 0; // Counting sort passes move elements, they don't swap.

        int max = array.Length == 0 ? 0 : array.Max();
        int totalPasses = 0;
        for (int m = max; m > 0; m /= 10)
        {
            totalPasses++;
        }
        totalPasses = Math.Max(1, totalPasses);

        int pass = 0;
        for (int exp = 1; max / exp > 0; exp *= 10)
        {
            cancellationToken.ThrowIfCancellationRequested();

            CountingSortByDigit(array, exp, ref comparisons);
            pass++;
            progress?.Report(pass * 100 / totalPasses);
        }

        stopwatch.Stop();
        return new SortResult(comparisons, swaps, stopwatch.ElapsedMilliseconds);
    }

    private static void CountingSortByDigit(int[] array, int exp, ref int comparisons)
    {
        int n = array.Length;
        var output = new int[n];
        var count = new int[10];

        for (int i = 0; i < n; i++)
        {
            int digit = (array[i] / exp) % 10;
            count[digit]++;
        }

        for (int i = 1; i < 10; i++)
        {
            count[i] += count[i - 1];
        }

        for (int i = n - 1; i >= 0; i--)
        {
            int digit = (array[i] / exp) % 10;
            output[count[digit] - 1] = array[i];
            count[digit]--;
            comparisons++;
        }

        Array.Copy(output, array, n);
    }
}
