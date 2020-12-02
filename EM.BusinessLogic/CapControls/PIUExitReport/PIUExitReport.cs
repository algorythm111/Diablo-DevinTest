using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.CapControls.Interfaces;
using EM.BusinessLogic.com.netsuite.webservices;

namespace EM.BusinessLogic.CapControls
{
    public class PIUExitReport
    {
        public List<string> ColumnHeaders = new List<string>();
        public List<PIUExitDataRow> ReportData = new List<PIUExitDataRow>();
        public Dictionary<string,double> ColumnTotals = new Dictionary<string, double>();

        public PIUExitReport()
        {

        }

        public void LoadReport()
        {   
            LoadColumnHeaders();
            LoadData();
            LoadTotals();
        }

        private void LoadColumnHeaders()
        {
            ColumnHeaders.Add("Name");
            ColumnHeaders.Add("Price Per Share");
            ColumnHeaders.Add("Common 2005 Security");
            ColumnHeaders.Add("Common Common Stock");
            ColumnHeaders.Add("Preferred I love Tacos");
            ColumnHeaders.Add("Time-Based PIUs");
            ColumnHeaders.Add("3x Trigger");
            ColumnHeaders.Add("5x Trigger");
            ColumnHeaders.Add("Performance-Based PIUs");
            ColumnHeaders.Add("Total Issued");
            ColumnHeaders.Add("Common Ownership");
            ColumnHeaders.Add("Common w/ Convertible");
            ColumnHeaders.Add("Ownership at 3x Trigger");
            ColumnHeaders.Add("Ownership at 5x Trigger");
            ColumnHeaders.Add("Ownership w/ Performance PIUs");
        }

        private void LoadData()
        {
            PIUExitDataRow dr;
                
            dr = new PIUExitDataRow("J1061484 smith",true, 183.190002,0,0,183,.08,.0799, 1.236397265
            );
            dr.Common.Add("Common Common Stock",83);
            dr.Preferred.Add("Preferred I love Tacos",100);
            dr.OwnershipAtTrigger.Add("3x Trigger",100);
            dr.VestTrigger.Add("Ownership at 3x Trigger",.0053);
            ReportData.Add(dr);

            dr = new PIUExitDataRow("J1089160 smith N", false, .5, 0, 0, 200, .04591, .00505, .078307111);
            dr.Preferred.Add("Preferred I love Tacos", 100);
            dr.OwnershipAtTrigger.Add("5x Trigger", 150);
            dr.VestTrigger.Add("Ownership at 5x Trigger", .73);
            ReportData.Add(dr);

            dr = new PIUExitDataRow("J195495 smith", false, 0, 0, 0, 1000, .22, .22, .33
            );
            dr.Common.Add("Common Common Stock", 130);
            dr.Preferred.Add("Preferred I love Tacos", 1000);
            dr.OwnershipAtTrigger.Add("3x Trigger", 100);
            dr.VestTrigger.Add("Ownership at 3x Trigger", .0053);
            dr.OwnershipAtTrigger.Add("5x Trigger", 200);
            dr.VestTrigger.Add("Ownership at 5x Trigger", .0398);
            ReportData.Add(dr);

        }

        private void LoadTotals()
        {
            ColumnTotals.Add("Common 2005 Security",100);
            ColumnTotals.Add("Common Common Stock",250);
            ColumnTotals.Add("Preferred I love Tacos",1200);
            ColumnTotals.Add("Time-Based PIUs",0);
            ColumnTotals.Add("3x Trigger",200);
            ColumnTotals.Add("5x Trigger",200);
            ColumnTotals.Add("Performance-Based PIUs",0);
            ColumnTotals.Add("Total Issued",9000);
            ColumnTotals.Add("Common Ownership",100);
            ColumnTotals.Add("Common w/ Convertible",100);
            ColumnTotals.Add("Ownership at 3x Trigger",100);
            ColumnTotals.Add("Ownership at 5x Trigger",100);
            ColumnTotals.Add("Ownership w/ Performance PIUs",100);
        }
    }
}
