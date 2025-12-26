using Application.Services;
using Domain.Interfaces;
using Domain.Models;
using Infra.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Data.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly UniversityDBContext _context;
        public UserRepository(UniversityDBContext context)
        {
            _context = context;
        }

        public bool IsExistUser(string email, string password)
        {
            var user = _context.Users.Where(u => u.Email == email).FirstOrDefault();

            if(user == null)
                return false;

            return PasswordHelper.Verify(password, user.Password); ;
        }

        public void AddUser(User user)
        {
            _context.Users.Add(user);
        }

        public bool IsExistEmail(string email)
        {
            return _context.Users.Any(u => u.Email == email);
        }

        public bool IsExistUserName(string userName)
        {
            return _context.Users.Any(n => n.UserName == userName);
        }

        public void SaveChanges()
        {
            _context.SaveChanges();
        }
    }
}
