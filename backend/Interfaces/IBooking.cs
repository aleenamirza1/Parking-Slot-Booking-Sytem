using System.Collections.Generic;
using System.Threading.Tasks;
using CrudApp.DTOs;

namespace CrudApp.Interfaces
{
    public interface IBooking
    {
        Task<BookingDto> CreateBookingAsync(int userId, CreateBookingDto dto);
        Task<BookingDto?> GetBookingByIdAsync(int id);
        Task<List<BookingDto>> GetUserBookingsAsync(int userId);
        Task<List<BookingDto>> GetAllBookingsAsync();
        Task<BookingDto> UpdateBookingStatusAsync(int id, UpdateBookingStatusDto dto);
        Task<bool> CancelBookingAsync(int id);
        Task<string> GenerateQRCodeAsync(int bookingId);
        Task CheckAndUpdateExpiredBookingsAsync();
    }
}