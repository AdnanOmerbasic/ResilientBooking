using BookingService.Models;

namespace BookingService.Contracts
{
    public class CreateBookingRequest
    {
        public int Guests {  get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public int ListingId { get; set; }
        public int CustomerId { get; set; }

    }
}
