// T をそのまま使う方法と成功ラッパーを比較し、ケース型の重複を示す。

// 成功データの型が Error と重ならないなら、T を直接使う方法も妥当。
DirectResult<Order> directOrder = new Order("ORD-001", false);
Console.WriteLine(DescribeDirect(directOrder));


// ケース型の重複：T が Error なら暗黙の変換が曖昧になる（CS0457）：
// DirectResult<Error> r1 = new Error("Invalid ID");

// T が object の場合、ジェネリックメソッドで T にマッチさせると
// コンパイルは通るが、実行時に Error を成功と誤認する：
DirectResult<object> overlappingResult = new Error("Invalid ID");
Console.WriteLine($"反例の結果：{DescribeDirect(overlappingResult)}");
// 出力：反例の結果：Success: Error { Message = Invalid ID }

// 専用の Success<T> でケース型を分離する。
WrappedResult<object> safeError = new Error("Invalid ID");
WrappedResult<object> safeSuccess = new Success<object>("ORD-001");
Console.WriteLine($"正解（エラー）：{DescribeWrapped(safeError)}");
Console.WriteLine($"正解（成功）：  {DescribeWrapped(safeSuccess)}");

// 第 3 章の設計をもとに、注文を ID と提出状態に簡略化する。
var draft = new Order("ORD-002", false);
foreach (var result in new[]
{
    Submit(draft),
    Submit(draft with { IsSubmitted = true }),
    default(WrappedResult<Order>)
})
{
    switch (result)
    {
        case Success<Order> { Value: var submitted }:
            Console.WriteLine("提出済み：" + submitted.Id);
            break;
        case Error error:
            Console.WriteLine("提出失敗：" + error.Message);
            break;
        case null:
            Console.WriteLine("結果が空です。");
            break;
    }
}

WrappedResult<Error> errorData =
    new Success<Error>(new Error("Stored data"));
WrappedResult<Error> failure = new Error("Invalid ID");
Console.WriteLine(DescribeWrapped(errorData));
Console.WriteLine(DescribeWrapped(failure));

// 実際には明細の検証も残す。ここでは状態チェックと結果型を示す。
static WrappedResult<Order> Submit(Order order)
{
    ArgumentNullException.ThrowIfNull(order);
    if (order.IsSubmitted)
        return new Error("下書きの注文だけを提出できます。");

    var submitted = order with { IsSubmitted = true };
    return new Success<Order>(submitted);
}

static string DescribeDirect<T>(DirectResult<T> r) => r switch
{
    T val => $"Success: {val}",
    Error err => $"Error: {err.Message}",
    null => "Null"
};

static string DescribeWrapped<T>(WrappedResult<T> r) => r switch
{
    Success<T> s => $"Success: {s.Value}",
    Error err => $"Error: {err.Message}",
    null => "Null"
};

public sealed record Order(string Id, bool IsSubmitted);
public sealed record Error(string Message);
public sealed record Success<T>(T Value);

// 成功データの型が Error と重ならないなら、T を直接使う方法も妥当。
public union DirectResult<T>(T, Error);

// 専用の Success<T> でケース型を分離する。
public union WrappedResult<T>(Success<T>, Error);
