using System.ComponentModel.DataAnnotations;

namespace BarberShop.Models
{
    public class Service
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Nazwa jest wymagana")]
        [Display(Name = "Nazwa usługi")]
        public string Name { get; set; }

        [Display(Name = "Opis")]
        public string? Description { get; set; }

        [Required]
        [Range(0, 10000)]
        [DataType(DataType.Currency)]
        [Display(Name = "Cena")]
        public decimal Price { get; set; }

        
        [Display(Name = "Czas trwania (min)")]
        public int DurationMinutes { get; set; } = 30;

        public ICollection<Reservation>? Reservations { get; set; }
    }
}