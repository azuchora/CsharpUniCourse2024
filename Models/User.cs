using Microsoft.AspNetCore.Identity;

namespace testowy.Models
{
    public class User : IdentityUser
    {
        public List<Portfolio> Portfolios { get; set; } = new List<Portfolio>();
    }
}
