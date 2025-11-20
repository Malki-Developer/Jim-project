using Jim_Project.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace jim.Core.Repositories
{
    public interface ICustomerRepository
    {
        public List<Customer> GetCustomer();
        public Customer GetById(int id);
    }
}
