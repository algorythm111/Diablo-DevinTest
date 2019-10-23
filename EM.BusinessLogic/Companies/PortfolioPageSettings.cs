using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Companies
{
    public class PortfolioPageSettings
    {
        // Portfolio Page Settings
        public bool ShowAllCanceledGrants { get; set; }
        public bool ShowAllRepricedGrants { get; set; }
        public bool ShowLongShares { get; set; }
        public bool ShowWarrants { get; set; }
        public bool ShowReviewEstimatedTaxes { get; set; }

        public PortfolioPageSettings()
        { }

        public PortfolioPageSettings(bool showCancelledGrants, bool showRepricedGrants, bool showLongShares, bool showWarrants)
        {
            ShowAllCanceledGrants = showCancelledGrants;
            ShowAllRepricedGrants = showRepricedGrants;
            ShowLongShares = showLongShares;
            ShowWarrants = showWarrants;
        }

    }
}
