using System.Text.Json;
using System.Text.Json.Serialization;

// .NET 11 の System.Text.Json 構造分類器による C# 15 union の JSON 往復を示す。
PaymentMethod method = new CreditCard("TEST-0001", 1200m);
string json = JsonSerializer.Serialize(method);
Console.WriteLine(json);

PaymentMethod copy = JsonSerializer.Deserialize<PaymentMethod>(json);
Console.WriteLine(copy switch
{
    CreditCard card => $"クレジットカード：{card.Amount}",
    Cash cash => $"現金：{cash.Amount}",
    BankTransfer bank => $"銀行振込：{bank.Amount}",
    null => "支払い方法未指定"
});

foreach (PaymentMethod value in new PaymentMethod[]
    { new Cash(500m), new BankTransfer("TEST-ACCOUNT", 800m), default })
{
    string text = JsonSerializer.Serialize(value);
    var restored = JsonSerializer.Deserialize<PaymentMethod>(text);
    Console.WriteLine($"{text} -> {restored.Value?.GetType().Name ?? "null"}");
}

// 2 種類の必須フィールドが混在すると一意に判別できず、JsonException が発生する。
try
{
    JsonSerializer.Deserialize<PaymentMethod>(
        """{"CardNumber":"A","AccountNo":"B","Amount":100}""");
}
catch (JsonException)
{
    Console.WriteLine("支払い方法を一意に判別できないため、復元を拒否しました。");
}

[JsonUnion(TypeClassifier = typeof(JsonUnionTypeStructuralClassifier))]
public union PaymentMethod(Cash, CreditCard, BankTransfer);

public sealed record Cash(decimal Amount);
public sealed record CreditCard(
    [property: JsonRequired] string CardNumber, decimal Amount);
public sealed record BankTransfer(
    [property: JsonRequired] string AccountNo, decimal Amount);
