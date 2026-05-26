namespace DDD_Architecture.Shared.BussinessException
{
    public class InvalidStateException: BussinessException
    {
        public InvalidStateException(string message) : base(message) { }
    }
}
