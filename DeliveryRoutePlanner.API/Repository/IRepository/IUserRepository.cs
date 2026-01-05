using DeliveryRoutePlanner.API.Models;

namespace DeliveryRoutePlanner.API.Repository.IRepository
{
    public interface IUserRepository
    {
        User GetByEmail(string email);
        void Add(User user);
        void Save();
    }
}
