using Microsoft.AspNetCore.Identity;

namespace CargoTransport.Models
{
    public class Role : IdentityRole<int>
    {
        public string Description { get; set; }
    }
}