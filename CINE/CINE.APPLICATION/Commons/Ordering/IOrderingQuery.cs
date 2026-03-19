using CINE.APPLICATION.Commons.Bases.Request;

namespace CINE.APPLICATION.Commons.Ordering
{
    public interface IOrderingQuery
    {
        IQueryable<TDTO> Ordering<TDTO>(BasePaginationRequest request, IQueryable<TDTO> queryable, bool pagination = false)
            where TDTO : class;
    }
}
