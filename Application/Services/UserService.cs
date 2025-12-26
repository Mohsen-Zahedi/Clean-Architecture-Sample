using Application.Interfaces;
using Application.ViewModels;
using Domain.Interfaces;
using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public CheckUser CheckUser(string username, string email)
        {
            bool usernameValidation = _userRepository.IsExistUserName(username);
            bool emailValidation = _userRepository.IsExistEmail(email.Trim().ToLower());

            if(!usernameValidation && !emailValidation)
                return ViewModels.CheckUser.Ok;

            else if(!usernameValidation && emailValidation)
                return ViewModels.CheckUser.EmailNotValid;

            else if (usernameValidation && !emailValidation)
                return ViewModels.CheckUser.UserNameNotValid;

            return ViewModels.CheckUser.UserNameAndEmailNotValid;
        }

        public int RegisterUser(User user)
        {
            _userRepository.AddUser(user);
            _userRepository.SaveChanges();
            return user.Id;
        }

        public bool IsExistUser(string email, string password)
        {
            return _userRepository.IsExistUser(email.Trim().ToLower(), password);
        }
    }
}
