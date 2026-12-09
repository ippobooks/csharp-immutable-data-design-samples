// 示範泛型 union 裸用型別參數 T 的陷阱，以及替成功案例加上包裝型別的修正方式。

// 反例：若 T 為 Error，隱含轉換模稜兩可，會產生編譯錯誤（CS0457）：
// UnsafeResult<Error> r1 = new Error("Invalid ID");

// 若 T 為 object，透過泛型方法比對 T 時編譯不會報錯，
// 執行期卻會把 Error 誤判為成功案例：
UnsafeResult<object> unsafeResult = new Error("Invalid ID");
Console.WriteLine($"反例結果：{DescribeUnsafe(unsafeResult)}");
// 輸出：反例結果：Success: Error { Message = Invalid ID }

// 正確：替成功案例加上專屬包裝型別 Success<T>，各案例型別彼此互斥。
SafeResult<object> safeError = new Error("Invalid ID");
SafeResult<object> safeSuccess = new Success<object>("ORD-001");
Console.WriteLine($"正確（錯誤案例）：{DescribeSafe(safeError)}");
Console.WriteLine($"正確（成功案例）：{DescribeSafe(safeSuccess)}");

static string DescribeUnsafe<T>(UnsafeResult<T> r) => r switch
{
    T val => $"Success: {val}",
    Error err => $"Error: {err.Message}",
    null => "Null"
};

static string DescribeSafe<T>(SafeResult<T> r) => r switch
{
    Success<T> s => $"Success: {s.Value}",
    Error err => $"Error: {err.Message}",
    null => "Null"
};

public sealed record Error(string Message);
public sealed record Success<T>(T Value);

// ✗ 反例：裸用型別參數 T 當作案例型別
public union UnsafeResult<T>(T, Error);

// ✓ 正確：以 Success<T> 包裝成功案例
public union SafeResult<T>(Success<T>, Error);
