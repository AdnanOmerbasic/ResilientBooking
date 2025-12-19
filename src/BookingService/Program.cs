using BookingService.Client;
using BookingService.Contracts;
using BookingService.Models;
using BookingService.Services;
using Polly;
using Polly.CircuitBreaker;
using Polly.Fallback;
using Polly.RateLimiting;
using Polly.Retry;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IBookingService, BookingService.Services.BookingService>();

builder.Services.AddHttpClient<IAvailabilityClient, AvailabilityClient>(b =>
{
    b.BaseAddress = new Uri("http://availability-service:80");
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseHttpsRedirection();

ResiliencePipeline<bool> pipeline = new ResiliencePipelineBuilder<bool>()
    .AddRateLimiter(new RateLimiterStrategyOptions
    {
        DefaultRateLimiterOptions = new System.Threading.RateLimiting.ConcurrencyLimiterOptions
        {
            PermitLimit = 1,
            QueueLimit = 0,
        },
        OnRejected = args =>
        {
            Console.WriteLine("Concurrency limiter: rejected, too many requests");
            return default;
        }
    })
    .AddFallback(new FallbackStrategyOptions<bool>
    {
        ShouldHandle = new PredicateBuilder<bool>().Handle<Exception>(),
        FallbackAction = args =>
        {
            Console.WriteLine("Fallback: Availability failed, booking status will be requested");
            return Outcome.FromResultAsValueTask(false);
        }
    })
    .AddCircuitBreaker(new CircuitBreakerStrategyOptions<bool>
    {
        ShouldHandle = new PredicateBuilder<bool>().Handle<Exception>(),
        FailureRatio = 0.5,
        MinimumThroughput = 2,
        SamplingDuration = TimeSpan.FromSeconds(10),
        BreakDuration = TimeSpan.FromSeconds(10),
        OnOpened = args => { Console.WriteLine("CB: OPEN"); return default; },
        OnClosed = args => { Console.WriteLine("CB: closed"); return default; },
        OnHalfOpened = args => { Console.WriteLine("CB: half opened"); return default; }
    })
    .AddRetry(new RetryStrategyOptions<bool>
    {
        MaxRetryAttempts = 2,
        Delay = TimeSpan.FromMilliseconds(200),
        BackoffType = DelayBackoffType.Constant,
        ShouldHandle = new PredicateBuilder<bool>().Handle<Exception>(),
        OnRetry = args =>
        {
            Console.WriteLine($"Retry: Attempts #{args.AttemptNumber + 1} | Exception: {args.Outcome.Exception?.GetType().Name}");
            return default;
        }
    })
    .AddTimeout(TimeSpan.FromSeconds(2))
    .Build();


// For better overview over logs
int REQUEST_ID = 1;

async Task<IResult> CreateBooking(
    CreateBookingRequest req,
    IBookingService service,
    IAvailabilityClient availability,
    ResiliencePipeline<bool> pipeline,
    bool isActive,
    CancellationToken ct
    )
{
    var id = REQUEST_ID++;
    Console.WriteLine("---START----");
    Console.WriteLine(isActive ? $"Resilience: ON" : "Resilience: off");
    Console.WriteLine($"Request Id: {id}");

    var status = BookingStatus.REQUESTED;

    var checkReq = new CheckAvailabilityRequest
    {
        Guests = req.Guests,
        StartDate = req.StartDate,
        EndDate = req.EndDate,
        ListingId = req.ListingId,
    };

    try
    {
        bool available = isActive
            ? await pipeline.ExecuteAsync(
                async ct2 => await availability.CheckAvailabilityAsync(checkReq, ct2), ct)
            :
             await availability.CheckAvailabilityAsync(checkReq, ct);

        status = available ? BookingStatus.ACCEPTED : BookingStatus.REQUESTED;

        Console.WriteLine($"Outcome: Success {available}, {status}");
    }
    catch ( Exception ex )
    {
        Console.WriteLine($"Outcome: Error {ex.GetType().Name}, {status}");
    }

    var booking = new Booking
    {
        Guests = req.Guests,
        StartDate = req.StartDate,
        EndDate = req.EndDate,
        ListingId = req.ListingId,
        CustomerId = req.CustomerId,
        Status = status,
    };

    var createdBooking = service.CreateBooking(booking);

    Console.WriteLine("---END----");

    return Results.Created($"/bookings/{createdBooking.Id}", createdBooking);
}


app.MapPost("/bookings/resilient", 
    (CreateBookingRequest req,
    IBookingService service,
    IAvailabilityClient availability,
    CancellationToken ct) =>
{
    return CreateBooking(req, service, availability, pipeline, isActive: true, ct);
})
.WithName("ResilientCreateBooking")
.WithOpenApi();

app.MapPost("/bookings/not-resilient",
    (CreateBookingRequest req,
    IBookingService service,
    IAvailabilityClient availability,
    CancellationToken ct) =>
    {
        return CreateBooking(req, service, availability, pipeline, isActive: false, ct);
    })
.WithName("NotResilientCreateBooking")
.WithOpenApi();


app.MapGet("/bookings", (IBookingService service) =>
{
    var bookings = service.GetAllBookings();

    return Results.Ok(bookings);
})
.WithName("GetAllBookings")
.WithOpenApi();


app.Run();

