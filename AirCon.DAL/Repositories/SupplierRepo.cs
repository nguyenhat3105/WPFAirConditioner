using AirCon.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirCon.DAL.Repositories
{
    public class SupplierRepo
    {
        private AirConditionerShop2024DbContext context = new();

        public List<SupplierCompany> getAllSupplier()
        {
            return context.SupplierCompanies.ToList();
        }
    }
}
