using System.Management.Automation;

namespace IsamsBatchApiClient.Core.PWSH.Commands
{
    [Cmdlet("Disconnect", "Isams")]
    public class DisconnectIsamsCommand : PSCmdlet
    {
        protected override void BeginProcessing()
        {
            var state = Util.GetModuleState<ModuleState>(SessionState);

            if(state.OAuthHttpServices is not null){
                state.OAuthHttpServices.DisposeAsync().AsTask().Wait();
            }

            SessionState.PSVariable.Remove(Constants.stateVariable);

            base.BeginProcessing();
        }
    }
}

