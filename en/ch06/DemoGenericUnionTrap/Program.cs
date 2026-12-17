// Compare direct T and success wrappers, including the risk of overlapping cases.

// Direct T is reasonable when the success data type does not overlap with Error.
DirectResult<Order> directOrder = new Order("ORD-001", false);
Console.WriteLine(DescribeDirect(directOrder));


// Overlapping cases: if T is Error, conversion is ambiguous (CS0457):
// DirectResult<Error> r1 = new Error("Invalid ID");

// If T is object, matching T in a generic method compiles cleanly
// but misclassifies Error as success at runtime:
DirectResult<object> overlappingResult = new Error("Invalid ID");
Console.WriteLine($"Anti-pattern: {DescribeDirect(overlappingResult)}");
// Output: Anti-pattern: Success: Error { Message = Invalid ID }

// A dedicated Success<T> keeps the case types distinct.
WrappedResult<object> safeError = new Error("Invalid ID");
WrappedResult<object> safeSuccess = new Success<object>("ORD-001");
Console.WriteLine($"Fixed (error):   {DescribeWrapped(safeError)}");
Console.WriteLine($"Fixed (success): {DescribeWrapped(safeSuccess)}");

// Following Chapter 3, simplify an order to its ID and submission status.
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
            Console.WriteLine("Submitted: " + submitted.Id);
            break;
        case Error error:
            Console.WriteLine("Submission failed: " + error.Message);
            break;
        case null:
            Console.WriteLine("Empty result.");
            break;
    }
}

WrappedResult<Error> errorData =
    new Success<Error>(new Error("Stored data"));
WrappedResult<Error> failure = new Error("Invalid ID");
Console.WriteLine(DescribeWrapped(errorData));
Console.WriteLine(DescribeWrapped(failure));

// Keep full line validation in real code; this demo shows the state check and result type.
static WrappedResult<Order> Submit(Order order)
{
    ArgumentNullException.ThrowIfNull(order);
    if (order.IsSubmitted)
        return new Error("Only draft orders can be submitted.");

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

// Direct T is reasonable when the success data type does not overlap with Error.
public union DirectResult<T>(T, Error);

// A dedicated Success<T> keeps the case types distinct.
public union WrappedResult<T>(Success<T>, Error);
