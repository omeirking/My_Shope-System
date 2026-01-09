using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

using Microsoft.IdentityModel.Tokens;
using myshop.Utilities;
using MyShope.Models.DTOModels;
using MyShope.Models.models;
using MyShope.Models.ModelVM;
using MyShope.Models.Service;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MyShop.DataAccess.ServiceImp
{
    public class ServiceRegister : IServiceSecuority
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _RoleManager;
        private readonly JWT _jwt;
        

        public ServiceRegister(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> RoleManager,IOptions<JWT> jwt)
        {
            _userManager = userManager;
            _RoleManager = RoleManager;
            _jwt = jwt.Value;
          
          
        }

  
   

        public async Task<AuthModel> RegisterAsync(RegisterDto register)
        {

            if (await _userManager.FindByEmailAsync(register.Email) is not null)
                return new AuthModel { Message = "the email is already exist" };
           
            var user = new ApplicationUser
            {
                FirstName = register.FirstName,
                LastName = register.LastName,
                Email = register.Email,
                UserName = register.UserName,
                Address =register.Address,
                City = register.City,
                Phone = register.Phone
            };
            var result = await _userManager.CreateAsync(user, register.Password);
            if (!result.Succeeded)
            {
                var errors = "";
                foreach (var error in result.Errors)
                {
                    errors += error.Description;
                }
                return new AuthModel { Message = errors };

            }

            await _userManager.AddToRoleAsync(user, ConstProp.CoustmerRole);
            var jwtsecuritytoken = await CreateJwtToken(user);

            return new AuthModel {

                Email = user.Email,
                IsAuthenticated = true,
                Username = user.UserName,
                ExpiresOn = jwtsecuritytoken.ValidTo,
                Roles = new List<string>{"User"},
                Token = new JwtSecurityTokenHandler().WriteToken(jwtsecuritytoken)
            
            };


        }

        public async Task<string> AddRoleAsync(AddToRole addToRole)
        {
            var user = await _userManager.FindByIdAsync(addToRole.UserId);
            if(user is null)
            {
                return "Role is invalid or User Id";
            }
            if (!await _RoleManager.RoleExistsAsync(addToRole.RoleName))
                return "Role is invalid or User Id";

            if (await _userManager.IsInRoleAsync(user, addToRole.RoleName))
                return "USer Already assign to This Role ";

            var Result = await _userManager.AddToRoleAsync(user, ConstProp.CoustmerRole);
            return Result.Succeeded ? string.Empty:"Somthing went wrong";
          
        }

        public async Task<AuthModel> LoginAsync(LoginSecority Login)
        {
            var authModel = new AuthModel();
            var user = await _userManager.FindByEmailAsync(Login.Email);
            if (user == null|| !await _userManager.CheckPasswordAsync(user,Login.Password))
            {
                authModel.Message = "the email or password is wrong";
                return authModel;
            }
            var jwtsecuritytoken = await CreateJwtToken(user);
            var userROles = await _userManager.GetRolesAsync(user);

            authModel.Email = user.Email;
            authModel.IsAuthenticated = true;
            authModel.Username = user.UserName;
            authModel.ExpiresOn = jwtsecuritytoken.ValidTo;
            authModel.Roles = userROles.ToList();
            authModel.Token = new JwtSecurityTokenHandler().WriteToken(jwtsecuritytoken);
            return  authModel;
        }


        private async Task<JwtSecurityToken> CreateJwtToken(ApplicationUser user)
        {
            var userClaims = await _userManager.GetClaimsAsync(user);
            var roles = await _userManager.GetRolesAsync(user);
            var roleClaims = new List<Claim>();

            foreach (var role in roles)
                roleClaims.Add(new Claim("roles", role));

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.UserName),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim("uid", user.Id)
            }
            .Union(userClaims)
            .Union(roleClaims);

            var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
            var signingCredentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);

            var jwtSecurityToken = new JwtSecurityToken(
                issuer: _jwt.Issuer,
                audience: _jwt.Audience,
                claims: claims,
                expires: DateTime.Now.AddDays(_jwt.DurationInDays),
                signingCredentials: signingCredentials);

            return jwtSecurityToken;
        }

        public async Task<string> EditProfile(RegisterDto register,string ? UserId)
        {
           
            if (UserId is null)
            {
                return  "User Not Uthorize";
            }

            var user = await _userManager.FindByIdAsync(UserId);
            if(user is null)
            {
                return $"User has this {UserId} Not Found";
            }
            user.PhoneNumber = register.Phone;
            user.Address = register.Address;
            user.City = register.City;
            user.FirstName = register.FirstName;
            user.LastName = register.LastName;
            user.UserName = register.UserName;
            user.Email = register.Email;
            user.PasswordHash = register.Password;

            return "User PRofile has updated";


        }
    }
}
