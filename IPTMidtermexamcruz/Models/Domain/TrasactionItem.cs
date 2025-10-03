namespace IPTMidtermexam.Model.Domain
{
    public class TransactionItem
    {
        public int TransactionItemID { get; set; }
        public int Quantity { get; set; }
        public decimal Subtotal { get; set; }

        public int TransactionID { get; set; }
        public Transaction Transaction { get; set; } = default!;

        public int ProductID { get; set; }
        public Product Product { get; set; } = default!;
    }
}
