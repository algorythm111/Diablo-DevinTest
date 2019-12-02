using EM.DTO.LongShares;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.LongShares
{
    public class LongSharesForSalePptResponse : LongSharesPptResponse
    {
        public LongSharesOrderSettingsDto OrderSettings { get; set; }
    }
}
