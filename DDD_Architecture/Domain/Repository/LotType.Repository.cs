using DDD_Architecture.Shared.BussinessException;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace DDD_Architecture.Domain.Repository
{
    public class LotTypeRepository
    {
        protected DddarchitectureContext _db;

        public LotTypeRepository(DddarchitectureContext db)
        {
            _db = db;
        }

        public List<LotType> GetSome()
        {
            return this._db.LotType.ToList();
        }

        public LotType GetById(Guid guid)
        {
            LotType? lotType = _db.LotType.FirstOrDefault(x => x.Id == guid);

            if (lotType == null) 
            {
                throw new NotFoundException("Data not found");
            }

            return lotType;
        }

        public void Create(LotType entity)
        {
            this._db.LotType.Add(entity);
        }

        public void Update(LotType entity)
        {
            this._db.LotType.Update(entity);
        }

        public void Delete(LotType entity)
        {
            this._db.LotType.Remove(entity);
        }
    }
}
