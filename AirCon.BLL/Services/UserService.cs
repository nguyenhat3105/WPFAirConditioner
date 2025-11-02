using AirCon.DAL.Models;
using AirCon.DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirCon.BLL.Services
{
    public class UserService
    {
        private UserRepo userRepo = new UserRepo();
        public StaffMember? AuthenticateUser(string email, string password)
        {
            return userRepo.GetUser(email, password);
        }
    }
}
