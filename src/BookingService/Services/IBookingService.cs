using BookingService.Models;

namespace BookingService.Services
{
    public interface IBookingService
    {
        List<Booking> GetAllBookings();
        Booking CreateBooking(Booking booking);
    }
}
