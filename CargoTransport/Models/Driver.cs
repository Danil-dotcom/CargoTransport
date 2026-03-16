using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CargoTransport.Models
{
    public class Driver
    {
        [Key]
        public int DriverId { get; set; }

        [Required(ErrorMessage = "Имя обязательно")]
        [StringLength(50, ErrorMessage = "Имя не может быть длиннее 50 символов")]
        [Display(Name = "Имя")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Фамилия обязательна")]
        [StringLength(50, ErrorMessage = "Фамилия не может быть длиннее 50 символов")]
        [Display(Name = "Фамилия")]
        public string LastName { get; set; }

        [StringLength(50, ErrorMessage = "Отчество не может быть длиннее 50 символов")]
        [Display(Name = "Отчество")]
        public string MiddleName { get; set; }

        [Required(ErrorMessage = "Номер прав обязателен")]
        [StringLength(15, MinimumLength = 8, ErrorMessage = "Номер прав должен содержать от 8 до 15 символов")]
        [Display(Name = "Номер прав")]
        public string LicenseNumber { get; set; }

        [Required(ErrorMessage = "Категория прав обязательна")]
        [StringLength(10, ErrorMessage = "Категория прав не может быть длиннее 10 символов")]
        [Display(Name = "Категория")]
        public string LicenseCategory { get; set; }

        [Required(ErrorMessage = "Телефон обязателен")]
        [Phone(ErrorMessage = "Некорректный номер телефона")]
        [StringLength(20, ErrorMessage = "Телефон не может быть длиннее 20 символов")]
        [Display(Name = "Телефон")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Дата найма обязательна")]
        [DataType(DataType.Date)]
        [Display(Name = "Дата найма")]
        public DateTime HireDate { get; set; }

        [Range(0, 50, ErrorMessage = "Стаж должен быть от 0 до 50 лет")]
        [Display(Name = "Стаж (лет)")]
        public int? ExperienceYears { get; set; }

        [Required(ErrorMessage = "Статус обязателен")]
        [StringLength(20, ErrorMessage = "Статус не может быть длиннее 20 символов")]
        [Display(Name = "Статус")]
        public string Status { get; set; }

        [Display(Name = "Транспортное средство")]
        public int? VehicleId { get; set; }

        // Навигационные свойства
        [ForeignKey("VehicleId")]
        public virtual Vehicle Vehicle { get; set; }

        public virtual ICollection<Order> Orders { get; set; }

        [NotMapped]
        public string FullName => $"{LastName} {FirstName} {MiddleName}".Trim();
    }
}