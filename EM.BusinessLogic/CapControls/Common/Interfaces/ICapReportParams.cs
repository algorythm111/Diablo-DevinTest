using System;
using EM.BusinessLogic.CapControls.Enum;


namespace EM.BusinessLogic.CapControls.Interfaces
{
    public interface ICapReportParams
    {
        string ReportName { get; set; }
        int? ClientID { set; get; }
        int CapTableVersionID { get; set; }
        Guid? AffiliateGUID { set; get; }
        bool? IsWidget { get; set; }
        Guid? UserID { get; set; }
        int ReportID { get; set; }
        int WidgetID { get; set; }
        int Height { get; }
        int Width { get; }
        void LoadParams();
        bool CheckValidation();
        bool? IsCollapsed { get; set; }
        int SaveParams(bool asNew);
        ReportModes? ReportMode { get; set; }
        int? SelectedClientId { get; set; }
        Guid? SelectedClientGuid { get; set; }
    }
}