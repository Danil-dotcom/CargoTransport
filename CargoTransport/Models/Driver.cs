using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace CargoTransport.Models
{
    public class Driver
    {
        [Key]
        public int DriverId { get; set; }

        [Required(ErrorMessage = "Имя обязательно для заполнения")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Имя должно содержать от 2 до 50 символов")]
        [RegularExpression(@"^[А-Яа-яA-Za-z\s\-]+$", ErrorMessage = "Имя может содержать только буквы, пробелы и дефис")]
        [Display(Name = "Имя")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Фамилия обязательна для заполнения")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Фамилия должна содержать от 2 до 50 символов")]
        [RegularExpression(@"^[А-Яа-яA-Za-z\s\-]+$", ErrorMessage = "Фамилия может содержать только буквы, пробелы и дефис")]
        [Display(Name = "Фамилия")]
        public string LastName { get; set; }

        [StringLength(50, ErrorMessage = "Отчество не может быть длиннее 50 символов")]
        [RegularExpression(@"^[А-Яа-я\s\-]*$", ErrorMessage = "Отчество может содержать только русские буквы, пробелы и дефис")]
        [Display(Name = "Отчество")]
        public string? MiddleName { get; set; }

        [Required(ErrorMessage = "Номер водительских прав обязателен")]
        [StringLength(15, MinimumLength = 8, ErrorMessage = "Номер прав должен содержать от 8 до 15 символов")]
        [RegularExpression(@"^\d{2}[А-Я]{2}\d{6}$|^\d{4}\d{6}$|^\d{10}$",
            ErrorMessage = "Формат: 77АА123456 или 1234123456")]
        [Display(Name = "Номер прав")]
        public string LicenseNumber { get; set; }

        [Required(ErrorMessage = "Категория прав обязательна")]
        [StringLength(10, ErrorMessage = "Категория не может быть длиннее 10 символов")]
        [RegularExpression(@"^[A-Z]+$|^[A-Z]{1,2}[A-Z]{0,1}$", ErrorMessage = "Категория должна содержать только латинские буквы (A, B, C, D, E, CE, DE)")]
        [Display(Name = "Категория")]
        public string LicenseCategory { get; set; }

        [Required(ErrorMessage = "Телефон обязателен")]
        [Phone(ErrorMessage = "Некорректный номер телефона")]
        [StringLength(20, MinimumLength = 10, ErrorMessage = "Телефон должен содержать от 10 до 20 символов")]
        [RegularExpression(@"^\+?\d{1,3}\(?\d{3}\)?\d{3}-?\d{2}-?\d{2}$|^\d{10,15}$",
            ErrorMessage = "Формат: +7(999)999-99-99 или 89999999999")]
        [Display(Name = "Телефон")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Дата найма обязательна")]
        [DataType(DataType.Date)]
        [Display(Name = "Дата найма")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime HireDate { get; set; }

        [Range(0, 50, ErrorMessage = "Стаж должен быть от 0 до 50 лет")]
        [Display(Name = "Стаж (лет)")]
        public int? ExperienceYears { get; set; }

        [Required(ErrorMessage = "Статус обязателен")]
        [Display(Name = "Статус")]
        public string Status { get; set; }

        [Display(Name = "Транспортное средство")]
        public int? VehicleId { get; set; }

        // Навигационные свойства
        [ForeignKey("VehicleId")]
        [JsonIgnore]
        public virtual Vehicle? Vehicle { get; set; }

        [JsonIgnore]
        public virtual ICollection<Order>? Orders { get; set; }

        [NotMapped]
        public string FullName => $"{LastName} {FirstName} {MiddleName}".Trim();
    }
}