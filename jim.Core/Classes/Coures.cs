namespace Jim.Core.Classes
{
    public class Coures
    {
        public Coures(int courseId, string courseName, int price)
        {
            CourseId = courseId;
            CourseName = courseName;
            Price = price;
        }

        public int CourseId { get; set; }//קוד קורס
        public string CourseName { get; set; }
        public string CourseDetails { get; set; }
        public int Price { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
    }
}
