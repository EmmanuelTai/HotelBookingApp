using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelBookingApp.Models
{
    public class Hotel
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Column(TypeName = ("Nvarchar(40)"))]
        public string Description { get; set; }
        public int NoOfRooms { get; set; }
        public ICollection<User> Users { get; set; }
        
    }
}
