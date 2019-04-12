using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.CapControls
{
    public static class TransferDataResultExtensions
    {
        public static void AddErrors(this TransferDataResult tdr, List<string> errors)
        {
            tdr.Errors.AddRange(errors);
        }

        public static void AddError(this TransferDataResult tdr, string error)
        {
            tdr.Errors.Add(error);
        }

        public static void AddSharesNotSent(this TransferDataResult tdr, List<SharesNotSent> sharesNotSent)
        {
            tdr.SharesNotSent.AddRange(sharesNotSent);
        }

        public static void AddShare(this TransferDataResult tdr, SharesNotSent share)
        {
            tdr.SharesNotSent.Add(share);
        }

        public static void SetIsUserSA(this TransferDataResult tdr, bool isUserSA)
        {
            tdr.IsUserSA = isUserSA;
        }
    }
}
