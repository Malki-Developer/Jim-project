using Jim_Project.Classes;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Jim_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        readonly IDataContext dataContext;
        public CustomerController(IDataContext c)
        {
            dataContext = c;
        }
        // GET: api/<CustomerController>
        [HttpGet]
        public IEnumerable<Customer> Get()
        {
            return dataContext.customers;
        }

        // GET api/<CustomerController>/5
        [HttpGet("{id}")]
        public Customer Get(int id)
        {
            var index= dataContext.customers.FindIndex(x => x.Id==id);
            return dataContext.customers[index];
        }

        // POST api/<CustomerController>
        [HttpPost]
        public void Post([FromBody] Customer customer)
        {
            dataContext.customers.Add(customer);
        }

        // PUT api/<CustomerController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] Customer value)
        {
            var index= dataContext.customers.FindIndex(e => e.Id == id);
            dataContext.customers[index].FirstName=value.FirstName;
            dataContext.customers[index].LastName=value.LastName;
            dataContext.customers[index].Phone=value.Phone;
            dataContext.customers[index].Email=value.Email;
            dataContext.customers[index].Address=value.Address;
            dataContext.customers[index].Credit=value.Credit;   
        }

        // DELETE api/<CustomerController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            var index = dataContext.customers.FindIndex(e => e.Id == id);
            var x = dataContext.customers[index];
            dataContext.customers.Remove(x);
        }
    }
}
