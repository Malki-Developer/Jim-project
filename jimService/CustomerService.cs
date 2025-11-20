using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace jim.Service
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository customerRepository;
        public CustomerService(ICustomerRepository _customerRepository)
        {
            this.customerRepository = _customerRepository;
        }
        public List<Customer> GetCustomers()
        {
            return customerRepository.GetCustomers();
        }
        public Customer GetById(int id)
        {
            return customerRepository.GetById(id);
        }
    }
}
