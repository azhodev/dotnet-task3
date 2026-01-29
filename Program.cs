using System.Numerics;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

const string RouteSuffix = "azho_dev_gmail_com";

app.MapGet("/", () => "Hello World!");
app.MapGet($"/{RouteSuffix}", (string? x, string? y)  =>
{
    if (!TryParseNaturalBigInt(x, out var a) || !TryParseNaturalBigInt(y, out var b))
        return Results.Text("NaN", "text/plain");

    // НОК(a,b) = a / gcd(a,b) * b
    var gcd = BigInteger.GreatestCommonDivisor(a, b);
    var lcm = (a / gcd) * b;

    return Results.Text(lcm.ToString(), "text/plain");
});


app.Run();

static bool TryParseNaturalBigInt(string? s, out BigInteger value)
{
    value = default;
    if (string.IsNullOrEmpty(s))
        return false;

    // строго: только ASCII-цифры
    foreach (var ch in s)
        if (ch < '0' || ch > '9')
            return false;

    // "0" и "0000" не натуральные
    if (s.TrimStart('0').Length == 0)
        return false;

    value = BigInteger.Parse(s);
    return true;
}


public partial class Program { }
