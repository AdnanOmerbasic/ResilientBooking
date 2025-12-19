namespace BookingService.Models
{
    public enum BookingStatus
    {
        ACCEPTED = 0,
        REQUESTED = 1,
        REJECTED = 2,
    }
    public class Booking
    {
        public int Id { get; set; }
        public int Guests { get; set; }
        public DateOnly StartDate {  get; set; }
        public DateOnly EndDate { get; set; }
        public BookingStatus Status { get; set; }
        public int ListingId { get; set; }
        public int CustomerId { get; set; }

        public Booking(int id, int guests, DateOnly startDate, DateOnly endDate, int listingId, int customerId, BookingStatus status) 
        {
            Id = id;
            Guests = guests;
            StartDate = startDate;
            EndDate = endDate;
            Status = status;
            ListingId = listingId;
            CustomerId = customerId;
        }

        public Booking() : this(0, 0, default, default, 0, 0, BookingStatus.ACCEPTED) {}
    }
}
