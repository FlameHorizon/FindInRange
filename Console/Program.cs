using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;

namespace Console;

public struct Range
{
    public int Start { get; }
    public int End { get; }

    public Range(int start, int end)
    {
        Start = start;
        End = end;
    }
}

public class RangeSlicer
{
    private readonly List<Range> _ranges = new();

    public RangeSlicer(int start, int end)
    {
        _ranges.Add(new Range(start, end));
    }

    public void Split(int value)
    {
        int index = FindRangeIndex(value);
        if (index < 0) return; // value not inside any range

        var r = _ranges[index];

        _ranges.RemoveAt(index);

        if (value > r.Start)
        {
            _ranges.Insert(index, new Range(r.Start, value - 1));
        }

        if (value < r.End)
        {
            _ranges.Insert(
                index + (value > r.Start ? 1 : 0),
                new Range(value + 1, r.End));
        }
    }

    private int FindRangeIndex(int value)
    {
        int lo = 0, hi = _ranges.Count - 1;
        while (lo <= hi)
        {
            int mid = (lo + hi) / 2;
            var r = _ranges[mid];

            if (value < r.Start)
                hi = mid - 1;
            else if (value > r.End)
                lo = mid + 1;
            else
                return mid; // found containing range
        }
        return -1;
    }

    public IReadOnlyList<Range> Ranges => _ranges;
}

public class RangeSlicerBenchmarks
{
    private readonly RangeSlicer _slicer;
    private readonly int[] _values = new int[1_000_00];

    public RangeSlicerBenchmarks()
    {
        _slicer = new RangeSlicer(0, int.MaxValue);
        var rnd = new Random(42);
        for (int i = 0; i < _values.Length; i++)
            _values[i] = rnd.Next(); // full int range
    }

    [Benchmark]
    public void Split()
    {
        for (int i = 0; i < _values.Length; i++)
        {
            _slicer.Split(_values[i]);
        }
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        var summary = BenchmarkRunner.Run<RangeSlicerBenchmarks>();
    }
}


