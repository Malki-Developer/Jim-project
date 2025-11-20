using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace jim.Data.Repositories
{
    public class CustomerRepository
    {
        private readonly DataContex contex;
        public CustomerRepository(DataContex _contex)
        {
            this.contex = _contex;
        }
        public List<Customer> GetCustomers()
        {
            return contex.Customers;
        }
        public Customer GetById(int id)
        {
            return contex.Customers.Find(c => c.Id == id);
        }
    }
}
