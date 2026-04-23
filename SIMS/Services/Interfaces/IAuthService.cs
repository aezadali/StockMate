using System.Collections.Generic;
using SIMS.Models;

namespace SIMS.Services.Interfaces
{
    public interface IAuthService
    {
        User Login(string username, string password);
        void RegisterUser(string username, string password, string role);
        List<User> GetAllShopkeepers();
        void DeleteUser(int id);
    }
}
