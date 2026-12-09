using System.Collections.Frozen;

// Prepare data at initialization, then freeze it for later lookups.
var categoryNames = new Dictionary<string, string>
{
    ["BOOK"] = "Books",
    ["SOFTWARE"] = "Software"
}.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

Console.WriteLine(categoryNames["book"]); // Output: Books

var supportedCurrencies = new[] { "TWD", "USD", "JPY" }
    .ToFrozenSet(StringComparer.OrdinalIgnoreCase);

Console.WriteLine(supportedCurrencies.Contains("usd")); // Output: True
