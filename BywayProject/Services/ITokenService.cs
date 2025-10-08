using BywayProject.Models;

namespace BywayProject.Services
{
    public interface ITokenService
    {
        string CreateToken(ApplicationUser user, IList<string> roles);

    }
}
