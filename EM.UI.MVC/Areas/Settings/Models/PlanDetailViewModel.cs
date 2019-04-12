namespace EM.UI.MVC.Areas.Settings.Models
{
    public class PlanDetailViewModel
    {
        public string PlanName { get; set; }
        public bool IsDraft { get; set; }

        public PlanDetailViewModel()
        {
            PlanName = "New Plan";
            IsDraft = true;
        }

    }
}