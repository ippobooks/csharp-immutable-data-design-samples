// 示範直接使用 T 與成功包裝型別的差異，以及案例重疊的風險。

// 當成功資料型別與 Error 不重疊時，直接使用 T 也能清楚表示結果。
DirectResult<Order> directOrder = new Order("ORD-001", false);
Console.WriteLine(DescribeDirect(directOrder));


// 案例型別重疊：若 T 為 Error，隱含轉換有歧義（CS0457）：
// DirectResult<Error> r1 = new Error("Invalid ID");

// 若 T 為 object，透過泛型方法比對 T 時編譯不會報錯，
// 執行期卻會把 Error 誤判為成功案例：
DirectResult<object> overlappingResult = new Error("Invalid ID");
Console.WriteLine($"反例結果：{DescribeDirect(overlappingResult)}");
// 輸出：反例結果：Success: Error { Message = Invalid ID }

// 使用專屬的 Success<T>，各案例型別彼此互斥。
WrappedResult<object> safeError = new Error("Invalid ID");
WrappedResult<object> safeSuccess = new Success<object>("ORD-001");
Console.WriteLine($"正確（錯誤案例）：{DescribeWrapped(safeError)}");
Console.WriteLine($"正確（成功案例）：{DescribeWrapped(safeSuccess)}");

// 沿用第三章的設計概念，這裡將訂單簡化為編號與提交狀態。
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
            Console.WriteLine("已提交：" + submitted.Id);
            break;
        case Error error:
            Console.WriteLine("提交失敗：" + error.Message);
            break;
        case null:
            Console.WriteLine("結果沒有內容。");
            break;
    }
}

WrappedResult<Error> errorData =
    new Success<Error>(new Error("Stored data"));
WrappedResult<Error> failure = new Error("Invalid ID");
Console.WriteLine(DescribeWrapped(errorData));
Console.WriteLine(DescribeWrapped(failure));

// 完整的訂單項目驗證仍應保留；此處只示範狀態檢查與結果型別。
static WrappedResult<Order> Submit(Order order)
{
    ArgumentNullException.ThrowIfNull(order);
    if (order.IsSubmitted)
        return new Error("只有草稿訂單可以提交。");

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

// 當成功資料型別與 Error 不重疊時，直接使用 T 也能清楚表示結果。
public union DirectResult<T>(T, Error);

// 使用專屬的 Success<T>，各案例型別彼此互斥。
public union WrappedResult<T>(Success<T>, Error);
