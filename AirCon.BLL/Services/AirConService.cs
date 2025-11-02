using AirCon.DAL.Models;
using AirCon.DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirCon.BLL.Services
{
    public class AirConService
    {
        private AirConRepo repo = new();

        public List<AirConditioner> getAll()
        {
            return repo.getAll();
        }

        public AirConditioner create(AirConditioner ac)
        {
            return repo.create(ac);
        }
        public void update(AirConditioner ac)
        {
            repo.update(ac);
        }
        public void delete(int airConditionerId)
        {
            repo.delete(airConditionerId);
        }

    }
}
