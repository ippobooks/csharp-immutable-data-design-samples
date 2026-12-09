// Demonstrates the bare type parameter T trap in generic unions and the wrapper-type fix.

// Anti-pattern: if T is Error, implicit conversion is ambiguous (CS0457):
// UnsafeResult<Error> r1 = new Error("Invalid ID");

// If T is object, matching T in a generic method compiles cleanly
// but misclassifies Error as success at runtime:
UnsafeResult<object> unsafeResult = new Error("Invalid ID");
Console.WriteLine($"Anti-pattern: {DescribeUnsafe(unsafeResult)}");
// Output: Anti-pattern: Success: Error { Message = Invalid ID }

// Correct: wrap the success case in Success<T> so all case types stay distinct.
SafeResult<object> safeError = new Error("Invalid ID");
SafeResult<object> safeSuccess = new Success<object>("ORD-001");
Console.WriteLine($"Fixed (error):   {DescribeSafe(safeError)}");
Console.WriteLine($"Fixed (success): {DescribeSafe(safeSuccess)}");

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

// ✗ Anti-pattern: bare type parameter T as a union case
public union UnsafeResult<T>(T, Error);

// ✓ Correct: wrap the success case to prevent type overlap
public union SafeResult<T>(Success<T>, Error);
