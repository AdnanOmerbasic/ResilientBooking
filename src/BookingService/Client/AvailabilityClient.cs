using BookingService.Contracts;

namespace BookingService.Client
{
    public class AvailabilityClient(HttpClient http) : IAvailabilityClient
    {
        private readonly HttpClient _httpClient = http;

        public async Task<bool> CheckAvailabilityAsync(CheckAvailabilityRequest req, CancellationToken ct)
        {
            var res = await _httpClient.PostAsJsonAsync("/availability/check", req, ct);
            res.EnsureSuccessStatusCode();
            var body = await res.Content.ReadFromJsonAsync<CheckAvailabilityResponse>(ct);

            return body?.IsAvailable ?? false;
        }
    }
}