namespace ExpenseTracker.Domain.Constracts
{
    public class ErrorResponse
    {
        public required string Title { get; set; }
        public required int StatusCode { get; set; }
        public  string ? Message { get; set; }
    }
}
