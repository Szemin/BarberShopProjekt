using Microsoft.AspNetCore.Identity;

namespace BarberShop.Models
{
    public class AppUser : IdentityUser
    {
        
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
       
        public ICollection<Reservation>? Reservations { get; set; }
    }
}

