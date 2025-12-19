using AvailabilityService.Contracts;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();


app.MapPost("/availability/check", async ([FromBody] CheckAvailabilityRequest req, CancellationToken ct) =>
{

    // Simulates different kinds of failures based on randomize value
    var coinflip = Random.Shared.NextDouble();

    if (coinflip < 0.2)
    {
        Console.WriteLine("Service delayed / slowed");
        await Task.Delay(5000, ct);
    }

    else if(coinflip < 0.5)
    {
        Console.WriteLine("Service unavailable");
        return Results.Problem(detail: "Service failed", statusCode: 500);
    }


    
    var res = new CheckAvailabilityResponse
    {
        IsAvailable = true
    };

    Console.WriteLine("Success");
    return Results.Ok(res);
})
.WithName("CheckAvailability")
.WithOpenApi();

app.Run();

