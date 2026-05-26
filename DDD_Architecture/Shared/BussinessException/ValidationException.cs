namespace DDD_Architecture.Shared.BussinessException
{
    public class ValidationException: BussinessException
    {
        public ValidationException(string message) : base(message) { }
    }
}
