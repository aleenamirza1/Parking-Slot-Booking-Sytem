using System;

namespace CrudApp.DTOs
{
    public class CreateBookingDto
    {
        public int SlotId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
    }
   
}