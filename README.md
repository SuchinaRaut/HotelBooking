# 🏨 Hotel Booking System

A full-stack Hotel Booking web application built with ASP.NET Core MVC and PostgreSQL.

## Features
- Browse available hotel rooms
- User registration and login (ASP.NET Identity)
- Book rooms with check-in/check-out dates
- View and cancel bookings
- Admin CRUD for room management

## Tech Stack
- C# / .NET 10
- ASP.NET Core MVC
- Entity Framework Core
- PostgreSQL
- ASP.NET Identity (authentication)
- Bootstrap 5 (UI)
- Razor Views

## Project Structure
HotelBooking/
├── Controllers/
│   ├── AuthController.cs
│   ├── BookingsController.cs
│   ├── HomeController.cs
│   └── RoomsController.cs
├── Models/
│   ├── Room.cs
│   ├── Booking.cs
│   ├── ApplicationUser.cs
│   ├── BookingStatus.cs
│   ├── RoomType.cs
│   └── ViewModels/
│       ├── LoginViewModel.cs
│       └── RegisterViewModel.cs
├── Views/
│   ├── Auth/
│   ├── Bookings/
│   ├── Rooms/
│   └── Shared/
├── Data/
│   └── AppDbContext.cs
└── Program.cs
## How to Run

### Prerequisites
- .NET 10 SDK
- PostgreSQL

### Setup
```bash
git clone https://github.com/SuchinaRaut/HotelBooking.git
cd HotelBooking
```

Create `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=hoteldb;Username=youruser;Password=yourpassword"
  }
}
```

Run migrations:
```bash
dotnet ef database update
```

Run the app:
```bash
dotnet run
```

Open `http://localhost:5000` in your browser.

## Resume Description
> Built a full-stack Hotel Booking System using ASP.NET Core MVC, Entity Framework Core, PostgreSQL, and ASP.NET Identity with room management, user authentication, and booking functionality.