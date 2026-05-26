namespace DDD_Architecture.Domain.Repository
{
    public class AuctionTypeRepository
    {
        protected static DddarchitectureContext _db;

        public AuctionTypeRepository(DddarchitectureContext db)
        {
            _db = db;
        }

        public void Create(AuctionType model)
        {
            _db.AuctionType.Add(model);
        }
    }
}
