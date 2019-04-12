using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.CapControls
{
    public interface ITransferDataResult
    {
        bool HasErrors { get; }
        bool HasSharesNotSent { get; }
        bool IsUserSA { get; set; }
        List<string> Errors { get; set; }
        List<SharesNotSent> SharesNotSent { get; set; }
    }
}
