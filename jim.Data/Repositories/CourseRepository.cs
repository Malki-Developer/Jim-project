using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace jim.Data.Repositories
{
    public class CourseRepository
    {
        private readonly DataContex contex;
        public CourseRepository(DataContex _contex)
        {
            this.contex = _contex;
        }
        public List<Course> GetCourse()
        {
            return contex.Courses;
        }
        public Course GetById(int id)
        {
            return contex.Courses.Find(c => c.Id == id);
        }
    }
}
