// ジェネリック union で型パラメーター T を裸で使う落とし穴と、ラッパー型による修正を示す。

// 反例：T が Error の場合、暗黙の変換が曖昧になりコンパイルエラー（CS0457）：
// UnsafeResult<Error> r1 = new Error("Invalid ID");

// T が object の場合、ジェネリックメソッドで T にマッチさせると
// コンパイルは通るが、実行時に Error を成功と誤認する：
UnsafeResult<object> unsafeResult = new Error("Invalid ID");
Console.WriteLine($"反例の結果：{DescribeUnsafe(unsafeResult)}");
// 出力：反例の結果：Success: Error { Message = Invalid ID }

// 正解：成功ケースを専用の Success<T> で包み、各ケースの型を互いに分離する。
SafeResult<object> safeError = new Error("Invalid ID");
SafeResult<object> safeSuccess = new Success<object>("ORD-001");
Console.WriteLine($"正解（エラー）：{DescribeSafe(safeError)}");
Console.WriteLine($"正解（成功）：  {DescribeSafe(safeSuccess)}");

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

// ✗ 反例：裸の型パラメーター T をそのままケース型にする
public union UnsafeResult<T>(T, Error);

// ✓ 正解：Success<T> で成功ケースを包む
public union SafeResult<T>(Success<T>, Error);
