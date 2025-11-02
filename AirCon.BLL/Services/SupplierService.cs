using AirCon.DAL.Models;
using AirCon.DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirCon.BLL.Services
{
    public class SupplierService
    {
        private SupplierRepo supplierRepo = new();

        public List<SupplierCompany> getAll()
        {
            return supplierRepo.getAllSupplier();
        }
    }
}
