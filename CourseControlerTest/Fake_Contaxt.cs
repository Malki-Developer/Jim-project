
using Jim_Project.Classes;

namespace Jim_Project
{
    public class Fake_Contaxt : IDataContext
    {
        public List<Coures> courses { get; set; }
        public List<Queue> queues { get; set; }
        public List<Customer> customers { get; set; }
        public Fake_Contaxt()
        {

            courses = new List<Coures>() { new Coures(7,"yoga",300),
            new Coures(2, "sport",200), new Coures(9, "pilatis",15000) };
            customers = new List<Customer>() { new Customer(111111111,"tamar","levi","0555556586"),
            new Customer(222222222, "sara", "raz", "0584545200") };
            queues = new List<Queue>() { new Queue(7865,"yoga",true),
            new Queue(3333, "sport",false) };
        }
    }
}
