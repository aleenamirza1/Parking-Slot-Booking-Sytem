using Microsoft.EntityFrameworkCore;
using CrudApp.Data;
using CrudApp.DTOs;
using CrudApp.Interfaces;
using CrudApp.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using System.Linq;

namespace CrudApp.Services
{
    public class ParkingSlotService : IParkingSlot
    {
        private readonly ApplicationDbContext _context;

        public ParkingSlotService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<ParkingSlotDto>> GetAvailableSlotsAsync(DateTime startTime, DateTime endTime)
        {
            var startUtc = startTime.ToUniversalTime();
            var endUtc = endTime.ToUniversalTime();

            var bookedSlotIds = await _context.Bookings
                .Where(b => b.Status == "Active" &&
                       b.StartTime < endUtc &&
                       b.EndTime > startUtc)
                .Select(b => b.SlotId)
                .Distinct()
                .ToListAsync();

            var availableSlots = await _context.ParkingSlots
                .Where(s => s.IsAvailable && !bookedSlotIds.Contains(s.Id))
                .Select(s => new ParkingSlotDto
                {
                    Id = s.Id,
                    SlotNumber = s.SlotNumber,
                    Location = s.Location,
                    SlotType = s.SlotType,
                    IsAvailable = s.IsAvailable,
                    PricePerHour = s.PricePerHour
                })
                .ToListAsync();

            return availableSlots;
        }

        public async Task<ParkingSlotDto> CreateSlotAsync(CreateParkingSlotDto dto)
        {
            var existingSlot = await _context.ParkingSlots
                .FirstOrDefaultAsync(s => s.SlotNumber == dto.SlotNumber);

            if (existingSlot != null)
                throw new Exception("Slot number already exists");

            var slot = new ParkingSlot
            {
                SlotNumber = dto.SlotNumber,
                Location = dto.Location,
                SlotType = dto.SlotType,
                PricePerHour = dto.PricePerHour,
                IsAvailable = true
            };

            await _context.ParkingSlots.AddAsync(slot);
            await _context.SaveChangesAsync();

            return new ParkingSlotDto
            {
                Id = slot.Id,
                SlotNumber = slot.SlotNumber,
                Location = slot.Location,
                SlotType = slot.SlotType,
                IsAvailable = slot.IsAvailable,
                PricePerHour = slot.PricePerHour
            };
        }

        public async Task<List<ParkingSlotDto>> GetAllSlotsAsync()
        {
            var slots = await _context.ParkingSlots.ToListAsync();
            return slots.Select(s => new ParkingSlotDto
            {
                Id = s.Id,
                SlotNumber = s.SlotNumber,
                Location = s.Location,
                SlotType = s.SlotType,
                IsAvailable = s.IsAvailable,
                PricePerHour = s.PricePerHour
            }).ToList();
        }

        public async Task<ParkingSlotDto?> GetSlotByIdAsync(int id)
        {
            var slot = await _context.ParkingSlots.FindAsync(id);
            if (slot == null) return null;

            return new ParkingSlotDto
            {
                Id = slot.Id,
                SlotNumber = slot.SlotNumber,
                Location = slot.Location,
                SlotType = slot.SlotType,
                IsAvailable = slot.IsAvailable,
                PricePerHour = slot.PricePerHour
            };
        }

        public async Task<ParkingSlotDto> UpdateSlotAsync(int id, UpdateParkingSlotDto dto)
        {
            var slot = await _context.ParkingSlots.FindAsync(id);
            if (slot == null)
                throw new Exception("Slot not found");

            slot.SlotNumber = dto.SlotNumber;
            slot.Location = dto.Location;
            slot.SlotType = dto.SlotType;
            slot.PricePerHour = dto.PricePerHour;
            slot.IsAvailable = dto.IsAvailable;
            slot.UpdatedOn = DateTime.Now;

            await _context.SaveChangesAsync();

            return new ParkingSlotDto
            {
                Id = slot.Id,
                SlotNumber = slot.SlotNumber,
                Location = slot.Location,
                SlotType = slot.SlotType,
                IsAvailable = slot.IsAvailable,
                PricePerHour = slot.PricePerHour
            };
        }

        public async Task<bool> DeleteSlotAsync(int id)
        {
            var slot = await _context.ParkingSlots.FindAsync(id);
            if (slot == null)
                return false;

            _context.ParkingSlots.Remove(slot);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}