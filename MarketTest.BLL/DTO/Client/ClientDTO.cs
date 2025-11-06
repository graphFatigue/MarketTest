namespace MarketTest.BLL.DTO.Client
{
    public class ClientDTO
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Patronymic { get; set; }
        public DateOnly LastPurchaseDate { get; set; }
    }
}
