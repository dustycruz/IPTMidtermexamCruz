using System.Transactions;

namespace IPTMidtermexam.Model.Domain
{
    public class Customer
    {
        public int CustomerID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsDeleted { get; set; } = false;

        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}
