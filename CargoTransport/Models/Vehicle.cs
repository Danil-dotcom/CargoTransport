using System.ComponentModel.DataAnnotations;

namespace CargoTransport.Models
{
    public class Vehicle
    {
        [Key]
        public int VehicleId { get; set; }

        [Required(ErrorMessage = "Госномер обязателен")]
        [StringLength(10, MinimumLength = 8, ErrorMessage = "Госномер должен содержать от 8 до 10 символов")]
        [Display(Name = "Госномер")]
        public string LicensePlate { get; set; }

        [Required(ErrorMessage = "Марка обязательна")]
        [StringLength(50, ErrorMessage = "Марка не может быть длиннее 50 символов")]
        [Display(Name = "Марка")]
        public string Brand { get; set; }

        [Required(ErrorMessage = "Модель обязательна")]
        [StringLength(50, ErrorMessage = "Модель не может быть длиннее 50 символов")]
        [Display(Name = "Модель")]
        public string Model { get; set; }

        [Required(ErrorMessage = "Грузоподъемность обязательна")]
        [Range(0.1, 100.0, ErrorMessage = "Грузоподъемность должна быть от 0.1 до 100 тонн")]
        [Display(Name = "Грузоподъемность (тонн)")]
        public decimal Capacity { get; set; }

        [Required(ErrorMessage = "Тип ТС обязателен")]
        [StringLength(50, ErrorMessage = "Тип ТС не может быть длиннее 50 символов")]
        [Display(Name = "Тип ТС")]
        public string VehicleType { get; set; }

        [Range(1980, 2030, ErrorMessage = "Год выпуска должен быть от 1980 до 2030")]
        [Display(Name = "Год выпуска")]
        public int? YearManufacture { get; set; }

        [Required(ErrorMessage = "Статус обязателен")]
        [StringLength(20, ErrorMessage = "Статус не может быть длиннее 20 символов")]
        [Display(Name = "Статус")]
        public string Status { get; set; }

        [Display(Name = "Последнее ТО")]
        [DataType(DataType.Date)]
        public DateTime? LastMaintenance { get; set; }

        // Навигационные свойства
        public virtual ICollection<Driver> Drivers { get; set; }
        public virtual ICollection<Order> Orders { get; set; }

        [System.ComponentModel.DataAnnotations.Schema.NotMapped]
        public string FullInfo => $"{Brand} {Model} ({LicensePlate})";
    }
}