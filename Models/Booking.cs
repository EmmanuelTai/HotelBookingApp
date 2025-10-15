using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelBookingApp.Models
{
    public class Booking
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid HotelId { get; set; }

        public DateTime BookingDate { get; set; }
        public DateTime ExpectedExit {  get; set; }



        //Navigation Properties
        public User User { get; set; }  
        public Hotel Hotel { get; set; }
        
    
    }
}
