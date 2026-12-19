using Final_project.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_project.Core.Service
{
    public interface IUsersService
    {
        List<User> GetAllUser();

        void CreateUser(User user);

        void UpdateUser(User user);

        void DeleteUser(int id);

        User GetUserById(int id);


        User Login(LoginModel login);


    }
}