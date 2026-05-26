namespace DDD_Architecture.Application.Exception
{
    public class ApplicationException: System.Exception
    {
        protected ApplicationException(string message, System.Exception? inner = null): base(message, inner)
        {
        }
    }
}
