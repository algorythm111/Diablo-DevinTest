using System.Collections.Generic;

namespace EM.DTO.Companies
{
    public class PortfolioPageSettingsDTO
    {
        public bool ShowAllCanceledGrants { get; set; }
        public bool ShowAllRepricedGrants { get; set; }
        public bool ShowLongShares { get; set; }
        public bool ShowWarrants { get; set; }
        public bool ShowReviewEstimatedTaxes { get; set; }
        public bool ShowFMVPortfolioInDetailsSummary { get; set; }
        public bool ShowTerminationDetailsOnGrantDetailsView { get; set; }
    }
}
