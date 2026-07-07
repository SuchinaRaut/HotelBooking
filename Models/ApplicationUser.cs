using Microsoft.AspNetCore.Identity;

namespace HotelBooking.Models
{
    public class ApplicationUser:IdentityUser
    {
        public string FullName {get;set;}
        public List<Booking> Bookings {get;set;} = [];
    }
}