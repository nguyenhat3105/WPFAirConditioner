using AirCon.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirCon.DAL.Repositories
{
    public class UserRepo
    {
        private AirConditionerShop2024DbContext context = new();

        public StaffMember? GetUser(string email, string password)
        {
            
                var user = context.StaffMembers
                    .FirstOrDefault(u => u.EmailAddress.Trim().ToLower() == email.Trim().ToLower() && u.Password == password);
                return user;
            
        }
    }
}
