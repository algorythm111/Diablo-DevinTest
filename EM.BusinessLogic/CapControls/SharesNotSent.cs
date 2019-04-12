using System;

namespace EM.BusinessLogic.CapControls
{
    public class SharesNotSent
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
