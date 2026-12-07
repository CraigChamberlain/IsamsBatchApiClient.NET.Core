using static IsamsBatchApiClient.Core.DTO.Filters.Method;

namespace IsamsBatchApiClient.Core.Requests
{
    public partial class RequestFactory
    {
        public Filters CreatePupil_GetCurrentPupilsRequest()
        {
            return new Filters(Pupil_GetCurrentPupils);
        }

        public Filters CreatePupil_GetSiblingsRequest()
        {
            return new Filters(Pupil_GetSiblings);
        }
    }
}
