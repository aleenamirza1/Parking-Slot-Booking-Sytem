# 🅿️ Parking Slot Booking System

A full-stack **Parking Slot Booking Web Application** built with **Angular 17** and **ASP.NET Core Web API (.NET 8)**. Users can check real-time slot availability, book a parking spot, and receive a **QR code ticket** instantly — while admins manage the entire parking facility from a dedicated panel.

---

## 🚀 Live Demo
> Coming soon

---

## 📸 Screenshots

> Add your screenshots in a `/screenshots` folder and update the paths below

| Dashboard | Slot Availability |
|-----------|------------------|
| ![Dashboard](screenshots/dashboard.png) | ![Slots](screenshots/slots.png) |

| QR Code Ticket | Booking History |
|----------------|----------------|
| ![QR](screenshots/qr.png) | ![History](screenshots/history.png) |

| Admin Panel |  |
|-------------|--|
| ![Admin](screenshots/admin.png) | |

---

## ✨ Features

- 🟢 **Real-Time Slot Availability** — Live view of available, occupied & reserved parking slots
- 🎫 **QR Code Generation** — Each booking generates a unique QR code ticket for entry/exit
- 📋 **Booking History** — Users can view all their past and upcoming bookings
- 🛠️ **Admin Panel** — Admins can manage slots, view all bookings & monitor parking status
- 🔐 **JWT Authentication** — Secure login & registration with token-based auth

---

## 🛠️ Tech Stack

### Frontend
| Technology | Version |
|------------|---------|
| Angular | 17 |
| TypeScript | 5.x |
| Angular Material | Latest |
| QR Code Library (`angularx-qrcode`) | Latest |

### Backend
| Technology | Version |
|------------|---------|
| ASP.NET Core Web API | .NET 8 |
| Entity Framework Core | 8.x |
| SQL Server | Latest |
| JWT Bearer Authentication | Latest |
| QRCoder (NuGet) | Latest |

---

## 📁 Project Structure

```
ParkingSlotBookingSystem/
├── frontend/                  # Angular 17 application
│   ├── src/
│   │   ├── app/
│   │   │   ├── components/
│   │   │   │   ├── dashboard/
│   │   │   │   ├── slot-view/
│   │   │   │   ├── booking/
│   │   │   │   ├── qr-ticket/
│   │   │   │   ├── booking-history/
│   │   │   │   └── admin/
│   │   │   ├── services/
│   │   │   ├── models/
│   │   │   └── guards/
│   └── package.json
│
└── backend/                   # ASP.NET Core Web API
    ├── Controllers/
    │   ├── AuthController.cs
    │   ├── SlotController.cs
    │   ├── BookingController.cs
    │   └── AdminController.cs
    ├── Data/
    ├── DTOs/
    ├── Models/
    │   ├── ParkingSlot.cs
    │   ├── Booking.cs
    │   └── User.cs
    ├── Services/
    │   └── QRCodeService.cs
    └── appsettings.json
```

---

## ⚙️ Getting Started

### Prerequisites
- Node.js v18+
- Angular CLI 17
- .NET 8 SDK
- SQL Server

---

### 🔧 Backend Setup

```bash
cd backend

# Restore packages
dotnet restore

# Update appsettings.json with your connection string
# "ConnectionStrings": { "DefaultConnection": "your-sql-server-connection" }

# Run migrations
dotnet ef database update

# Start the API
dotnet run
```

> API runs on `https://localhost:5001`

---

### 🎨 Frontend Setup

```bash
cd frontend

# Install dependencies
npm install

# Start the dev server
ng serve
```

> App runs on `http://localhost:4200`

---

## 🔑 Environment Variables

In `backend/appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "your-sql-server-string"
  },
  "JWT": {
    "Key": "your-secret-key",
    "Issuer": "your-issuer",
    "Audience": "your-audience"
  }
}
```

---

## 📡 API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/auth/register` | Register new user |
| POST | `/api/auth/login` | Login & get token |
| GET | `/api/slots` | Get all parking slots |
| GET | `/api/slots/available` | Get available slots only |
| POST | `/api/bookings` | Create a new booking |
| GET | `/api/bookings/{id}/qr` | Generate QR code for booking |
| GET | `/api/bookings/history` | Get user booking history |
| PUT | `/api/bookings/{id}/cancel` | Cancel a booking |
| GET | `/api/admin/bookings` | Get all bookings (Admin) |
| PUT | `/api/admin/slots/{id}` | Update slot status (Admin) |

---

## 🎫 How QR Code Booking Works

```
User Selects Available Slot
        ↓
Confirms Booking Details
        ↓
Booking Created in System
        ↓
QR Code Generated Instantly 🎫
        ↓
User Presents QR at Entry
        ↓
Slot Marked as Occupied 🔴
        ↓
User Exits → Slot Released 🟢
```

---

## 🟢 Slot Status Guide

| Status | Color | Meaning |
|--------|-------|---------|
| Available | 🟢 Green | Slot is free to book |
| Reserved | 🟡 Yellow | Slot is booked but not yet occupied |
| Occupied | 🔴 Red | Slot is currently in use |

---

## 👩‍💻 Author

**Aleena Mirza**
- GitHub: [@aleenamirza1](https://github.com/aleenamirza1)

---

## 📄 License

This project is open source and available under the [MIT License](LICENSE).

---

⭐ If you found this project helpful, please give it a star!
