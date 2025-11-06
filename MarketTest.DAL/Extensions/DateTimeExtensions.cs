namespace MarketTest.DAL.Extensions
{
    public static class DateTimeExtensions
    {
        public static DateTime SetKindUtc(this DateTime dateTime) =>
            DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
    }
}
