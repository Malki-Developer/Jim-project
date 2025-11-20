using Jim_Project.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace jim.Core.Services
{
    public interface ICustomerServise
    {
        public List<Customer> GetCustomer();
        public Customer GetById(int id);
    }
}
