namespace CINE.APPLICATION.Commons.Bases.Request
{
    public class BaseFiltersRequest: BasePaginationRequest
    {
        public int Id { get; set; }
        public int? NumFilter { get; set; }
        public string? TextFilter { get; set; }
        public string? StateFilter { get; set; }
    }
}
