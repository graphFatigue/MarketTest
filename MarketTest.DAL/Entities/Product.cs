namespace MarketTest.DAL.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Article { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public virtual ICollection<BillItem> BillItems { get; set; } = new List<BillItem>();
    }
}
