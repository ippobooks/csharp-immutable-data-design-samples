// record に private キャッシュ用フィールドを追加した場合の等価性・with コピーへの影響と修正方法を示す。

Console.WriteLine("=== 反例：等価性とコピーコンストラクター未対応 ===");
var a = new UncorrectedPoint(3, 4);
var b = new UncorrectedPoint(3, 4);
Console.WriteLine($"キャッシュ読み取り前 a == b: {a == b}"); // True

_ = a.DistanceFromOrigin;
Console.WriteLine($"キャッシュ読み取り後 a == b: {a == b}"); // False!

var badMoved = a with { Y = 5 };
Console.WriteLine($"with 更新後の距離（古いキャッシュ）: {badMoved.DistanceFromOrigin}"); // 5

Console.WriteLine();
Console.WriteLine("=== 正解：等価性と private コピーコンストラクターを自作 ===");
var p1 = new Point(3, 4);
var p2 = new Point(3, 4);
Console.WriteLine($"キャッシュ読み取り前 p1 == p2: {p1 == p2}"); // True

Console.WriteLine($"p1 の距離: {p1.DistanceFromOrigin}"); // 5
Console.WriteLine($"キャッシュ読み取り後 p1 == p2: {p1 == p2}"); // True

var moved = p1 with { Y = 5 };
Console.WriteLine($"with 更新後の距離（再計算）: {moved.DistanceFromOrigin:F2}"); // 5.83

// 反例：キャッシュ用フィールドが既定の等価性比較と with コピーに含まれる。
public sealed record UncorrectedPoint(double X, double Y)
{
    private double? _distanceCache;

    public double DistanceFromOrigin =>
        _distanceCache ??= Math.Sqrt(X * X + Y * Y);
}

// 修正版：等価性からキャッシュを除外し、コピーコンストラクターでリセットする。
public sealed record Point(double X, double Y)
{
    private double? _distanceCache;

    public double DistanceFromOrigin =>
        _distanceCache ??= Math.Sqrt(X * X + Y * Y);

    public bool Equals(Point? other) =>
        other is not null && X.Equals(other.X) && Y.Equals(other.Y);

    public override int GetHashCode() => HashCode.Combine(X, Y);

    // 自作コピーコンストラクター：X と Y だけコピーし、_distanceCache は null のままにする。
    private Point(Point other) => (X, Y) = other;
}
