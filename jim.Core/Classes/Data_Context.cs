namespace Jim.Core.Classes
{
    public class Data_Context : IDataContext
    {
        public List<Coures> courses { get; set; }

        public Data_Context()
        {
            courses = new List<Coures>() { new Coures(1,"yoga",150),
            new Coures(2, "sport",200), new Coures(3, "pilatis",300) };
            customers = new List<Customer>() { new Customer(314582652,"tamar","levi","0526897451"),
            new Customer(311234652, "sara", "raz", "0526897123") };
            queues = new List<Queue>() { new Queue(123,"yoga",true),
            new Queue(456, "sport",false) };
        }
        public List<Queue> queues { get; set; }
        public List<Customer> customers { get; set; }

    }
}
