using System.Text.Json;
using System.Text.Json.Serialization;

// Demonstrates .NET 11 System.Text.Json union round-trip with the structural classifier.
PaymentMethod method = new CreditCard("TEST-0001", 1200m);
string json = JsonSerializer.Serialize(method);
Console.WriteLine(json);

PaymentMethod copy = JsonSerializer.Deserialize<PaymentMethod>(json);
Console.WriteLine(copy switch
{
    CreditCard card => $"Credit card: {card.Amount}",
    Cash cash => $"Cash: {cash.Amount}",
    BankTransfer bank => $"Bank transfer: {bank.Amount}",
    null => "No payment method"
});

foreach (PaymentMethod value in new PaymentMethod[]
    { new Cash(500m), new BankTransfer("TEST-ACCOUNT", 800m), default })
{
    string text = JsonSerializer.Serialize(value);
    var restored = JsonSerializer.Deserialize<PaymentMethod>(text);
    Console.WriteLine($"{text} -> {restored.Value?.GetType().Name ?? "null"}");
}

// Mixing required fields from two cases makes classification ambiguous and throws JsonException.
try
{
    JsonSerializer.Deserialize<PaymentMethod>(
        """{"CardNumber":"A","AccountNo":"B","Amount":100}""");
}
catch (JsonException)
{
    Console.WriteLine("Ambiguous payment payload rejected.");
}

[JsonUnion(TypeClassifier = typeof(JsonUnionTypeStructuralClassifier))]
public union PaymentMethod(Cash, CreditCard, BankTransfer);

public sealed record Cash(decimal Amount);
public sealed record CreditCard(
    [property: JsonRequired] string CardNumber, decimal Amount);
public sealed record BankTransfer(
    [property: JsonRequired] string AccountNo, decimal Amount);
