using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using CargoTransport.Models;
using CargoTransport.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace CargoTransport.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly RoleManager<Role> _roleManager;
        private readonly ILogger<AccountController> _logger;

        public AccountController(
            UserManager<User> userManager,
            SignInManager<User> signInManager,
            RoleManager<Role> roleManager,
            ILogger<AccountController> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _logger = logger;
        }

        // GET: /Account/Login
        [HttpGet]
        public IActionResult Login()
        {
            try
            {
                if (User.Identity.IsAuthenticated)
                {
                    return RedirectToAction("Index", "Home");
                }
                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при загрузке страницы входа");
                TempData["ErrorMessage"] = "Произошла ошибка при загрузке страницы. Пожалуйста, попробуйте позже.";
                return View();
            }
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");

            try
            {
                if (!ModelState.IsValid)
                {
                    return View(model);
                }

                // Проверка на пустые значения
                if (string.IsNullOrWhiteSpace(model.Username) || string.IsNullOrWhiteSpace(model.Password))
                {
                    ModelState.AddModelError(string.Empty, "Имя пользователя и пароль не могут быть пустыми");
                    return View(model);
                }

                // Защита от слишком длинных строк
                if (model.Username.Length > 50 || model.Password.Length > 50)
                {
                    ModelState.AddModelError(string.Empty, "Превышена максимальная длина поля");
                    return View(model);
                }

                var result = await _signInManager.PasswordSignInAsync(
                    model.Username.Trim(),
                    model.Password,
                    model.RememberMe,
                    lockoutOnFailure: true);

                if (result.Succeeded)
                {
                    _logger.LogInformation($"Пользователь {model.Username} успешно вошел");
                    return LocalRedirect(returnUrl);
                }

                if (result.IsLockedOut)
                {
                    _logger.LogWarning($"Пользователь {model.Username} заблокирован");
                    ModelState.AddModelError(string.Empty, "Учетная запись заблокирована. Попробуйте через 5 минут.");
                }
                else if (result.RequiresTwoFactor)
                {
                    return RedirectToPage("./LoginWith2fa", new { ReturnUrl = returnUrl, RememberMe = model.RememberMe });
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Неверное имя пользователя или пароль.");
                }

                return View(model);
            }
            catch (DbUpdateException dbEx)
            {
                _logger.LogError(dbEx, "Ошибка базы данных при входе");
                ModelState.AddModelError(string.Empty, "Ошибка базы данных. Пожалуйста, попробуйте позже.");
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Неизвестная ошибка при входе");
                ModelState.AddModelError(string.Empty, "Произошла неизвестная ошибка. Попробуйте позже.");
                return View(model);
            }
        }

        // GET: /Account/Register
        [HttpGet]
        public IActionResult Register()
        {
            try
            {
                if (User.Identity.IsAuthenticated)
                {
                    return RedirectToAction("Index", "Home");
                }
                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при загрузке страницы регистрации");
                TempData["ErrorMessage"] = "Произошла ошибка при загрузке страницы.";
                return View();
            }
        }

        // POST: /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(model);
                }

                // Дополнительная проверка email на наличие @
                if (!model.Email.Contains('@'))
                {
                    ModelState.AddModelError("Email", "Email должен содержать символ @");
                    return View(model);
                }

                // Проверка на опасные символы
                if (ContainsDangerousChars(model.Username) ||
                    ContainsDangerousChars(model.FirstName) ||
                    ContainsDangerousChars(model.LastName))
                {
                    ModelState.AddModelError(string.Empty, "Обнаружены недопустимые символы");
                    return View(model);
                }

                var user = new User
                {
                    UserName = model.Username?.Trim(),
                    Email = model.Email?.Trim().ToLower(),
                    FirstName = model.FirstName?.Trim(),
                    LastName = model.LastName?.Trim(),
                    PhoneNumber = model.PhoneNumber?.Trim(),
                    RegistrationDate = DateTime.Now,
                    IsActive = true
                };

                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    try
                    {
                        await _userManager.AddToRoleAsync(user, "User");
                        await _signInManager.SignInAsync(user, isPersistent: false);
                        _logger.LogInformation($"Новый пользователь зарегистрирован: {user.UserName}");
                        return RedirectToAction("Index", "Home");
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Ошибка при добавлении роли новому пользователю");
                        // Удаляем пользователя, если не удалось добавить роль
                        await _userManager.DeleteAsync(user);
                        ModelState.AddModelError(string.Empty, "Ошибка при настройке учетной записи");
                    }
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                return View(model);
            }
            catch (DbUpdateException dbEx)
            {
                _logger.LogError(dbEx, "Ошибка базы данных при регистрации");
                ModelState.AddModelError(string.Empty, "Ошибка при сохранении данных. Возможно, такой пользователь уже существует.");
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Неизвестная ошибка при регистрации");
                ModelState.AddModelError(string.Empty, "Произошла неизвестная ошибка. Попробуйте позже.");
                return View(model);
            }
        }

        // POST: /Account/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            try
            {
                var userName = User.Identity?.Name;
                await _signInManager.SignOutAsync();
                _logger.LogInformation($"Пользователь {userName} вышел из системы");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при выходе из системы");
            }
            return RedirectToAction("Index", "Home");
        }

        // GET: /Account/AccessDenied
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        // Вспомогательный метод для проверки опасных символов
        private bool ContainsDangerousChars(string input)
        {
            if (string.IsNullOrEmpty(input)) return false;

            char[] dangerousChars = { '<', '>', '&', '"', '\'', ';', '=', '(', ')', '{', '}', '[', ']', '\\', '/' };
            return input.IndexOfAny(dangerousChars) >= 0;
        }
    }
}