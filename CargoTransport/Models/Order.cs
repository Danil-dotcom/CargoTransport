using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CargoTransport.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }

        [Required(ErrorMessage = "Номер заказа обязателен")]
        [StringLength(20, MinimumLength = 5, ErrorMessage = "Номер заказа должен содержать от 5 до 20 символов")]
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
        [StringLength(500, ErrorMessage = "Описание не может быть длиннее 500 символов")]
        [Display(Name = "Описание груза")]
        public string CargoDescription { get; set; }

        [Required(ErrorMessage = "Вес груза обязателен")]
        [Range(0.1, 1000.0, ErrorMessage = "Вес должен быть от 0.1 до 1000 тонн")]
        [Display(Name = "Вес груза (тонн)")]
        public decimal CargoWeight { get; set; }

        [Required(ErrorMessage = "Адрес загрузки обязателен")]
        [StringLength(200, ErrorMessage = "Адрес не может быть длиннее 200 символов")]
        [Display(Name = "Адрес загрузки")]
        public string PickupAddress { get; set; }

        [Required(ErrorMessage = "Адрес доставки обязателен")]
        [StringLength(200, ErrorMessage = "Адрес не может быть длиннее 200 символов")]
        [Display(Name = "Адрес доставки")]
        public string DeliveryAddress { get; set; }

        [Display(Name = "Дата заказа")]
        [DataType(DataType.DateTime)]
        public DateTime OrderDate { get; set; }

        [Required(ErrorMessage = "Требуемая дата доставки обязательна")]
        [DataType(DataType.Date)]
        [Display(Name = "Требуемая дата доставки")]
        public DateTime RequiredDeliveryDate { get; set; }

        [Display(Name = "Фактическая дата доставки")]
        [DataType(DataType.Date)]
        public DateTime? ActualDeliveryDate { get; set; }

        [Required(ErrorMessage = "Статус обязателен")]
        [StringLength(20, ErrorMessage = "Статус не может быть длиннее 20 символов")]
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
        public string Notes { get; set; }

        // Навигационные свойства - ИСПРАВЛЕНО: Clients -> Client
        [ForeignKey("ClientId")]
        public virtual Client Client { get; set; }  // Было Clients, стало Client

        [ForeignKey("DriverId")]
        public virtual Driver Driver { get; set; }

        [ForeignKey("VehicleId")]
        public virtual Vehicle Vehicle { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        // ИСПРАВЛЕНО: добавляем полное имя для Route, чтобы избежать конфликта
        public virtual ICollection<CargoTransport.Models.Route> Routes { get; set; }
    }
}