using HotelBookingApp.Models;
using Microsoft.EntityFrameworkCore;


namespace HotelBookingApp.Context

{
    public class BookingContext:DbContext
    {
        public BookingContext(DbContextOptions<BookingContext> options) : base(options) { }
        private readonly DbContext _context;
        
        public BookingContext(DbContext context)
        {
            _context = context;
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Hotel> Hotels { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        
    
    }
}
