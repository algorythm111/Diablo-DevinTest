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

        public PortfolioPageSettings()
        { }

        public PortfolioPageSettings(bool showCancelledGrants, bool showRepricedGrants)
        {
            ShowAllCanceledGrants = showCancelledGrants;
            ShowAllRepricedGrants = showRepricedGrants;
        }

    }
}
