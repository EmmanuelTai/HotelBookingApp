using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace HotelBookingApp.DTOs
{
    public class CreateUserDto
    {
        public required string Name { get; set; }
        public required string PhoneNo { get; set; }
        public required string Email { get; set; }
    }
}
