using System.ComponentModel.DataAnnotations;

namespace CargoTransport.Models.ViewModels
{
    public class ProfileViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Имя пользователя обязательно")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Имя пользователя должно быть от 3 до 50 символов")]
        [Display(Name = "Имя пользователя")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Email обязателен")]
        [EmailAddress(ErrorMessage = "Некорректный email адрес")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [StringLength(50, ErrorMessage = "Имя не может быть длиннее 50 символов")]
        [Display(Name = "Имя")]
        [RegularExpression(@"^[А-Яа-яЁё\s-]+$", ErrorMessage = "Имя должно содержать только русские буквы, пробелы и дефис")]
        public string FirstName { get; set; }

        [StringLength(50, ErrorMessage = "Фамилия не может быть длиннее 50 символов")]
        [Display(Name = "Фамилия")]
        [RegularExpression(@"^[А-Яа-яЁё\s-]+$", ErrorMessage = "Фамилия должна содержать только русские буквы, пробелы и дефис")]
        public string LastName { get; set; }

        [Phone(ErrorMessage = "Некорректный номер телефона")]
        [Display(Name = "Телефон")]
        [RegularExpression(@"^\+7\(\d{3}\)\d{3}-\d{2}-\d{2}$", ErrorMessage = "Телефон должен быть в формате +7(999)999-99-99")]
        public string PhoneNumber { get; set; }

        [Display(Name = "Дата регистрации")]
        [DataType(DataType.DateTime)]
        public DateTime RegistrationDate { get; set; }

        [Display(Name = "Статус")]
        public bool IsActive { get; set; }

        public IList<string> Roles { get; set; }
    }
}