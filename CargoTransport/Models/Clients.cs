using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace CargoTransport.Models
{
    public class Client
    {
        [Key]
        public int ClientId { get; set; }

        [Required(ErrorMessage = "Название компании обязательно для заполнения")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Название компании должно содержать от 2 до 100 символов")]
        [RegularExpression(@"^[А-Яа-яA-Za-z0-9\s\.,""\-]+$", ErrorMessage = "Название может содержать только буквы, цифры, пробелы и знаки . , - \" ")]
        [Display(Name = "Компания")]
        public string CompanyName { get; set; }

        [StringLength(100, ErrorMessage = "Контактное лицо не может быть длиннее 100 символов")]
        [RegularExpression(@"^[А-Яа-яA-Za-z\s\-]+$", ErrorMessage = "Контактное лицо может содержать только буквы, пробелы и дефис")]
        [Display(Name = "Контактное лицо")]
        public string ContactPerson { get; set; }

        [Required(ErrorMessage = "Телефон обязателен для заполнения")]
        [Phone(ErrorMessage = "Некорректный номер телефона")]
        [StringLength(20, MinimumLength = 10, ErrorMessage = "Телефон должен содержать от 10 до 20 символов")]
        [RegularExpression(@"^\+?\d{1,3}\(?\d{3}\)?\d{3}-?\d{2}-?\d{2}$|^\d{10,15}$",
            ErrorMessage = "Формат: +7(999)999-99-99 или 89999999999")]
        [Display(Name = "Телефон")]
        public string Phone { get; set; }

        [EmailAddress(ErrorMessage = "Некорректный email адрес")]
        [StringLength(100, ErrorMessage = "Email не может быть длиннее 100 символов")]
        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Email должен быть в формате имя@домен.ру")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [StringLength(200, ErrorMessage = "Адрес не может быть длиннее 200 символов")]
        [Display(Name = "Адрес")]
        public string Address { get; set; }

        [StringLength(12, MinimumLength = 10, ErrorMessage = "ИНН должен содержать 10 или 12 цифр")]
        [RegularExpression(@"^\d{10}(\d{2})?$", ErrorMessage = "ИНН должен состоять из 10 или 12 цифр")]
        [Display(Name = "ИНН")]
        public string INN { get; set; }

        [Display(Name = "Дата регистрации")]
        [DataType(DataType.DateTime)]
        public DateTime RegistrationDate { get; set; }

        // Навигационные свойства
        [JsonIgnore]
        public virtual ICollection<Order>? Orders { get; set; }
    }
}