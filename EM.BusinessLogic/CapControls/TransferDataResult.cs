using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.CapControls
{
    public class TransferDataResult : ITransferDataResult
    {
        public bool HasErrors => Errors.Count > 0;
        public bool HasSharesNotSent => SharesNotSent.Count > 0;
        public bool IsUserSA { get; set; }
        public List<string> Errors { get; set; }
        public List<SharesNotSent> SharesNotSent { get; set; }

        public TransferDataResult()
        {
            IsUserSA = false;
            Errors = new List<string>();
            SharesNotSent = new List<SharesNotSent>();
        }
    }
}
