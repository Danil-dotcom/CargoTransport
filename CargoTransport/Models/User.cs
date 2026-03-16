using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace CargoTransport.Models
{
    public class User : IdentityUser<int>
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime RegistrationDate { get; set; }
        public bool IsActive { get; set; }

        // Навигационные свойства
        public virtual ICollection<Order> Orders { get; set; }

        [NotMapped]
        public string FullName => $"{LastName} {FirstName}".Trim();
    }
}