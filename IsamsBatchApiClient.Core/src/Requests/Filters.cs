using System.Collections.Generic;
using IsamsBatchApiClient.Core.DTO.Filters;

namespace IsamsBatchApiClient.Core.Requests
{
    public class Filters
    {
        public Filters()
        {
        }

        public Filters(Method method)
        {
            this.MethodsToRun = new List<Method> { method };
        }

        public List<Method>? MethodsToRun { get; set; }
    }
}