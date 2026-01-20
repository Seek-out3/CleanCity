using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CleanCity.Data
{
    public class Role
    {
        [Key]
        public int RoleId { get; set; }
        public string RoleName { get; set; } //citizen, Admin, collector
        public string? Description { get; set; }
        public List<UserRole> UserRoles { get; set; }
    }
}
