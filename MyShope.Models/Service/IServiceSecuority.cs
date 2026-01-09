using MyShope.Models.DTOModels;
using MyShope.Models.models;
using MyShope.Models.ModelVM;

namespace MyShope.Models.Service
{
    public interface IServiceSecuority
    {
        Task<AuthModel> RegisterAsync(RegisterDto register);
        Task<AuthModel> LoginAsync(LoginSecority Login);
        Task<string>AddRoleAsync(AddToRole addToRole);

        Task<string> EditProfile(RegisterDto register, string? USerId);
    }
}
