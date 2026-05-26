using DDD_Architecture.Domain.Repository;

namespace DDD_Architecture.Domain
{
    public class DatabaseSession : IDisposable
    {
        protected readonly DddarchitectureContext _db;

        public LotTypeRepository LotTypeRepository { get; }

        public AuctionTypeRepository AuctionTypeRepository { get; }

        public DatabaseSession()
        {
            this._db = new DddarchitectureContext();

            this.LotTypeRepository = new LotTypeRepository(_db);

            this.AuctionTypeRepository = new AuctionTypeRepository(_db);
        }

        public void SaveChange()
        {
            _db.SaveChanges();
        }

        public void Dispose()
        {
            _db.Dispose();
        }
    }
}
