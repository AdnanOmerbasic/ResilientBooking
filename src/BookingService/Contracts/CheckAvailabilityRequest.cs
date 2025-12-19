namespace BookingService.Contracts
{
    public class CheckAvailabilityRequest
    {
        public int Guests { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public int ListingId { get; set; }
    }
}
