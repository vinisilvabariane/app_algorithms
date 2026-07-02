using Algoritimos.Models;

namespace Algoritimos.Algorithms;

public interface ISortAlgorithm
{
    string Name { get; }

    /// <summary>
    /// True when progress can be reported as a real 0-100 percentage.
    /// Recursive divide-and-conquer algorithms report false and drive a marquee bar instead.
    /// </summary>
    bool HasDeterministicProgress { get; }

    SortResult Sort(int[] array, IProgress<int>? progress, CancellationToken cancellationToken);
}
