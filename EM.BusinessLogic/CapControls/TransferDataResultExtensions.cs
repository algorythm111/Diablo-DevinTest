using System.Collections.Generic;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.CapControls
{
    public static class TransferDataResultExtensions
    {
        [Trace]
        public static void AddErrors(this TransferDataResult tdr, List<string> errors)
        {
            tdr.Errors.AddRange(errors);
        }

        [Trace]
        public static void AddError(this TransferDataResult tdr, string error)
        {
            tdr.Errors.Add(error);
        }

        [Trace]
        public static void AddSharesNotSent(this TransferDataResult tdr, List<SharesNotSent> sharesNotSent)
        {
            tdr.SharesNotSent.AddRange(sharesNotSent);
        }

        [Trace]
        public static void AddShare(this TransferDataResult tdr, SharesNotSent share)
        {
            tdr.SharesNotSent.Add(share);
        }

        [Trace]
        public static void SetIsUserSA(this TransferDataResult tdr, bool isUserSA)
        {
            tdr.IsUserSA = isUserSA;
        }
    }
}
