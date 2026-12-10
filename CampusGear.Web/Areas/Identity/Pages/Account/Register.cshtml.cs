using System.ComponentModel.DataAnnotations;
using CampusGear.Web.Models;
using CampusGear.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CampusGear.Web.Areas.Identity.Pages.Account
{
    // Replaces the built-in Register page.
    // New: first name, last name and student number, and the student is also created in the API.
    [AllowAnonymous]
    public class RegisterModel : PageModel
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly IUserApiService _userApiService;

        public RegisterModel(
            UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager,
            IUserApiService userApiService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _userApiService = userApiService;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new InputModel();

        public string? ReturnUrl { get; set; }

        public class InputModel
        {
            [Required(ErrorMessage = "First name is required.")]
            [StringLength(80)]
            [Display(Name = "First name")]
            public string FirstName { get; set; } = string.Empty;

            [Required(ErrorMessage = "Last name is required.")]
            [StringLength(80)]
            [Display(Name = "Last name")]
            public string LastName { get; set; } = string.Empty;

            [Required(ErrorMessage = "Student number is required.")]
            [StringLength(20)]
            [Display(Name = "Student number")]
            public string StudentNumber { get; set; } = string.Empty;

            [Required(ErrorMessage = "Email is required.")]
            [EmailAddress]
            [Display(Name = "Email")]
            public string Email { get; set; } = string.Empty;

            [Required(ErrorMessage = "Password is required.")]
            [StringLength(100, MinimumLength = 6, ErrorMessage = "The password must be at least 6 characters long.")]
            [DataType(DataType.Password)]
            [Display(Name = "Password")]
            public string Password { get; set; } = string.Empty;

            [DataType(DataType.Password)]
            [Display(Name = "Confirm password")]
            [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
            public string ConfirmPassword { get; set; } = string.Empty;
        }

        public void OnGet(string? returnUrl = null)
        {
            ReturnUrl = returnUrl;
        }

        public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
        {
            returnUrl ??= "/";
            ReturnUrl = returnUrl;

            if (!ModelState.IsValid)
                return Page();

            // 1. Create the login
            var user = new IdentityUser
            {
                UserName = Input.Email,
                Email = Input.Email
            };

            var createResult = await _userManager.CreateAsync(user, Input.Password);

            if (!createResult.Succeeded)
            {
                foreach (var error in createResult.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);

                return Page();
            }

            // 2. Every new account is a Student
            var roleResult = await _userManager.AddToRoleAsync(user, "Student");

            if (!roleResult.Succeeded)
            {
                await _userManager.DeleteAsync(user);
                ModelState.AddModelError(string.Empty, "Your account could not be set up. Please try again.");
                return Page();
            }

            // 3. Create the student in the API so they can make bookings
            var newStudent = new UserCreateDto
            {
                FirstName = Input.FirstName.Trim(),
                LastName = Input.LastName.Trim(),
                Email = Input.Email.Trim(),
                StudentNumber = Input.StudentNumber.Trim()
            };

            var apiResult = await _userApiService.CreateUserAsync(newStudent);

            if (!apiResult.Success)
            {
                // The API refused (or was down): delete the login we just made,
                // so there is never a login without a student record.
                await _userManager.DeleteAsync(user);

                ModelState.AddModelError(string.Empty,
                    apiResult.ErrorMessage ?? "Your student record could not be created.");

                return Page();
            }

            // 4. All good: sign them in
            await _signInManager.SignInAsync(user, isPersistent: false);

            return LocalRedirect(returnUrl);
        }
    }
}
