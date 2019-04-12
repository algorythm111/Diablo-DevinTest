using EM.BusinessLogic.Interfaces.Results;
using NUnit.Framework;
using System.Diagnostics;
using System.Linq;

namespace EM.Tests.UI.TestBase
{
    public static class ISaveResultExtensions
    {
        [DebuggerStepThrough]
        public static T CheckSuccess<T>(this T result) where T : ISaveResult
        {
            if (!result.Successful)
                throw new ApiRequestException(string.Join("; ", result.Errors));
            return result;
        }

        public static int CreatedId<T>(this T result) where T : ISaveResult
        {
            return result.CheckSuccess().CreatedIds.Single();
        }
    }
}
