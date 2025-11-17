using POS.Core.Entities;
using System.Threading.Tasks;

namespace POS.Application.Interfaces.Services
{
    public interface IAuthService
    {
        User CurrentUser { get; }
        Task<User> LoginAsync(string username, string password);
    }
}
