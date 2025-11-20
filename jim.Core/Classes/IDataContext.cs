namespace Jim.Core.Classes
{
    public interface IDataContext
    {
        public List<Coures> courses { get; set; }
        public List<Queue> queues { get; set; }
        public List<Customer> customers { get; set; }

    }
}
