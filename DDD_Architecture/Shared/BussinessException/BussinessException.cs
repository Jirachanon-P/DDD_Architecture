namespace DDD_Architecture.Shared.BussinessException
{
    public class BussinessException: Exception
    {
        protected BussinessException(string message) : base(message) { }
    }
}
