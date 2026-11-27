using System.Text.Json;

try
{
    if (args.Length != 1) throw new ArgumentException("Pass one JSON input file");
    using var data = JsonDocument.Parse(File.ReadAllText(args[0]));
    Console.WriteLine(JsonSerializer.Serialize(Analyze(data.RootElement)));
    return 0;
}
catch (Exception error) when (error is IOException or JsonException or FormatException
                               or ArgumentException or InvalidOperationException
                               or KeyNotFoundException or ArithmeticException or IndexOutOfRangeException)
{
    Console.Error.WriteLine(error.Message);
    return 2;
}

static object Analyze(JsonElement input)
{
    decimal capacity = input.GetProperty("crate_capacity_kg").GetDecimal();
    if (capacity <= 0) throw new ArgumentException("Crate capacity must be positive.");
    var names = new HashSet<string>(StringComparer.Ordinal);
    var items = new List<(string Id, string Class, decimal Mass)>();
    foreach (var row in input.GetProperty("items").EnumerateArray())
    {
        string id = RequiredText(row, "id");
        string group = RequiredText(row, "handling_group");
        decimal mass = row.GetProperty("mass_kg").GetDecimal();
        if (!names.Add(id) || mass <= 0)
            throw new ArgumentException("Items need unique IDs and positive masses.");
        items.Add((id, group, mass));
    }
    if (items.Count == 0) throw new ArgumentException("Supply at least one item.");

    var crates = new List<object>();
    var overweight = new List<object>();
    foreach (var group in items.GroupBy(item => item.Class, StringComparer.Ordinal)
        .OrderBy(group => group.Key, StringComparer.Ordinal))
    {
        var bins = new List<Crate>();
        foreach (var item in group.OrderByDescending(item => item.Mass).ThenBy(item => item.Id, StringComparer.Ordinal))
        {
            if (item.Mass > capacity)
            {
                overweight.Add(new { id = item.Id, handling_group = group.Key, mass_kg = item.Mass });
                continue;
            }
            Crate? best = null;
            foreach (var bin in bins)
            {
                if (item.Mass <= bin.Remaining && (best is null || bin.Remaining < best.Remaining))
                    best = bin;
            }
            if (best is null)
            {
                best = new Crate(capacity);
                bins.Add(best);
            }
            best.Items.Add(item.Id);
            best.Remaining -= item.Mass;
        }

        foreach (var bin in bins)
        {
            crates.Add(new
            {
                crate = crates.Count + 1, handling_group = group.Key, item_ids = bin.Items.ToArray(),
                loaded_kg = capacity - bin.Remaining, free_kg = bin.Remaining,
            });
        }
    }
    return new { item_count = items.Count, crate_count = crates.Count, crates, overweight };
}

static string RequiredText(JsonElement row, string key)
{
    var text = row.GetProperty(key).GetString()?.Trim();
    return string.IsNullOrEmpty(text) ? throw new ArgumentException($"Supply {key}.") : text;
}

sealed class Crate(decimal capacity)
{
    public decimal Remaining { get; set; } = capacity;
    public List<string> Items { get; } = new();
}
