namespace ExpenseTracker.Domain.Constracts
{
    public class JwtSettings
    {
        public required string Key { get; set; }
        public required string ValidIssuer { get; set; }
        public required string ValidAudience { get; set; }
        public required double Expiry{ get; set; }
    }
}
