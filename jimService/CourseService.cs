namespace jimService
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository courseRepository;
        public CourseService(ICourseRepository _courseRepository)
        {
            this.courseRepository = _courseRepository;
        }
        public List<Course> GetCourses()
        {
            return courseRepository.GetCourses();
        }
        public Course GetById(int id)
        {
            return courseRepository.GetById(id);
        }
    }
}
