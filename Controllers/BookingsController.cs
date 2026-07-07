using HotelBooking.Data;
using HotelBooking.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.Controllers;
[Authorize]
    public class BookingsController : Controller
    {
        private readonly AppDbContext dbContext;
        private readonly UserManager<ApplicationUser> userManager;
        public BookingsController(AppDbContext dbContext,UserManager<ApplicationUser> userManager)
        {
            this.dbContext = dbContext;
            this.userManager = userManager;
        }

        [HttpGet]
        public async Task<ActionResult> Create(int roomId)
        {
            Room room = dbContext.Rooms.Find(roomId);
            if(room == null)
            {
                return NotFound();
            }
            return View(room);
        }
        
        [HttpPost]
        public async Task<ActionResult> Create(Booking booking)
        {
            var user = await userManager.GetUserAsync(User);
            Room room = dbContext.Rooms.Find(booking.RoomId);
            decimal totalPrice = (booking.CheckOutDate - booking.CheckInDate).Days * room.PricePerNight;

            booking.UserId=user.Id;
            booking.TotalPrice = totalPrice;

            dbContext.Bookings.Add(booking);
            dbContext.SaveChanges();
            return RedirectToAction("MyBookings");
        }
        
        [HttpGet]
        public async Task<IActionResult> MyBookings()
        {
            var user = await userManager.GetUserAsync(User);

            var booking = dbContext.Bookings.Include(b=> b.Room).Where(b=>b.UserId == user.Id).ToList();
            return View(booking);

        }

        [HttpPost]
        public async Task<ActionResult> Cancel(int id)
        {
            Booking booking = dbContext.Bookings.Find(id);
            if(booking == null)
             return NotFound();
            booking.BookingStatus=BookingStatus.Cancelled;
            dbContext.SaveChanges();
            return RedirectToAction("MyBookings");

        }

    }