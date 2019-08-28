namespace EM.BusinessLogic.Reports
{
    public class ReportFilterItem
    {
        public string Id { get; set; }
        public string Value { get; set; }
        public bool IsSelected { get; set; }

        //Added by Shravan 27-Dec-18 for report builder
        public int SortOrder { get; set; }
    }
}
