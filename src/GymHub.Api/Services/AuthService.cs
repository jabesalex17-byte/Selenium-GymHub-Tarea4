using System.Security.Cryptography;
using System.Text;
using GymHub.Api.DTOs;
using Microsoft.Extensions.Options;

namespace GymHub.Api.Services;

public class AuthOptions
{
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
}

public interface IAuthService
{
    string ValidateCredentials(LoginDto dto);
}

public class AuthService(IOptions<AuthOptions> options) : IAuthService
{
    public string ValidateCredentials(LoginDto dto)
    {
        DtoValidator.ValidateOrThrow(dto);
        var expected = options.Value;
        var okUser = SameText(dto.Username.Trim(), expected.Username);
        var okPassword = SameText(dto.Password, expected.Password);
        if (!(okUser & okPassword)) throw new UnauthorizedException("Usuario o contraseña incorrectos");
        return expected.Username;
    }

    private static bool SameText(string a, string b) =>
        CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(a), Encoding.UTF8.GetBytes(b));
}
