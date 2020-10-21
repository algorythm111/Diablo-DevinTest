namespace EM.BusinessLogic.CapControls
{
//    using System;
//    using System.ComponentModel;
//    using System.Drawing;
//    using System.Windows.Forms;
////    using Telerik.Reporting;
////    using Telerik.Reporting.Drawing;
////    using CapControls.Common;
//    using System.Collections.Generic;
//    using System.Data;
//  //  using CapControls.Reports;
////    using CapControls.Interfaces;
//    using EM.BusinessLogic.CapControls.Common;
//    using EM.BusinessLogic.CapControls.Interfaces;
//    /// <summary>
//    /// Summary description for BreakPointsRpt.
//    /// </summary>
//    public partial class BreakPointsRpt : ReportBase, ICapReport
//    {
//        private BreakPointsParams internalParams;
//        private BreakPointsData data;
//        private DataTable dt;

//        ICapReportParams ICapReport.reportParams
//        {
//            get
//            {
//                return internalParams;
//            }
//            set
//            {
//                internalParams = (BreakPointsParams)value;
//            }
//        }

//        public BreakPointsRpt()
//        {
//            //
//            // Required for telerik Reporting designer support
//            //
//            InitializeComponent();
//            this.CreateHeaderPanel(pnlHeader);
//            this.CreateFooterPanel(pnlFooter);
//        }

//        private void BreakPointsRpt_NeedDataSource(object sender, EventArgs e)
//        {
//            new CurrencyHelper().SetThreadCultureCurrency(internalParams.ClientInfo.ClientCurrencyInfo);
//            // Get data object
//            data = new BreakPointsData(internalParams, true);

//            ApplyFilterSort();

//            // Setup header
//            this.PopulateHeaderPanel(pnlHeader, internalParams.ClientInfo.ClientName, internalParams.ReportTitle, internalParams.ClientInfo.ClientLogo);
//            this.PopulateFooterPanel(pnlFooter, internalParams.ClientInfo.CopyrightText);
//        }

//        private void ApplyFilterSort()
//        {
//            string filterQ = (internalParams.DetailFilter != null) ? internalParams.DetailFilter.GetSQLQuery() : "";
//            string sortQ = (internalParams.DetailSort != null) ? internalParams.DetailSort.GetSQLQuery() : "";
//            int top = (internalParams.DetailSort != null) ? internalParams.DetailSort.topRowCount : 0;

//            dt = (filterQ != "" || sortQ != "") ? DataTableHelper.ConvertDataRows(data.Results.Select(filterQ, sortQ), data.Results.Clone(), top) : data.Results;
//        }

//        private void tblSummary_NeedDataSource(object sender, EventArgs e)
//        {
//            // Grab the tbl and report
//            Telerik.Reporting.Processing.Table tbl = (Telerik.Reporting.Processing.Table)sender;
//            Telerik.Reporting.Processing.Report report = (Telerik.Reporting.Processing.Report)tbl.Report;

//            // Set the table datasource
//            tbl.DataSource = dt;
//        }

//        public void RefreshData()
//        {
//        }
//        public object reportData { get; set; }

//        private void tblDetail_NeedDataSource(object sender, EventArgs e)
//        {
//            // Grab the tbl and report
//            Telerik.Reporting.Processing.Table tbl = (Telerik.Reporting.Processing.Table)sender;

//            // Set the table datasource
//            tbl.DataSource = dt;
//        }
//    }
}