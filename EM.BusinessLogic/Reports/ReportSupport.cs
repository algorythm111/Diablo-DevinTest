using System;
using System.Collections.Generic;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Reports
{
    public class ReportSupport
    {
        public ReportSupport(string stringValue, bool boolValue = false )
        {
            PageVars = new Dictionary<string, string>();

            PrmPlanid = stringValue;
            PrmAwardType = stringValue;
            PrmAwardDates = stringValue;
            PrmPerfCycleDates = stringValue;
            PrmVestDates = stringValue;
            PrmGranteeName = stringValue;
            PrmGrantStatus = stringValue;
            PrmDepartment = stringValue;
            PrmTitle = stringValue;
            PrmAwardLabel = stringValue;
            PrmGrantee = stringValue;
            PrmAcctStandard = stringValue;
            PrmTwoClass = stringValue;
            PrmBranch = stringValue;
            PrmSection = stringValue;
            PrmCountry = stringValue;
            PrmState = stringValue;
            PrmExperienceGroup = stringValue;
            PrmSampleFrequency = stringValue;
            PrmTaxEntity = stringValue;
            PrmSubsidiary = stringValue;
            
            PrmPriceRange = stringValue;
            PrmEquityholderCode = stringValue;
            PrmEmployeeStatus = stringValue;
            PrmEmployeeStatus1 = stringValue;
            PrmForfeitPercent = stringValue;
            PrmHypoMarketPrice = stringValue;
            PrmTaxRate = stringValue;
            PrmDivEquivPayType = stringValue;
            PrmDivEquivPayDate = stringValue;
            PrmNoActivityAwards = stringValue;
            PrmAsofDate = stringValue;

            BlnMultiDepartment = boolValue;
            BlnMultiTitle = boolValue;
            BlnMultiAwardLabel = boolValue;
            BlnMultiGrantee = boolValue;
            BlnMultiBranch = boolValue;
            BlnMultiSection = boolValue;
            BlnMultiCountry = boolValue;
            BlnMultiState = boolValue;
            BlnMultiExperienceGroup = boolValue;
            BlnMultiSubsidiary = boolValue;
            BlnMultiTaxEntity = boolValue;
            BlnMultiAwardType = boolValue;
            BlnMultiPlan = boolValue;
            BlnSummaryOnly = boolValue;
            BlnPriceRange = boolValue;
            BlnEquityholderCode = boolValue;
            BlnMultiIssueType = boolValue;
            BlnMultiSecurityStatus = boolValue;
            BlnMultiGrantStatus = boolValue;
        }

        public Dictionary<string, string> PageVars { get; set; }

        public string PrmPlanid { get; set; }
        public string PrmAwardType { get; set; }
        public string PrmAwardDates { get; set; }
        public string PrmPerfCycleDates { get; set; }
        public string PrmVestDates { get; set; }
        public string PrmGranteeName { get; set; }
        public string PrmGrantStatus { get; set; }
        public string PrmDepartment { get; set; }
        public string PrmTitle { get; set; }
        public string PrmAwardLabel { get; set; }
        public string PrmGrantee { get; set; }
        public string PrmAcctStandard { get; set; }
        public string PrmTwoClass { get; set; }
        public string PrmBranch { get; set; }
        public string PrmSection { get; set; }
        public string PrmCountry { get; set; }
        public string PrmState { get; set; }
        public string PrmExperienceGroup { get; set; }
        public string PrmSampleFrequency { get; set; }
        public string PrmTaxEntity { get; set; }
        public string PrmSubsidiary { get; set; }
                      
        public string PrmPriceRange { get; set; }
        public string PrmEquityholderCode { get; set; }
        public string PrmEmployeeStatus { get; set; }  
        public string PrmEmployeeStatus1 { get; set; }
        public string PrmForfeitPercent { get; set; }
        public string PrmHypoMarketPrice { get; set; }
        public string PrmTaxRate { get; set; }
        public string PrmDivEquivPayType { get; set; }
        public string PrmDivEquivPayDate { get; set; }
        public string PrmNoActivityAwards { get; set; }
        public string PrmAsofDate { get; set; }

        public bool BlnMultiDepartment { get; set; }
        public bool BlnMultiTitle { get; set; }
        public bool BlnMultiAwardLabel { get; set; }
        public bool BlnMultiGrantee { get; set; }
        public bool BlnMultiBranch { get; set; }
        public bool BlnMultiSection { get; set; }
        public bool BlnMultiCountry { get; set; }
        public bool BlnMultiState { get; set; }
        public bool BlnMultiExperienceGroup { get; set; }
        public bool BlnMultiSubsidiary { get; set; }
        public bool BlnMultiTaxEntity { get; set; }
        public bool BlnMultiAwardType { get; set; }
        public bool BlnMultiPlan { get; set; }
        public bool BlnSummaryOnly { get; set; }
        public bool BlnPriceRange { get; set; }
        public bool BlnEquityholderCode { get; set; }
        public bool BlnMultiIssueType { get; set; }
        public bool BlnMultiSecurityStatus { get; set; }
        public bool BlnMultiGrantStatus { get; set; }

        public string StrReportCode { get; set; }

        [Transaction]
        public void UpdateWithFilter(string filterName, bool isMultiselect)
        {
            switch (filterName)
            {
                case "PlanAwardDates":
                    PrmPlanid = "Y";
                    break;
                case "VestDateRange":
                    PrmVestDates = "Y";
                    break;
                case "PerfDateRange":
                    PrmPerfCycleDates = "Y";
                    break;
                case "EquityholderCd":
                    PrmEquityholderCode = "Y";
                    break;
                case "ForfeitPercent":
                    PrmForfeitPercent = "Y";
                    break;
                case "TaxRate":
                    PrmTaxRate = "Y";
                    break;
                case "DivEqPayDate":
                    PrmDivEquivPayDate = "Y";
                    break;
                case "HypoMarketPrice":
                    PrmHypoMarketPrice = "Y";
                    break;
                case "AsOfDate":
                    PrmAsofDate = "Y";
                    break;
                case "PriceRange":
                    BlnPriceRange = true;
                    break;
                case "NoActivityAwds":
                    PrmNoActivityAwards = "Y";
                    break;
                case "EmployeeStatus":
                    PrmEmployeeStatus = "Y";
                    break;
                case "EmployeeStatus1":
                    PrmEmployeeStatus1 = "Y";
                    break;
                case "DivEqPayType":
                    PrmDivEquivPayType = "Y";
                    break;
                case "Department":
                    PrmDepartment = "Y";
                    BlnMultiDepartment = isMultiselect;
                    break;
                case "Title":
                    PrmTitle = "Y";
                    BlnMultiTitle = isMultiselect;
                    break;
                case "AwardLabel":
                    PrmAwardLabel = "Y";
                    BlnMultiAwardLabel = isMultiselect;
                    break;
                case "Grantee":
                    PrmGrantee = "Y";
                    BlnMultiGrantee = isMultiselect;
                    break;
                case "Branch":
                    PrmBranch = "Y";
                    BlnMultiBranch = isMultiselect;
                    break;
                case "Section":
                    PrmSection = "Y";
                    BlnMultiSection = isMultiselect;
                    break;
                case "Country":
                    PrmCountry = "Y";
                    BlnMultiCountry = isMultiselect;
                    break;
                case "State":
                    PrmState = "Y";
                    BlnMultiState = isMultiselect;
                    break;
                case "ExperienceGroup":
                    PrmExperienceGroup = "Y";
                    BlnMultiExperienceGroup = isMultiselect;
                    break;
                case "Subsidiary":
                    PrmSubsidiary = "Y";
                    BlnMultiSubsidiary = isMultiselect;
                    break;
                case "TaxEntity":
                    PrmTaxEntity = "Y";
                    BlnMultiTaxEntity = isMultiselect;
                    break;
                case "GrantStatus":
                    PrmGrantStatus = "Y";
                    BlnMultiGrantStatus = isMultiselect;
                    break;
                case "AwardType":
                    PrmAwardType = "Y";
                    BlnMultiAwardType = isMultiselect;
                    break;
                case "PlanName":
                    PrmPlanid = "Y";
                    BlnMultiPlan = isMultiselect;
                    break;
                case "SecurityStatus":
                    BlnMultiSecurityStatus = isMultiselect;
                    break;
                case "SampleFrequency":
                    PrmSampleFrequency = "Y";
                    break;
            }
        }

        [Transaction]
        public string GetSqlForParameter()
        {
            var sql = "";
            var outkey = "";
            if (PrmPlanid.Equals("Y", StringComparison.CurrentCultureIgnoreCase))
                sql += "  and (planid in (select paramid from EMS_REPORT_XML_Params where PARAMCODE = 'PlanName'))  ";

            if (PrmAwardType.Equals("Y", StringComparison.CurrentCultureIgnoreCase))
                sql += "  and (OptionTypeCode in (select paramvalue from EMS_REPORT_XML_Params where PARAMCODE = 'AwardType'))  ";

            if (PrmAwardDates.Equals("Y", StringComparison.CurrentCultureIgnoreCase))
                sql += "  and ((awarddate >= (select PARAMFROMDATE from EMS_REPORT_XML_Params where PARAMCODE = 'AwardDates')) AND (awarddate <= (select PARAMTODATE from EMS_REPORT_XML_Params where PARAMCODE = 'AwardDates')))  ";

            #region PAGEVARS

            var i = 0;

            if (PageVars.TryGetValue("gname", out outkey) && !String.IsNullOrEmpty(outkey))
                sql +=
                    "  and (lower(name) like (select '%'||lower(trim(paramvalue))||'%' from EMS_REPORT_XML_Params where PARAMCODE = 'GranteeName'))  ";

            if (!String.IsNullOrEmpty(outkey))
            {
                if (PageVars.TryGetValue("gtype", out outkey) && outkey != "-1")
                {
                    sql += " and (";
                    if (outkey.IndexOf("E") > -1)
                    {
                        sql += " (nvl(namedexecutive,'N')='Y') ";
                        i += 1;
                    }
                    if (outkey.IndexOf("D") > -1)
                    {
                        sql += i > 0 ? " or" : "";
                        sql += " (nvl(director,'N')='Y') ";
                        i += 1;
                    }
                    if (outkey.IndexOf("I") > -1)
                    {
                        sql += i > 0 ? " or" : "";
                        sql += " (nvl(insider,'N')='Y') ";
                        i += 1;
                    }
                    if (outkey.IndexOf("O") > -1)
                    {
                        sql += i > 0 ? " or" : "";
                        sql += " (nvl(officerflag,'N')='Y') ";
                        i += 1;
                    }
                    if (outkey.IndexOf("R") > -1)
                    {
                        sql += i > 0 ? " or" : "";
                        sql += " ((relationshiptocompanycode='E') ";
                        sql += "  and (nvl(namedexecutive,'N')='N') ";
                        sql += "  and (nvl(director,'N')='N') ";
                        sql += "  and (nvl(insider,'N')='N') ";
                        sql += "  and (nvl(officerflag,'N')='N')) ";
                        i += 1;
                    }
                    if (outkey.IndexOf("N") > -1)
                    {
                        sql += i > 0 ? " or" : "";
                        sql += " (relationshiptocompanycode='N') ";
                        i += 1;
                    }
                    sql += " ) ";
                }
            }

            #endregion

            if (PrmDepartment.Equals("Y", StringComparison.CurrentCultureIgnoreCase) )
                sql += "  and (deptid in (select paramid from EMS_REPORT_XML_Params where PARAMCODE = 'Department'))  ";
            if (PrmTitle.Equals("Y", StringComparison.CurrentCultureIgnoreCase) )
                sql += "  and (titleid in (select paramid from EMS_REPORT_XML_Params where PARAMCODE = 'Title'))  ";
            if (PrmBranch.Equals("Y", StringComparison.CurrentCultureIgnoreCase) )
                sql += "  and (branchid in (select paramid from EMS_REPORT_XML_Params where PARAMCODE = 'Branch'))  ";
            if (PrmSection.Equals("Y", StringComparison.CurrentCultureIgnoreCase) )
                sql += "  and (sectionid in (select paramid from EMS_REPORT_XML_Params where PARAMCODE = 'Section'))  ";
            if (PrmCountry.Equals("Y", StringComparison.CurrentCultureIgnoreCase) )
                sql += "  and (countryid in (select paramvalue from EMS_REPORT_XML_Params where PARAMCODE = 'Country'))  ";
            if (PrmState.Equals("Y", StringComparison.CurrentCultureIgnoreCase) )
                sql += "  and (stateid in (select paramvalue from EMS_REPORT_XML_Params where PARAMCODE = 'State'))  ";
            if (PrmExperienceGroup.Equals("Y", StringComparison.CurrentCultureIgnoreCase) )
                sql += "  and (experiencegroupid in (select paramid from EMS_REPORT_XML_Params where PARAMCODE = 'ExperienceGroup'))  ";
            if (PrmSubsidiary.Equals("Y", StringComparison.CurrentCultureIgnoreCase) )
                sql += "  and (subsidiaryid in (select paramid from EMS_REPORT_XML_Params where PARAMCODE = 'Subsidiary'))  ";
            if (PrmTaxEntity.Equals("Y", StringComparison.CurrentCultureIgnoreCase) )
                sql += "  and (taxentityid in (select paramvalue from EMS_REPORT_XML_Params where PARAMCODE = 'TaxEntity'))  ";
            if (PrmAwardLabel.Equals("Y", StringComparison.CurrentCultureIgnoreCase) )
                sql += "  and (grantorawardid in (select grantorawardid from ems_award_label, ems_report_xml_params where paramid = lookupid and lower(paramcode)='awardlabel'))  ";

            if (PageVars.TryGetValue("eqhcode", out outkey) && !String.IsNullOrEmpty(outkey))
                sql += "  and (lower(equityholdercode) = (select lower(trim(paramvalue)) from EMS_REPORT_XML_Params where PARAMCODE = 'EquityholderCd'))  ";

            return sql;
        }
    }
}
