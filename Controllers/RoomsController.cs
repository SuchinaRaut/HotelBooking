using HotelBooking.Data;
using HotelBooking.Models;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.Controllers;

public class RoomsController:Controller
{
    private readonly AppDbContext dbContext;
    public RoomsController(AppDbContext dbContext)
    {
        this.dbContext = dbContext;
    }
    
    [HttpGet]
    public IActionResult Index()
    {
        List<Room> room = dbContext.Rooms.ToList();
        return View(room);
    }

    [HttpGet]
    public IActionResult Details(int id)
    {
        Room room = dbContext.Rooms.Find(id);
        if (room == null)
        {
            return NotFound();
        }
        return View(room);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }
     
    [HttpPost]
    public IActionResult Create(Room room)
    {
        dbContext.Rooms.Add(room);
        dbContext.SaveChanges();
        return RedirectToAction("Index");

    }
    
    [HttpGet]
    public IActionResult Edit(int id)
    {
        Room room = dbContext.Rooms.Find(id);
        if (room == null)
        {
            return NotFound();
        }
        return View(room);

    }
    
    [HttpPost]
    public IActionResult Edit(int id,Room room)
    {
       dbContext.Rooms.Update(room);
       dbContext.SaveChanges();
       return RedirectToAction("Index");
    }
    
    [HttpGet]
    public IActionResult Delete(int id)
    {
        Room room = dbContext.Rooms.Find(id);
        if (room == null)
        {
            return NotFound();
        }
        return View(room);
    }
    
    [HttpPost]
    public IActionResult PDelete(int id)
    {
      Room room1 = dbContext.Rooms.Find(id);
      if(room1 == null)
        {
            return NotFound();
        }
        dbContext.Rooms.Remove(room1);
        dbContext.SaveChanges();
        return RedirectToAction("Index");
    }
}