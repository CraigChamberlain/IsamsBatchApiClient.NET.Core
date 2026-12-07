using static IsamsBatchApiClient.Core.DTO.Filters.Method;

namespace IsamsBatchApiClient.Core.Requests
{
    public partial class RequestFactory
    {
        public Filters CreateHumanResources_GetCurrentStaffRequest()
        {
            return new Filters(HumanResources_GetCurrentStaff);
        }
    }
}
