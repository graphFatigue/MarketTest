namespace MarketTest.DAL.Entities
{
    public class BillItem
    {
        public int ProductId { get; set; }
        public virtual Product Product { get; set; }
        public int BillId { get; set; }
        public virtual Bill Bill { get; set; }
        public int Quantity { get; set; }
    }
}
