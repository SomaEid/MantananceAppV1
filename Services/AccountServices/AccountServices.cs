using MantananceAppV1.Data;
using MantananceAppV1.ViewModels;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace MantananceAppV1.Services.AccountServices
{
    public class AccountServices : IAccountServices
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        public AccountServices(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async Task<bool> LoginAsync(LoginVM vM)
        {
            //Get Application User By UserName
            ApplicationUser applicationUser = (await _userManager.FindByNameAsync(vM.UserName))!;
            if (applicationUser is not null)
            {
                bool isPasswordExist = await _userManager.CheckPasswordAsync(applicationUser, vM.Password);
                if (isPasswordExist)
                {
                    // Add Cliams
                    List<Claim> claims = new List<Claim>();
                    claims.Add(new Claim("PhoneNumber", applicationUser.PhoneNumber));
                    claims.Add(new Claim("Email", applicationUser.Email));

                    //create Cookie
                    await _signInManager.SignInWithClaimsAsync(applicationUser, vM.RememberMe, claims);
                    return true;
                }
            }
            return false;
        }

        public async Task<(bool IsSuccess, IEnumerable<string> Errors)> RegisterAsync(RegisterVM vm)
        {
            var user = new ApplicationUser
            {
                UserName = vm.UserName,
                Email = vm.Email,
                PhoneNumber = "2"+vm.PhoneNumber
            };

            var result = await _userManager.CreateAsync(user, vm.Password);

            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => e.Description);
                return (false, errors);
            }

            // Add Claims
            var claims = new List<Claim>
            {
               new Claim("PhoneNumber", user.PhoneNumber ?? ""),
               new Claim("Email", user.Email ?? ""),
               new Claim("JustRegistered", "true")
            };

            // Sign In
            await _signInManager.SignInWithClaimsAsync(user, false, claims);

            return (true, Enumerable.Empty<string>());
        }

        public async Task LogoutAsync()
        {
            await _signInManager.SignOutAsync();
        }
    }
}
