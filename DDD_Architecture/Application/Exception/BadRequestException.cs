namespace DDD_Architecture.Application.Exception
{
    public class BadRequestApplicationException: ApplicationException
    {
        public BadRequestApplicationException(string message, System.Exception? inner = null): base(message, inner)
        { }
    }
}
