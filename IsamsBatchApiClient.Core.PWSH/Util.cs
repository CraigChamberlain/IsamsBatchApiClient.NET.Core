using System.Management.Automation;

namespace IsamsBatchApiClient.Core.PWSH
{
    public static class Util
    {
        public static T GetModuleState<T>(SessionState sessionState)
        {
            return (T)sessionState.PSVariable.GetValue(Commands.Constants.stateVariable);
        }

        public static void SetModuleState(SessionState sessionState, object newState)
        {
            sessionState.PSVariable.Set(Commands.Constants.stateVariable, newState);
        }

        
    }
}
