using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CargoTransport.Models
{
    public class Route
    {
        [Key]
        public int RouteId { get; set; }

        [Required]
        public int OrderId { get; set; }

        [Required(ErrorMessage = "Начальная точка обязательна")]
        [StringLength(200, ErrorMessage = "Адрес не может быть длиннее 200 символов")]
        [Display(Name = "Начальная точка")]
        public string StartPoint { get; set; }

        [Required(ErrorMessage = "Конечная точка обязательна")]
        [StringLength(200, ErrorMessage = "Адрес не может быть длиннее 200 символов")]
        [Display(Name = "Конечная точка")]
        public string EndPoint { get; set; }

        [Range(0, 10000, ErrorMessage = "Расстояние должно быть от 0 до 10000 км")]
        [Display(Name = "Расстояние (км)")]
        public decimal? Distance { get; set; }

        [Display(Name = "Расчетное время")]
        [DataType(DataType.Time)]
        public TimeSpan? EstimatedTime { get; set; }

        [Display(Name = "Фактическое начало")]
        [DataType(DataType.DateTime)]
        public DateTime? ActualStartTime { get; set; }

        [Display(Name = "Фактическое окончание")]
        [DataType(DataType.DateTime)]
        public DateTime? ActualEndTime { get; set; }

        [Range(0, 1000, ErrorMessage = "Расход топлива должен быть от 0 до 1000 л")]
        [Display(Name = "Расход топлива (л)")]
        public decimal? FuelConsumed { get; set; }

        // Навигационное свойство
        [ForeignKey("OrderId")]
        public virtual Order Order { get; set; }
    }
}