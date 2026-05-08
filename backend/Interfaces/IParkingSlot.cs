using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using CrudApp.DTOs;

namespace CrudApp.Interfaces
{
    public interface IParkingSlot
    {
        Task<ParkingSlotDto> CreateSlotAsync(CreateParkingSlotDto dto);
        Task<List<ParkingSlotDto>> GetAllSlotsAsync();
        Task<ParkingSlotDto?> GetSlotByIdAsync(int id);
        Task<ParkingSlotDto> UpdateSlotAsync(int id, UpdateParkingSlotDto dto);
        Task<bool> DeleteSlotAsync(int id);
        Task<List<ParkingSlotDto>> GetAvailableSlotsAsync(DateTime startTime, DateTime endTime);
    }
}