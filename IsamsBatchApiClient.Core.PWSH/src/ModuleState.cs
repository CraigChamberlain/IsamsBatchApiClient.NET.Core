using IsamsBatchApiClient.Core.Services;
using System.Management.Automation;

namespace IsamsBatchApiClient.Core.PWSH { 
    public class ModuleState {

            public OAuthHttpServices OAuthHttpServices { get; }

            public ModuleState(
                OAuthHttpServices oAuthDataService
            )
            {
                OAuthHttpServices = oAuthDataService;
            }
    }
}