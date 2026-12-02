Console.WriteLine("Hello");
var dict = new Dictionary<int, int>();
await foreach (var line in File.ReadLinesAsync("input.txt"))
{
    if (!dict.ContainsKey(int.Parse(line)))
    {
        dict[int.Parse(line)] = 0;
    }
    else
    {
        dict[int.Parse(line)]++;
    }


}
var top3 = dict.OrderByDescending(kv => kv.Value).Take(3);
Console.WriteLine("Top 3 values:");
foreach (var kv in top3)
{
    Console.WriteLine(kv.Key);
}
var totalMultiplied = top3.Aggregate(1, (acc, kv) => acc * kv.Key);
Console.WriteLine(totalMultiplied);
var low3 = dict.OrderBy(kv => kv.Value).Take(3);
Console.WriteLine("Low 3 values:");
foreach (var kv in low3)
{
    Console.WriteLine(kv.Key);
}
var totalLowMultiplied = low3.Aggregate(1, (acc, kv) => acc * kv.Key);
Console.WriteLine(totalLowMultiplied);