using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using EM.BusinessLogic.Interfaces.Results;

namespace EM.Tests.Core.WebApi
{
    public static class ISaveResultExtensions
    {
        [DebuggerStepThrough]
        public static T CheckSuccess<T>(this T result) where T : ISaveResult
        {
            if (!result.Successful)
                throw new ApiRequestException(string.Join((string) "; ", (IEnumerable<string>) result.Errors));
            return result;
        }

        public static int CreatedId<T>(this T result) where T : ISaveResult
        {
            return Enumerable.Single<int>(CheckSuccess(result).CreatedIds);
        }
    }
}
