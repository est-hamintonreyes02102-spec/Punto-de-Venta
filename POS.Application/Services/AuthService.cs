using POS.Application.Interfaces;
using POS.Application.Interfaces.Services;
using POS.Core.Entities;
using System.Linq;
using System.Threading.Tasks;

namespace POS.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        public User CurrentUser { get; private set; }

        public AuthService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<User> LoginAsync(string username, string password)
        {
            var users = await _unitOfWork.Users.FindAsync(u => u.Username == username);
            var user = users.FirstOrDefault();

            if (user != null && BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            {
                CurrentUser = user;
                return user;
            }

            return null;
        }
    }
}
