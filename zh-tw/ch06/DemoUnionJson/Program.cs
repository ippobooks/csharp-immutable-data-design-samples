using System.Text.Json;
using System.Text.Json.Serialization;

// 示範 .NET 11 System.Text.Json 使用結構分類器往返序列化 C# 15 union。
PaymentMethod method = new CreditCard("TEST-0001", 1200m);
string json = JsonSerializer.Serialize(method);
Console.WriteLine(json);

PaymentMethod copy = JsonSerializer.Deserialize<PaymentMethod>(json);
Console.WriteLine(copy switch
{
    CreditCard card => $"信用卡：{card.Amount}",
    Cash cash => $"現金：{cash.Amount}",
    BankTransfer bank => $"銀行轉帳：{bank.Amount}",
    null => "未提供付款方式"
});

foreach (PaymentMethod value in new PaymentMethod[]
    { new Cash(500m), new BankTransfer("TEST-ACCOUNT", 800m), default })
{
    string text = JsonSerializer.Serialize(value);
    var restored = JsonSerializer.Deserialize<PaymentMethod>(text);
    Console.WriteLine($"{text} -> {restored.Value?.GetType().Name ?? "null"}");
}

// 同時混入兩種付款方式的必要欄位時，分類器無法唯一辨識，會拋出 JsonException。
try
{
    JsonSerializer.Deserialize<PaymentMethod>(
        """{"CardNumber":"A","AccountNo":"B","Amount":100}""");
}
catch (JsonException)
{
    Console.WriteLine("無法唯一辨識付款方式，拒絕還原。");
}

[JsonUnion(TypeClassifier = typeof(JsonUnionTypeStructuralClassifier))]
public union PaymentMethod(Cash, CreditCard, BankTransfer);

public sealed record Cash(decimal Amount);
public sealed record CreditCard(
    [property: JsonRequired] string CardNumber, decimal Amount);
public sealed record BankTransfer(
    [property: JsonRequired] string AccountNo, decimal Amount);
