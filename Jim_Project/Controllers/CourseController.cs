using Jim_Project.Classes;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Jim_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase

    {
       readonly IDataContext dataContext;
        public CourseController(IDataContext c)
        {
            dataContext = c;
        }

        // GET: api/<CourseController>
        [HttpGet]
        public IEnumerable<Coures> Get()
        {
            return dataContext.courses;
        }

        // GET api/<CourseController>/5
        [HttpGet("{id}")]
        public ActionResult Get(int id)
        {
            var index= dataContext.courses.FindIndex(x => x.CourseId == id);
            if(index!=null)
            {
                return Ok(dataContext.courses[index]);
            }
            return NotFound();
        }

        // POST api/<CourseController>
        [HttpPost]
        public void Post([FromBody] Coures value)
        {
            dataContext.courses.Add(value);
        }

        // PUT api/<CourseController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] Coures value)
        {
            var index = dataContext.courses.FindIndex(x => x.CourseId == id);

            dataContext.courses[index].CourseName=value.CourseName;
            dataContext.courses[index].Price = value.Price;
        }

        // DELETE api/<CourseController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            var index = dataContext.courses.FindIndex(x => x.CourseId == id);
            dataContext.courses.RemoveAt(index);
        }
    }
}
