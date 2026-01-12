using MantananceAppV1.ViewModels;

namespace MantananceAppV1.Services.AccountServices
{
    public interface IAccountServices
    {
        Task<bool> LoginAsync(LoginVM vM);
        Task<(bool IsSuccess, IEnumerable<string> Errors)> RegisterAsync(RegisterVM vm);
        Task LogoutAsync();
    }
}
