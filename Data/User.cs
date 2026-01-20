using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;


namespace CleanCity.Data
{
    public class User
    {
        [Key]
        public int UserId { get; set; }
        public string FullName { get; set; }
        [MaxLength(50)]
        public string Email { get; set; }
        public required string Password { get; set; } //will later
        public string Role { get; set; } //citizen, admin, collector
        public List<UserRole> UserRoles { get; set; } 
    }
}
//microsoft.aspnetcore.identity.entityframeworkcore