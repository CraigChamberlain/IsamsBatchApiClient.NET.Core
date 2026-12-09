using IsamsBatchApiClient.Core.Services;
using System.Management.Automation;

namespace IsamsBatchApiClient.Core.PWSH.Commands
{
    [Cmdlet("Connect", "Isams")]
    public class ConnectIsamsCommand: ConnectIsamsCommandGeneric<ModuleState, OAuthHttpServices>
    {      
        protected override ModuleState InintState()
        {
            var oAuthDataService = OAuthHttpServices.AsyncCreateServices(IsamsInstance, ClientId, ClientSecret).Result;

            return new ModuleState(oAuthDataService);
        }
    }

    
}

