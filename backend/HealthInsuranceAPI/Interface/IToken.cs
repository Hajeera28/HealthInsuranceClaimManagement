using HealthInsuranceAPI.Models;

namespace HealthInsuranceAPI.Interface
{
    public interface IToken
    {
        public string GenerateToken(User user);
    }
}
