using Final_project.Core.Models;
using Final_project.Core.Repository;
using Final_project.Core.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_project.Infra.Service
{
    public class UsersService : IUsersService
    {
        private readonly IUsersRepository usersRepository;

        public UsersService(IUsersRepository _usersRepository)
        {
            usersRepository = _usersRepository;
        }

        public List<User> GetAllUser()
        {
            return usersRepository.GetAllUser();
        }

        public void CreateUser(User user)
        {
            user.UserPasswordHash = BCrypt.Net.BCrypt.HashPassword(
                user.UserPasswordHash
            );

            usersRepository.CreateUser(user);
        }

        public void UpdateUser(User user)
        {
            if (!string.IsNullOrWhiteSpace(user.UserPasswordHash))
            {
                user.UserPasswordHash = BCrypt.Net.BCrypt.HashPassword(
                    user.UserPasswordHash
                );
            }

            usersRepository.UpdateUser(user);
        }

        public void DeleteUser(int id)
        {
            usersRepository.DeleteUser(id);
        }

        public User GetUserById(int id)
        {
            return usersRepository.GetUserById(id);
        }
        public User Login(LoginModel login)
        {
            var user = usersRepository.Login(login.UserEmail);

            if (user == null)
                return null;

            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(
                login.UserPassword,
                user.UserPasswordHash
            );

            if (!isPasswordValid)
                return null;

            return user;
        }
    }
}