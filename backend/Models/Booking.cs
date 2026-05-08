using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CrudApp.Models;

namespace CrudApp.Models
{
    public class Booking : CommonEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public string BookingNumber { get; set; } = string.Empty;

        public int UserId { get; set; }

        [ForeignKey("UserId")]
        public User? User { get; set; }

        public int SlotId { get; set; }

        [ForeignKey("SlotId")]
        public ParkingSlot? ParkingSlot { get; set; }

        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

        public decimal TotalAmount { get; set; }

        public string Status { get; set; } = "Active"; 

        public string QRCode { get; set; } = string.Empty;

        public DateTime? EntryTime { get; set; }

        public DateTime? ExitTime { get; set; }
    }
}