using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace CargoTransport.Models
{
    public class Vehicle
    {
        [Key]
        public int VehicleId { get; set; }

        [Required(ErrorMessage = "Госномер обязателен для заполнения")]
        [StringLength(10, MinimumLength = 8, ErrorMessage = "Госномер должен содержать от 8 до 10 символов")]
        [RegularExpression(@"^[АВЕКМНОРСТУХABEKMHOPCTYX]\d{3}[АВЕКМНОРСТУХABEKMHOPCTYX]{2}\d{2,3}$|^\d{4}[АВЕКМНОРСТУХABEKMHOPCTYX]{2}\d{2,3}$",
            ErrorMessage = "Некорректный формат госномера. Пример: А123ВВ777 или 1234АВ77")]
        [Display(Name = "Госномер")]
        public string LicensePlate { get; set; }

        [Required(ErrorMessage = "Марка обязательна для заполнения")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Марка должна содержать от 2 до 50 символов")]
        [RegularExpression(@"^[А-Яа-яA-Za-z0-9\s\-]+$", ErrorMessage = "Марка может содержать только буквы, цифры, пробелы и дефис")]
        [Display(Name = "Марка")]
        public string Brand { get; set; }

        [Required(ErrorMessage = "Модель обязательна для заполнения")]
        [StringLength(50, MinimumLength = 1, ErrorMessage = "Модель должна содержать от 1 до 50 символов")]
        [RegularExpression(@"^[А-Яа-яA-Za-z0-9\s\-\.]+$", ErrorMessage = "Модель может содержать только буквы, цифры, пробелы, точки и дефис")]
        [Display(Name = "Модель")]
        public string Model { get; set; }

        [Required(ErrorMessage = "Грузоподъемность обязательна для заполнения")]
        [Range(0.1, 100.0, ErrorMessage = "Грузоподъемность должна быть от 0.1 до 100 тонн")]
        [Display(Name = "Грузоподъемность (тонн)")]
        public decimal Capacity { get; set; }

        [Required(ErrorMessage = "Тип ТС обязателен для заполнения")]
        [Display(Name = "Тип ТС")]
        public string VehicleType { get; set; }

        [Range(1980, 2030, ErrorMessage = "Год выпуска должен быть от 1980 до 2030")]
        [Display(Name = "Год выпуска")]
        public int? YearManufacture { get; set; }

        [Required(ErrorMessage = "Статус обязателен для заполнения")]
        [Display(Name = "Статус")]
        public string Status { get; set; }

        [Display(Name = "Последнее ТО")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? LastMaintenance { get; set; }

        // Навигационные свойства
        [JsonIgnore]
        public virtual ICollection<Driver>? Drivers { get; set; }

        [JsonIgnore]
        public virtual ICollection<Order>? Orders { get; set; }

        [System.ComponentModel.DataAnnotations.Schema.NotMapped]
        public string FullInfo => $"{Brand} {Model} ({LicensePlate})";
    }
}