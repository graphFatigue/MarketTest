namespace MarketTest.DAL.Entities
{
    public class Bill
    {
        public int Id { get; set; }
        public int Number { get; set; }
        public decimal TotalSum { get; set; }
        public DateTime CheckoutDate { get; set; }
        public int ClientId { get; set; }
        public virtual Client Client { get; set; }
        public virtual ICollection<BillItem> BillItems { get; set; } = new List<BillItem>();
    }
}
