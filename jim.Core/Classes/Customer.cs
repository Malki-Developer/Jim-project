namespace Jim.Core.Classes
{
    public class Customer
    {
        public Customer(int id, string firstName, string lastName, string phone)
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
            Phone = phone;

        }

        public int Id { get; set; } //תעודת זהות
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public CreditCard Credit { get; set; }

        public class CreditCard
        {
            public CreditCard(int creditNumber, int threeDigits, int validity)
            {
                CreditNumber = creditNumber;
                ThreeDigits = threeDigits;
                Validity = validity;
            }

            public int CreditNumber { get; set; }
            public int ThreeDigits { get; set; }
            public int Validity { get; set; }

        }
    }
}
