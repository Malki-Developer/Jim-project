namespace Jim.Core.Classes
{
    public class Queue
    {
        public Queue(int queueId, string courseName, bool isAvailable)
        {
            QueueId = queueId;
            CourseName = courseName;
            IsAvailable = isAvailable;
        }

        public int QueueId { get; set; }
        public string CourseName { get; set; }
        public DateTime QueueDateTime { get; set; }
        public bool IsAvailable { get; set; }
        public Customer Customer { get; set; }

    }
}
