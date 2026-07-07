namespace HotelBooking.Models
{
    public class Booking
    {
        public int Id {get;set;}
        public DateTime CheckInDate {get;set;}
        public DateTime CheckOutDate {get;set;}
        public string GuestName {get;set;}

        public Room Room {get;set;}
        public int RoomId {get;set;}
        
        public string UserId {get;set;}
        public ApplicationUser User {get;set;}

        public decimal TotalPrice {get;set;}
        public BookingStatus BookingStatus {get;set;} = BookingStatus.Pending;

    }
}