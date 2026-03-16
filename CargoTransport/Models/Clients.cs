using System.ComponentModel.DataAnnotations;

namespace CargoTransport.Models
{
    public class Client
    {
        [Key]
        public int ClientId { get; set; }

        [Required(ErrorMessage = "Название компании обязательно")]
        [StringLength(100)]
        [Display(Name = "Компания")]
        public string CompanyName { get; set; }

        [StringLength(100)]
        [Display(Name = "Контактное лицо")]
        public string ContactPerson { get; set; }

        [Required(ErrorMessage = "Телефон обязателен")]
        [Phone]
        [StringLength(20)]
        [Display(Name = "Телефон")]
        public string Phone { get; set; }

        [EmailAddress]
        [StringLength(100)]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [StringLength(200)]
        [Display(Name = "Адрес")]
        public string Address { get; set; }

        [StringLength(12)]
        [Display(Name = "ИНН")]
        public string INN { get; set; }

        [Display(Name = "Дата регистрации")]
        public DateTime RegistrationDate { get; set; }

        // Навигационное свойство
        public virtual ICollection<Order> Orders { get; set; }
    }
}