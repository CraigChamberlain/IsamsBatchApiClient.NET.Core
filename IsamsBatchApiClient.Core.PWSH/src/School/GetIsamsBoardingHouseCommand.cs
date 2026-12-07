using IsamsBatchApiClient.Core.DTO.Filters;
using IsamsBatchApiClient.Core.Model.SchoolManager;
using System.Management.Automation;

namespace IsamsBatchApiClient.Core.PWSH.Commands
{
    [Cmdlet(VerbsCommon.Get, "IsamsBoardingHouse")]
    [OutputType(typeof(House))]
    public class GetIsamsBoardingHouseCommand : GetIsamsCommand
    {
        protected override Method Method => Method.School_GetBoardingHouses;
        protected override void ProcessRecord()
        {   
            WriteObject(_isams.SchoolManager.BoardingHouses, true);
            base.ProcessRecord();
        }
    }
}