namespace AvailabilityService.Contracts
{
    public class CheckAvailabilityRequest
    {
        public int ListingId { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public int Guests { get; set; }
    }
}
