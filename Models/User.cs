using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelBookingApp.Models
{
    public class User
    {
        [Key]
        public Guid Id { get; set; }
        [Column(TypeName = ("Nvarchar (30)"))]
        public required string Name { get; set; }
        [Column(TypeName = ("Nvarchar (30)"))]
        public required string PhoneNo { get; set; }
        [Column(TypeName = ("Nvarchar (40)"))]
        public required string Email { get; set; }
    }
}
