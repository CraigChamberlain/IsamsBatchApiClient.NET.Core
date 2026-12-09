using System.Management.Automation;

namespace IsamsBatchApiClient.Core.PWSH.Commands
{
    public abstract class ConnectIsamsCommandGeneric<TModuleState, TOAuthHttpServices> : PSCmdlet
        where TModuleState : ModuleState
    {      
        
        [Parameter(Mandatory = true, Position = 0)]
        public string IsamsInstance { get; set; }

        [Parameter(Mandatory = true, Position = 1)]
        public string ClientId { get; set; }

        [Parameter(Mandatory = true, Position = 2)]
        public string ClientSecret { get; set; }
        protected TModuleState State { get; set; }

        protected TOAuthHttpServices OAuthDataService { get; set; }

        protected abstract TModuleState InintState();
        protected TModuleState GetState()
        { 
            return Util.GetModuleState<TModuleState>(SessionState);
        }

        protected override void BeginProcessing()
        {

            State = GetState();

            if(State is not null && State.OAuthHttpServices is not null){
                State.OAuthHttpServices.DisposeAsync().AsTask().Wait();
            }

            State = InintState();

            Util.SetModuleState(SessionState, State);

            base.BeginProcessing();
        }

    }

    
}

