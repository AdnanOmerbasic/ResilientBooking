using BookingService.Contracts;

namespace BookingService.Client
{
    public interface IAvailabilityClient
    {
        Task<bool> CheckAvailabilityAsync(CheckAvailabilityRequest req, CancellationToken ct);
    }
}
