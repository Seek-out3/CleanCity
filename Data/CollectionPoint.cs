using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;


namespace CleanCity.Data
{
    public class CollectionPoint
    {
        [Key]
        public int PointId { get; set; }
        public string Region { get; set; }
        public string City { get; set; }
        public string Quarter { get; set; }
    }
}
