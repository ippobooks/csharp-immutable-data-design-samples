// Demonstrates how a private cache field affects record equality and with-copying, and how to fix both.

Console.WriteLine("=== Anti-pattern: default equality and copy constructor ===");
var a = new UncorrectedPoint(3, 4);
var b = new UncorrectedPoint(3, 4);
Console.WriteLine($"Before reading cache, a == b: {a == b}"); // True

_ = a.DistanceFromOrigin;
Console.WriteLine($"After reading cache, a == b: {a == b}");  // False!

var badMoved = a with { Y = 5 };
Console.WriteLine($"After with (stale cache): {badMoved.DistanceFromOrigin}"); // 5

Console.WriteLine();
Console.WriteLine("=== Fixed: custom equality and private copy constructor ===");
var p1 = new Point(3, 4);
var p2 = new Point(3, 4);
Console.WriteLine($"Before reading cache, p1 == p2: {p1 == p2}"); // True

Console.WriteLine($"p1 distance: {p1.DistanceFromOrigin}"); // 5
Console.WriteLine($"After reading cache, p1 == p2: {p1 == p2}");  // True

var moved = p1 with { Y = 5 };
Console.WriteLine($"After with (recomputed): {moved.DistanceFromOrigin:F2}"); // 5.83

// Anti-pattern: private cache field participates in synthesized equality and with-copying.
public sealed record UncorrectedPoint(double X, double Y)
{
    private double? _distanceCache;

    public double DistanceFromOrigin =>
        _distanceCache ??= Math.Sqrt(X * X + Y * Y);
}

// Fixed: exclude cache from equality and reset it in a custom copy constructor.
public sealed record Point(double X, double Y)
{
    private double? _distanceCache;

    public double DistanceFromOrigin =>
        _distanceCache ??= Math.Sqrt(X * X + Y * Y);

    public bool Equals(Point? other) =>
        other is not null && X.Equals(other.X) && Y.Equals(other.Y);

    public override int GetHashCode() => HashCode.Combine(X, Y);

    // Custom copy constructor: copy X and Y, leave _distanceCache as null.
    private Point(Point other) => (X, Y) = other;
}
