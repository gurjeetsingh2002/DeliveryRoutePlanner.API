using DeliveryRoutePlanner.API.Models;

namespace DeliveryRoutePlanner.API.Services.Interface
{
    public interface IJwtService
    {
        string GenerateToken(User user);
    }
}
