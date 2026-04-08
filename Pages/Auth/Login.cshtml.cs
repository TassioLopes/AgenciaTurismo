using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace AgenciaTurismo.Pages.Auth
{
    public class LoginModel : PageModel
    {
        public string? ErrorMessage { get; set; }

        public async Task<IActionResult> OnPostAsync(string username, string password)
        {
            if (username == "admin" && password == "123456")
            {
                var claims = new List<Claim>
                   {
                       new Claim(ClaimTypes.Name, username),
                       new Claim(ClaimTypes.Role, "Admin")
                   };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(30)
                };

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity), authProperties);
                return RedirectToPage("/Index");
            }

            ErrorMessage = "Usuário ou senha inválidos!";
            return Page();
        }
    }
}