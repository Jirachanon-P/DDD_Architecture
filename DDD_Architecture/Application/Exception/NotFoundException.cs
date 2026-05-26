namespace DDD_Architecture.Application.Exception
{
    public class NotFoundApplicationException: ApplicationException
    {
        public NotFoundApplicationException(string message, System.Exception? inner = null) : base(message, inner) { }
    }
}
