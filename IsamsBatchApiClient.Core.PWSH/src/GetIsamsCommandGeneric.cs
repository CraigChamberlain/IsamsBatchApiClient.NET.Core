using System;
using System.Management.Automation;

namespace IsamsBatchApiClient.Core.PWSH.Commands
{
    public abstract class GetIsamsCommandGeneric<TCollection, TFilterMethod, TModuleState> : PSCmdlet
        where TModuleState : ModuleState
    {
        protected virtual TFilterMethod Method { get; set; }
        protected virtual TCollection Isams { get; set; }

        protected TModuleState State { get; set; }
        protected TModuleState GetState()
        {
            return Util.GetModuleState<TModuleState>(SessionState);
        }
        protected abstract TCollection GetResult();


        protected override void BeginProcessing()
        {
            State = GetState();

            try
            {
               
               if(State is null || State.OAuthHttpServices is null){
                        var e = new Exception("Use Connect-Isams before other Cmdlets");
                        ThrowTerminatingError(new ErrorRecord(e, e.Message, 0, State));
                    }
                else {
                    Isams = GetResult();
                }
                    
                if (Isams is null)
                {
                    var e = new Exception("Error returning result from API, root is null");
                    ThrowTerminatingError(new ErrorRecord(e, e.Message, 0, State));
                }

            }
            catch (Exception e) {

                WriteError(new ErrorRecord(e,"UnknownError",0, State));
            }
    
            base.BeginProcessing();
        }
    }
}

