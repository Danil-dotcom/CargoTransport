using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace CargoTransport.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }

        [Required(ErrorMessage = "Номер заказа обязателен")]
        [StringLength(20, MinimumLength = 5, ErrorMessage = "Номер заказа должен содержать от 5 до 20 символов")]
        [RegularExpression(@"^[A-Z0-9\-]+$", ErrorMessage = "Номер заказа может содержать только заглавные латинские буквы, цифры и дефис")]
        [Display(Name = "Номер заказа")]
        public string OrderNumber { get; set; }

        [Required(ErrorMessage = "Клиент обязателен")]
        [Display(Name = "Клиент")]
        public int ClientId { get; set; }

        [Display(Name = "Водитель")]
        public int? DriverId { get; set; }

        [Display(Name = "Транспортное средство")]
        public int? VehicleId { get; set; }

        [Required(ErrorMessage = "Описание груза обязательно")]
        [StringLength(500, MinimumLength = 5, ErrorMessage = "Описание должно содержать от 5 до 500 символов")]
        [Display(Name = "Описание груза")]
        public string CargoDescription { get; set; }

        [Required(ErrorMessage = "Вес груза обязателен")]
        [Range(0.1, 1000.0, ErrorMessage = "Вес должен быть от 0.1 до 1000 тонн")]
        [Display(Name = "Вес груза (тонн)")]
        public decimal CargoWeight { get; set; }

        [Required(ErrorMessage = "Адрес загрузки обязателен")]
        [StringLength(200, MinimumLength = 5, ErrorMessage = "Адрес должен содержать от 5 до 200 символов")]
        [Display(Name = "Адрес загрузки")]
        public string PickupAddress { get; set; }

        [Required(ErrorMessage = "Адрес доставки обязателен")]
        [StringLength(200, MinimumLength = 5, ErrorMessage = "Адрес должен содержать от 5 до 200 символов")]
        [Display(Name = "Адрес доставки")]
        public string DeliveryAddress { get; set; }

        [Display(Name = "Дата заказа")]
        [DataType(DataType.DateTime)]
        public DateTime OrderDate { get; set; }

        [Required(ErrorMessage = "Требуемая дата доставки обязательна")]
        [DataType(DataType.Date)]
        [Display(Name = "Требуемая дата доставки")]
        [FutureDate(ErrorMessage = "Дата доставки должна быть не раньше сегодняшнего дня")]
        public DateTime RequiredDeliveryDate { get; set; }

        [Display(Name = "Фактическая дата доставки")]
        [DataType(DataType.Date)]
        public DateTime? ActualDeliveryDate { get; set; }

        [Required(ErrorMessage = "Статус обязателен")]
        [Display(Name = "Статус")]
        public string Status { get; set; }

        [Range(0, 1000000, ErrorMessage = "Стоимость должна быть от 0 до 1,000,000")]
        [DataType(DataType.Currency)]
        [Display(Name = "Стоимость")]
        public decimal? TotalCost { get; set; }

        [Required]
        [Display(Name = "Менеджер")]
        public int UserId { get; set; }

        [StringLength(500, ErrorMessage = "Примечания не могут быть длиннее 500 символов")]
        [Display(Name = "Примечания")]
        public string? Notes { get; set; }

        // Навигационные свойства
        [ForeignKey("ClientId")]
        [JsonIgnore]
        public virtual Client? Client { get; set; }

        [ForeignKey("DriverId")]
        [JsonIgnore]
        public virtual Driver? Driver { get; set; }

        [ForeignKey("VehicleId")]
        [JsonIgnore]
        public virtual Vehicle? Vehicle { get; set; }

        [ForeignKey("UserId")]
        [JsonIgnore]
        public virtual User? User { get; set; }

        [JsonIgnore]
        public virtual ICollection<Route>? Routes { get; set; }
    }
}

// Кастомный атрибут для проверки будущей даты
public class FutureDateAttribute : ValidationAttribute
{
    public override bool IsValid(object value)
    {
        if (value == null)
            return true;

        DateTime date = (DateTime)value;
        return date.Date >= DateTime.Now.Date;
    }
}