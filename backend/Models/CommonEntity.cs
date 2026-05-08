using System;
using System.Text.Json.Serialization;

namespace CrudApp.Models
{
    public class CommonEntity
    {
        [JsonIgnore]
        public int CreatedBy { get; set; } = 1;

        [JsonIgnore]
        public int UpdatedBy { get; set; } = 1;

        [JsonIgnore]
        public DateTime? CreatedOn { get; set; } = DateTime.Now;

        [JsonIgnore]
        public DateTime? UpdatedOn { get; set; } = DateTime.Now;

        [JsonIgnore]
        public bool IsDeleted { get; set; } = false;
    }
}