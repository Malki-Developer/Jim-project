using Jim_Project.Classes;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Jim_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QueueController : ControllerBase
    {
        readonly IDataContext dataContext;
        public QueueController(IDataContext c)
        {
            dataContext=c;
        }
        // GET: api/<QueueController>
        [HttpGet]
        public IEnumerable<Queue> Get()
        {
            return dataContext.queues;
        }

        // GET api/<QueueController>/5
        [HttpGet("{id}")]
        public Queue Get(int id)
        {
            var index = dataContext.queues.FindIndex(x => x.QueueId == id);
            return dataContext.queues[index];
        }

        // POST api/<QueueController>
        [HttpPost]
        public void Post([FromBody] Queue value)
        {
            dataContext.queues.Add(value);
        }

        // PUT api/<QueueController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] Queue value)
        {
            var index = dataContext.queues.FindIndex(x => x.QueueId == id);
            dataContext.queues[index].CourseName = value.CourseName;
            dataContext.queues[index].IsAvailable = value.IsAvailable;


        }

        // DELETE api/<QueueController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            var index = dataContext.queues.FindIndex(x => x.QueueId == id);
            var x= dataContext.queues[index];
            dataContext.queues.Remove(x);
        }
    }
}
