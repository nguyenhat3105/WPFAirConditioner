using AirCon.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirCon.DAL.Repositories
{
    public class AirConRepo
    {
        private AirConditionerShop2024DbContext context = new();

        public List<AirConditioner> getAll()
        {
            return context.AirConditioners.Include("Supplier").ToList();
        }

        public AirConditioner create(AirConditioner ac)
        {
            context.AirConditioners.Add(ac);
            context.SaveChanges();
            return ac;
        }
        public void update(AirConditioner ac) {
            context.AirConditioners.Update(ac);
            context.SaveChanges();
        }

        public void delete(int airConditionerId)
        {
            var ac = context.AirConditioners.Find(airConditionerId);
            if (ac != null)
            {
                context.AirConditioners.Remove(ac);
                context.SaveChanges();
            }
        }
    }
}
