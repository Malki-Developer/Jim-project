namespace jim.Data
{
    public class DataContex
    {
        public List<Customer> Customers { get; set; }
        public List<Course> Courses { get; set; }
        public List<Queue> Queues { get; set; }

        public DataContext()
        {
            Customers = new List<Customer> { new Customer { Id = 1, FirstName = "Chana", LastName="ooo",Phone= "0526485952" } };
            Courses = new List<Course> { new Course { CourseId = 2, CourseName = "Chana", Price=17 } };
            Queues = new List<Queue> { new Queue { QueueId = 3, CourseName = "Chana",IsAvailable=true } };
        }


    }
}
