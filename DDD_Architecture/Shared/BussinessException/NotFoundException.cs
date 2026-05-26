namespace DDD_Architecture.Shared.BussinessException
{
    public class NotFoundException: BussinessException
    {
        public NotFoundException(string message) : base(message) { }
    }
}
