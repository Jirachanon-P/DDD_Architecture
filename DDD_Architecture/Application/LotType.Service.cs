using DDD_Architecture.Application.Exception;
using DDD_Architecture.Domain;
using DDD_Architecture.Shared.BussinessException;
using DDD_Architecture.Shared.Result;

namespace DDD_Architecture.Application
{
    public class LotTypeService
    {
        public Result<List<LotType>> GetSome()
        {
            try
            {
                using DatabaseSession session = new DatabaseSession();

                return Result<List<LotType>>.Ok(
                    session.LotTypeRepository.GetSome()
                );
            }
            catch (System.Exception ex)
            {
                Console.WriteLine(ex);

                return Result<List<LotType>>.Fail("Unable to retrive data");
            }
        }

        public Result<LotType> GetEach(Guid id)
        {
            try
            {
                using DatabaseSession session = new DatabaseSession();

                LotType? lotType = session.LotTypeRepository.GetById(id);

                return Result<LotType>.Ok(lotType);
            }
            catch (NotFoundException ex)
            {
                throw new NotFoundApplicationException("Data not found", ex);
            }
            catch (System.Exception ex)
            {
                Console.WriteLine(ex);

                return Result<LotType>.Fail("Unable to retrive data");
            }
        }

        public Result<LotType> Create(LotType model)
        {
            try
            {
                model.Create();
                return Result<LotType>.Ok(model);
            }
            catch (System.Exception ex)
            {
                Console.WriteLine(ex);

                return Result<LotType>.Fail("Unable to create");
            }
        }

        public Result<LotType> Update(LotType model)
        {
            try
            {
                model.Update();
                return Result<LotType>.Ok(model);
            }
            catch (System.Exception ex)
            {
                Console.WriteLine(ex);

                return Result<LotType>.Fail("Unable to update");
            }
        }

        public Result<LotType> Delete(LotType model)
        {
            try
            {
                model.Delete();
                return Result<LotType>.Ok(model);
            }
            catch (System.Exception ex)
            {
                Console.WriteLine(ex);

                return Result<LotType>.Fail("Unable to delete");
            }
        }
    }
}
