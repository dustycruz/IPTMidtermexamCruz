namespace IPTMidtermexam.Model.Domain
{
    public class Transaction
    {
        public int TransactionID { get; set; }
        public int? CustomerID { get; set; }
        public Customer Customer { get; set; }

        public DateTime TransactionDate { get; set; }
        public decimal TotalAmount { get; set; }

        // 👇 Add this property for soft delete
        public bool IsDeleted { get; set; } = false;

        public ICollection<TransactionItem> TransactionItems { get; set; }
    }
}
