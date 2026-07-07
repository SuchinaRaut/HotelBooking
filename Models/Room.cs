namespace HotelBooking.Models
{
    public class Room
    {
        public int Id {get;set;}
        public string RoomNum {get;set;}
        public RoomType Type{get;set;}
        public decimal PricePerNight {get;set;}
        public string Description {get;set;}

        public bool Availability {get;set;} = true;
        public List<Booking> Bookings {get;set;}

    }
}