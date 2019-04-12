using System.Collections.Generic;
using EM.DTO.Plans;

namespace EM.UI.MVC.Areas.Settings.Models
{
    public class PlanIndexViewModel
    {
        public List<StockIncentivePlanDTO> Plans { get; set; }

        public PlanIndexViewModel()
        {
            Plans = new List<StockIncentivePlanDTO>();
        }
    }
}