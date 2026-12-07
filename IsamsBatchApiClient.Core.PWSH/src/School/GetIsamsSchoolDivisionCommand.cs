using IsamsBatchApiClient.Core.DTO.Filters;
using IsamsBatchApiClient.Core.Model.SchoolManager;
using System.Management.Automation;

namespace IsamsBatchApiClient.Core.PWSH.Commands
{
    [Cmdlet(VerbsCommon.Get, "IsamsSchoolDivision")]
    [OutputType(typeof(SchoolDivision))]
    public class GetIsamsSchoolDivisionCommand : GetIsamsCommand
    {
        protected override Method Method => Method.School_GetSchoolDivisions;
        protected override void ProcessRecord()
        {   
            WriteObject(_isams.SchoolManager.SchoolDivisions, true);
            base.ProcessRecord();
        }
    }
}