using System.Text;
using BenchmarkDotNet.Attributes;


[MemoryDiagnoser]
public class ShipmentBenchmarks
{

    private const string LineToAdd = "SH-1001 | Ahmed Mostafa | Berlin to Cairo | Delivered Late";
    [Params(10, 100, 1000)]
    public int LineCount { get; set; }
    [Benchmark(Baseline = true)]
    public string StringConcat()
    {
        string result = "";
        for (int i = 0; i < LineCount; i++)
        {
            result += LineToAdd + Environment.NewLine;
        }
        return result;
    }
    [Benchmark]
    public string Builder()
    {
        StringBuilder strbuilder = new();
        for (int i = 0; i < LineCount; i++)
        {
            strbuilder.AppendLine(LineToAdd);
        }
        return strbuilder.ToString();
    }
    [Benchmark]
    public string BuilderWithCapacity()
    {
        int capacity = (LineToAdd.Length + Environment.NewLine.Length) * LineCount;
        StringBuilder strBuilder = new();
        for (int i = 0; i < LineCount; i++)
        {
            strBuilder.AppendLine(LineToAdd);
        } 
        return strBuilder.ToString();

    }
}