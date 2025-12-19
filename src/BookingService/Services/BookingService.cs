using BookingService.Models;

namespace BookingService.Services
{
    public class BookingService : IBookingService
    {
        private readonly List<Booking> _bookings = [];
        private int _incrementId = 1;

        public BookingService()
        {
            _bookings.Add(new Booking(_incrementId++, 2, DateOnly.FromDateTime(DateTime.UtcNow), DateOnly.FromDateTime(DateTime.UtcNow.AddDays(14)), 1, 1, 0));
            _bookings.Add(new Booking(_incrementId++, 3, DateOnly.FromDateTime(DateTime.UtcNow), DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7)), 2, 2, 0));
            _bookings.Add(new Booking(_incrementId++, 0, DateOnly.FromDateTime(DateTime.UtcNow), DateOnly.FromDateTime(DateTime.UtcNow.AddDays(10)), 3, 3, 0));
            _bookings.Add(new Booking(_incrementId++, 2, DateOnly.FromDateTime(DateTime.UtcNow.AddDays(15)), DateOnly.FromDateTime(DateTime.UtcNow.AddDays(45)), 1, 4, 0));
            _bookings.Add(new Booking(_incrementId++, 2, DateOnly.FromDateTime(DateTime.UtcNow.AddDays(10)), DateOnly.FromDateTime(DateTime.UtcNow.AddDays(40)), 2, 5, 0));

        }

        public Booking CreateBooking(Booking booking)
        {
            booking.Id = _incrementId++;
            _bookings.Add(booking);
            return booking;
        }

        public List<Booking> GetAllBookings()
        {
            return [.. _bookings];
        }
    }
}
