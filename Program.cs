using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new() { Title = "Calculator API", Version = "v1", Description = "A robust API for performing basic and advanced calculator operations." });
});

var app = builder.Build();

// Configure Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Root check endpoint
app.MapGet("/", () => "Calculator API is running. Visit /swagger to explore endpoints.")
   .WithName("RootCheck")
   .WithOpenApi();

// --- GET Endpoints ---

app.MapGet("/api/calculator/add", (double a, double b) => Results.Ok(new CalculatorResult("add", a, b, a + b)))
   .WithName("Add")
   .WithOpenApi();

app.MapGet("/api/calculator/subtract", (double a, double b) => Results.Ok(new CalculatorResult("subtract", a, b, a - b)))
   .WithName("Subtract")
   .WithOpenApi();

app.MapGet("/api/calculator/multiply", (double a, double b) => Results.Ok(new CalculatorResult("multiply", a, b, a * b)))
   .WithName("Multiply")
   .WithOpenApi();

app.MapGet("/api/calculator/divide", (double a, double b) =>
{
    if (b == 0)
    {
        return Results.BadRequest(new { error = "Division by zero is not allowed." });
    }
    return Results.Ok(new CalculatorResult("divide", a, b, a / b));
})
.WithName("Divide")
.WithOpenApi();

app.MapGet("/api/calculator/modulo", (double a, double b) =>
{
    if (b == 0)
    {
        return Results.BadRequest(new { error = "Modulo by zero is not allowed." });
    }
    return Results.Ok(new CalculatorResult("modulo", a, b, a % b));
})
.WithName("Modulo")
.WithOpenApi();

app.MapGet("/api/calculator/power", (double a, double b) => Results.Ok(new CalculatorResult("power", a, b, Math.Pow(a, b))))
   .WithName("Power")
   .WithOpenApi();

app.MapGet("/api/calculator/sqrt", (double a) =>
{
    if (a < 0)
    {
        return Results.BadRequest(new { error = "Square root of a negative number is not defined in real numbers." });
    }
    return Results.Ok(new CalculatorResult("sqrt", a, null, Math.Sqrt(a)));
})
.WithName("SquareRoot")
.WithOpenApi();


// --- POST Endpoint (Unified) ---

app.MapPost("/api/calculator/calculate", ([FromBody] CalculationRequest request) =>
{
    if (request == null)
    {
        return Results.BadRequest(new { error = "Invalid request payload." });
    }

    double a = request.A;
    double? b = request.B;

    switch (request.Operation.ToLower())
    {
        case "add":
            if (b == null) return Results.BadRequest(new { error = "Operation 'add' requires both 'a' and 'b' parameters." });
            return Results.Ok(new CalculatorResult("add", a, b.Value, a + b.Value));
            
        case "subtract":
            if (b == null) return Results.BadRequest(new { error = "Operation 'subtract' requires both 'a' and 'b' parameters." });
            return Results.Ok(new CalculatorResult("subtract", a, b.Value, a - b.Value));
            
        case "multiply":
            if (b == null) return Results.BadRequest(new { error = "Operation 'multiply' requires both 'a' and 'b' parameters." });
            return Results.Ok(new CalculatorResult("multiply", a, b.Value, a * b.Value));
            
        case "divide":
            if (b == null) return Results.BadRequest(new { error = "Operation 'divide' requires both 'a' and 'b' parameters." });
            if (b.Value == 0) return Results.BadRequest(new { error = "Division by zero is not allowed." });
            return Results.Ok(new CalculatorResult("divide", a, b.Value, a / b.Value));
            
        case "modulo":
            if (b == null) return Results.BadRequest(new { error = "Operation 'modulo' requires both 'a' and 'b' parameters." });
            if (b.Value == 0) return Results.BadRequest(new { error = "Modulo by zero is not allowed." });
            return Results.Ok(new CalculatorResult("modulo", a, b.Value, a % b.Value));
            
        case "power":
            if (b == null) return Results.BadRequest(new { error = "Operation 'power' requires both 'a' and 'b' parameters." });
            return Results.Ok(new CalculatorResult("power", a, b.Value, Math.Pow(a, b.Value)));
            
        case "sqrt":
            if (a < 0) return Results.BadRequest(new { error = "Square root of a negative number is not defined in real numbers." });
            return Results.Ok(new CalculatorResult("sqrt", a, null, Math.Sqrt(a)));
            
        default:
            return Results.BadRequest(new { error = $"Unsupported operation '{request.Operation}'. Supported operations are: add, subtract, multiply, divide, modulo, power, sqrt." });
    }
})
.WithName("Calculate")
.WithOpenApi();

app.Run();

// Data models
public record CalculationRequest(string Operation, double A, double? B = null);
public record CalculatorResult(string Operation, double A, double? B, double Result);
