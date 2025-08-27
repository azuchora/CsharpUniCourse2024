using testowy.Models;

namespace testowy.Interfaces
{
    public interface ITokenService
    {
        string CreateToken(User user);
    }
}
