using IsamsBatchApiClient.Core.DTO.Filters;
using IsamsBatchApiClient.Core.Collections;
using IsamsBatchApiClient.Core.Services;

namespace IsamsBatchApiClient.Core.PWSH.Commands
{
    public abstract class GetIsamsCommand : GetIsamsCommandGeneric<Isams, Method, ModuleState>
    {
        protected override Isams GetResult() { return State.OAuthHttpServices.MethodRequestAsync(Method).Result; }
           
    }
}

