using System.Collections.Generic;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.CapControls
{
    public static class TransferDataResultExtensions
    {
        [Transaction]
        public static void AddErrors(this TransferDataResult tdr, List<string> errors)
        {
            tdr.Errors.AddRange(errors);
        }

        [Transaction]
        public static void AddError(this TransferDataResult tdr, string error)
        {
            tdr.Errors.Add(error);
        }

        [Transaction]
        public static void AddSharesNotSent(this TransferDataResult tdr, List<SharesNotSent> sharesNotSent)
        {
            tdr.SharesNotSent.AddRange(sharesNotSent);
        }

        [Transaction]
        public static void AddShare(this TransferDataResult tdr, SharesNotSent share)
        {
            tdr.SharesNotSent.Add(share);
        }

        [Transaction]
        public static void SetIsUserSA(this TransferDataResult tdr, bool isUserSA)
        {
            tdr.IsUserSA = isUserSA;
        }
    }
}
