using DeliveryRoutePlanner.API.Data;
using DeliveryRoutePlanner.API.Models;
using DeliveryRoutePlanner.API.Repository.IRepository;

namespace DeliveryRoutePlanner.API.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public User GetByEmail(string email)
        {
            return _context.Users.FirstOrDefault(x => x.Email == email);
        }

        public void Add(User user)
        {
            _context.Users.Add(user);
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
