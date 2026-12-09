// 示範在 record 中加入私有快取欄位時，對相等性與 with 複製的影響，以及修正方式。

Console.WriteLine("=== 反例：未處理相等性與複製建構式 ===");
var a = new UncorrectedPoint(3, 4);
var b = new UncorrectedPoint(3, 4);
Console.WriteLine($"讀取快取前 a == b: {a == b}"); // True

_ = a.DistanceFromOrigin;
Console.WriteLine($"讀取快取後 a == b: {a == b}"); // False!

var badMoved = a with { Y = 5 };
Console.WriteLine($"with 修改後距離（沿用舊快取）: {badMoved.DistanceFromOrigin}"); // 5

Console.WriteLine();
Console.WriteLine("=== 正確：自訂相等性與私有複製建構式 ===");
var p1 = new Point(3, 4);
var p2 = new Point(3, 4);
Console.WriteLine($"讀取快取前 p1 == p2: {p1 == p2}"); // True

Console.WriteLine($"p1 距離: {p1.DistanceFromOrigin}"); // 5
Console.WriteLine($"讀取快取後 p1 == p2: {p1 == p2}"); // True

var moved = p1 with { Y = 5 };
Console.WriteLine($"with 修改後距離（重新計算）: {moved.DistanceFromOrigin:F2}"); // 5.83

// 反例：快取欄位會參與預設相等性比較，也會被 with 淺層複製。
public sealed record UncorrectedPoint(double X, double Y)
{
    private double? _distanceCache;

    public double DistanceFromOrigin =>
        _distanceCache ??= Math.Sqrt(X * X + Y * Y);
}

// 修正版：排除快取欄位參與相等性，並在複製建構式中重置快取。
public sealed record Point(double X, double Y)
{
    private double? _distanceCache;

    public double DistanceFromOrigin =>
        _distanceCache ??= Math.Sqrt(X * X + Y * Y);

    public bool Equals(Point? other) =>
        other is not null && X.Equals(other.X) && Y.Equals(other.Y);

    public override int GetHashCode() => HashCode.Combine(X, Y);

    // 自訂複製建構式：只複製 X 與 Y，讓 _distanceCache 維持 null。
    private Point(Point other) => (X, Y) = other;
}
