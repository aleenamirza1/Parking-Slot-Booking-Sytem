using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CrudApp.DTOs;
using CrudApp.Interfaces;
using System.Threading.Tasks;
using System;

namespace CrudApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ParkingSlotController : ControllerBase
    {
        private readonly IParkingSlot _slotService;

        public ParkingSlotController(IParkingSlot slotService)
        {
            _slotService = slotService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllSlots()
        {
            var slots = await _slotService.GetAllSlotsAsync();
            return Ok(slots);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetSlotById(int id)
        {
            var slot = await _slotService.GetSlotByIdAsync(id);
            if (slot == null)
                return NotFound("Slot not found");
            return Ok(slot);
        }

        [HttpGet("available")]
        public async Task<IActionResult> GetAvailableSlots([FromQuery] DateTime startTime, [FromQuery] DateTime endTime)
        {
            var slots = await _slotService.GetAvailableSlotsAsync(startTime, endTime);
            return Ok(slots);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateSlot(CreateParkingSlotDto dto)
        {
            try
            {
                var slot = await _slotService.CreateSlotAsync(dto);
                return Ok(new { message = "Slot created successfully", slot });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateSlot(int id, UpdateParkingSlotDto dto)
        {
            try
            {
                var slot = await _slotService.UpdateSlotAsync(id, dto);
                return Ok(new { message = "Slot updated successfully", slot });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteSlot(int id)
        {
            var result = await _slotService.DeleteSlotAsync(id);
            if (!result)
                return NotFound("Slot not found");
            return Ok(new { message = "Slot deleted successfully" });
        }
    }
}