using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;


namespace CleanCity.Data
{
    public class CollectionSchedule
    {
        [Key]
        public int ScheduleId { get; set; }
        public int LocationId { get; set; }
        public DateTime CollectionDate { get; set; }
        public string Notes { get; set; }
        public int ReportId { get; set; }
    }
}
