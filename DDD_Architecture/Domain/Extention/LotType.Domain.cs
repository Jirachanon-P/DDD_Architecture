using DDD_Architecture.Shared.Result;

namespace DDD_Architecture.Domain
{
    public partial class LotType
    {
        public LotType()
        {
            this.Id = Guid.NewGuid();
        }

        public LotType(string Name): this()
        {
            this.Name = Name;
        }

        public Result Create()
        {
            using DatabaseSession session = new DatabaseSession();

            session.LotTypeRepository.Create(this);

            session.SaveChange();

            return Result<LotType>.Ok(this);
        }

        public LotType Update()
        {
            using DatabaseSession session = new DatabaseSession();

            session.LotTypeRepository.Update(this);

            session.SaveChange();

            return this;
        }

        public LotType Delete()
        {
            using DatabaseSession session = new DatabaseSession();

            session.LotTypeRepository.Delete(this);

            session.SaveChange();

            return this;
        }
    }
}
