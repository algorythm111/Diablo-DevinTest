using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.CapControls
{
    public class SharesNotSentDTO
    {
        public string categoryName { get; set; }
        public string recordKeyInfo { get; set; }
        public string joinId { get; set; }
        public string errorDescr { get; set; }
        public decimal? sharesImpacted { get; set; }

        public void AddError(string error)
        {
            this.errorDescr = error;
        }
    }
}
