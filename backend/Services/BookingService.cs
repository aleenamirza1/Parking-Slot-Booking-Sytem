using System.Text;
using Microsoft.EntityFrameworkCore;
using QRCoder;
using CrudApp.Data;
using CrudApp.DTOs;
using CrudApp.Interfaces;
using CrudApp.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

namespace CrudApp.Services
{
    public class BookingService : IBooking
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public BookingService(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public async Task<BookingDto> CreateBookingAsync(int userId, CreateBookingDto dto)
        {
            var startUtc = dto.StartTime.ToUniversalTime();
            var endUtc = dto.EndTime.ToUniversalTime();

            var slot = await _context.ParkingSlots.FindAsync(dto.SlotId);
            if (slot == null)
                throw new Exception("Parking slot not found");

            var existingBooking = await _context.Bookings
                .FirstOrDefaultAsync(b => b.SlotId == dto.SlotId &&
                    b.Status == "Active" &&
                    b.StartTime < endUtc &&
                    b.EndTime > startUtc);

            if (existingBooking != null)
                throw new Exception("Slot is not available for the selected time period");

            var hours = (endUtc - startUtc).TotalHours;
            var totalAmount = (decimal)hours * slot.PricePerHour;

            var booking = new Booking
            {
                BookingNumber = GenerateBookingNumber(),
                UserId = userId,
                SlotId = dto.SlotId,
                StartTime = startUtc,
                EndTime = endUtc,
                TotalAmount = totalAmount,
                Status = "Active"
            };

            await _context.Bookings.AddAsync(booking);
            await _context.SaveChangesAsync();

            var qrCode = await GenerateQRCodeAsync(booking.Id);
            booking.QRCode = qrCode;
            await _context.SaveChangesAsync();

            return await MapToBookingDto(booking);
        }
        public async Task<BookingDto?> GetBookingByIdAsync(int id)
        {
            var booking = await _context.Bookings
                .Include(b => b.User)
                .Include(b => b.ParkingSlot)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null) return null;
            return await MapToBookingDto(booking);
        }

        public async Task<List<BookingDto>> GetUserBookingsAsync(int userId)
        {
            var bookings = await _context.Bookings
                .Include(b => b.User)
                .Include(b => b.ParkingSlot)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.StartTime)
                .ToListAsync();

            return bookings.Select(b => MapToBookingDto(b).Result).ToList();
        }

        public async Task<List<BookingDto>> GetAllBookingsAsync()
        {
            var bookings = await _context.Bookings
                .Include(b => b.User)
                .Include(b => b.ParkingSlot)
                .OrderByDescending(b => b.StartTime)
                .ToListAsync();

            return bookings.Select(b => MapToBookingDto(b).Result).ToList();
        }

        public async Task<BookingDto> UpdateBookingStatusAsync(int id, UpdateBookingStatusDto dto)
        {
            var booking = await _context.Bookings
                .Include(b => b.ParkingSlot)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null)
                throw new Exception("Booking not found");

            booking.Status = dto.Status;
            booking.UpdatedOn = DateTime.Now;

            if (dto.Status == "Completed")
            {
                booking.ExitTime = DateTime.Now;
            }
            else if (dto.Status == "Active" && booking.EntryTime == null)
            {
                booking.EntryTime = DateTime.Now;
            }

            await _context.SaveChangesAsync();
            return await MapToBookingDto(booking);
        }

        public async Task<bool> CancelBookingAsync(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null)
                return false;

            booking.Status = "Cancelled";
            booking.UpdatedOn = DateTime.Now;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<string> GenerateQRCodeAsync(int bookingId)
        {
            var booking = await _context.Bookings
                .Include(b => b.User)
                .Include(b => b.ParkingSlot)
                .FirstOrDefaultAsync(b => b.Id == bookingId);

            if (booking == null)
                throw new Exception("Booking not found");

            var qrData = $@"
                Booking Number: {booking.BookingNumber}
                User: {booking.User?.Name}
                Vehicle: {booking.User?.VehicleNumber}
                Slot: {booking.ParkingSlot?.SlotNumber}
                Start Time: {booking.StartTime}
                End Time: {booking.EndTime}
                Total Amount: {booking.TotalAmount:C}
            ";

            using var qrGenerator = new QRCodeGenerator();
            using var qrCodeData = qrGenerator.CreateQrCode(qrData, QRCodeGenerator.ECCLevel.Q);
            using var qrCode = new PngByteQRCode(qrCodeData);
            var qrCodeBytes = qrCode.GetGraphic(20);

            var qrCodeBase64 = Convert.ToBase64String(qrCodeBytes);
            return qrCodeBase64;
        }

        public async Task CheckAndUpdateExpiredBookingsAsync()
        {
            var nowUtc = DateTime.UtcNow;

            var expiredBookings = await _context.Bookings
                .Where(b => b.Status == "Active" && b.EndTime <= nowUtc)
                .ToListAsync();

            foreach (var booking in expiredBookings)
            {
                booking.Status = "Expired";
                booking.UpdatedOn = nowUtc;
            }

            await _context.SaveChangesAsync();
        }

        private string GenerateBookingNumber()
        {
            return $"BK-{DateTime.Now:yyyyMMddHHmmss}-{new Random().Next(1000, 9999)}";
        }

        private async Task<BookingDto> MapToBookingDto(Booking booking)
        {
            var user = await _context.Users.FindAsync(booking.UserId);
            var slot = await _context.ParkingSlots.FindAsync(booking.SlotId);

            return new BookingDto
            {
                Id = booking.Id,
                BookingNumber = booking.BookingNumber,
                UserId = booking.UserId,
                UserName = user?.Name ?? string.Empty,
                SlotId = booking.SlotId,
                SlotNumber = slot?.SlotNumber ?? string.Empty,
                StartTime = booking.StartTime,
                EndTime = booking.EndTime,
                TotalAmount = booking.TotalAmount,
                Status = booking.Status,
                QRCode = booking.QRCode,
                EntryTime = booking.EntryTime,
                ExitTime = booking.ExitTime
            };
        }
    }
}