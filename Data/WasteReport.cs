using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CleanCity.Data
{
    public class WasteReport
    {
        [Key]
        public int ReportId { get; set; }
        public int UserId { get; set; }
        [MaxLength(500)]
        public string Description { get; set; }
        public string CollectionId { get; set; } //foreign key to location
        public string ImagePath { get; set; }
        public DateTime DateReported { get; set; } = DateTime.UtcNow;
        public int ReportStatus { get; set; } //0:pending 1:resolved
        public List<CollectionSchedule>? CollectionSchedule { get; set; } = new List<CollectionSchedule>();
    }
}
