using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using EM.BusinessLogic.CapControls.Enum;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.CapControls.Common
{
    public class SeriesIssueLeadInvestorMapping
    {
        private Dictionary<int, List<LeadInvestor>> _securitySeriesMapping;
        private Dictionary<SecurityMacTypes, List<LeadInvestor>> _securityMacTypeMapping;

        public SeriesIssueLeadInvestorMapping()
        {
            _securityMacTypeMapping = new Dictionary<SecurityMacTypes, List<LeadInvestor>>();
            _securitySeriesMapping = new Dictionary<int, List<LeadInvestor>>();
        }
        public SeriesIssueLeadInvestorMapping(DataSet results)
            : this()
        {
            BuildMappings(results);
        }

        //[Transaction]
        //public string GetLeadInvestorString(int? securitySeriesId, SecurityMacTypes? macType)
        //{
        //    if (securitySeriesId.HasValue && _securitySeriesMapping.ContainsKey(securitySeriesId.Value))
        //        return String.Join("; ", _securitySeriesMapping[securitySeriesId.Value].Select(i => i.Name).ToList());
        //    else if (macType.HasValue && _securityMacTypeMapping.ContainsKey(macType.Value))
        //        return string.Join("; ", _securityMacTypeMapping[macType.Value].Select(i => i.Name).ToList());
        //    else
        //        return " ";
        //} //GetLeadInvestorString

        //[Transaction]
        //public List<LeadInvestor> GetLeadInvestors(int? securitySeriesId, SecurityMacTypes? macType)
        //{
        //    if (securitySeriesId.HasValue && _securitySeriesMapping.ContainsKey(securitySeriesId.Value))
        //        return _securitySeriesMapping[securitySeriesId.Value];
        //    else if (macType.HasValue && _securityMacTypeMapping.ContainsKey(macType.Value))
        //        return _securityMacTypeMapping[macType.Value];
        //    else
        //        return new List<LeadInvestor>();
        //} //GetLeadInvesetors

        [Trace]
        private void BuildMappings(DataSet results)
        {
            if (results.Tables.Count > 1 && results.Tables[0].Rows.Count > 0)
            {
                DataRow[] rows = null;
                int securitySeriesId;
                SecurityMacTypes macType;
                foreach (DataRow row in results.Tables[0].Rows)
                {
                    securitySeriesId = Convert.ToInt32(row["securitySeriesId"]);
                    rows = results.Tables[2].Select("securitySeriesId = " + securitySeriesId.ToString());
                    _securitySeriesMapping.Add(securitySeriesId, GetHolders(rows));
                } //foreach DataRow

                foreach (DataRow row in results.Tables[1].Rows)
                {
                    macType = (SecurityMacTypes)Convert.ToByte(row["securityIssueMacroTypeID"]);
                    if (macType == SecurityMacTypes.Warrant)
                        rows = results.Tables[2].Select("isCommonWarrant = 1 AND securityIssueMacroTypeId = " + ((int)macType).ToString());
                    else
                        rows = results.Tables[2].Select("securityIssueMacroTypeId = " + ((int)macType).ToString());

                    _securityMacTypeMapping.Add(macType, GetHolders(rows));
                } //foreach DataRow
            }
        } //BuildMappings

        [Trace]
        private List<LeadInvestor> GetHolders(DataRow[] rows)
        {
            List<LeadInvestor> issueHolders = new List<LeadInvestor>();
            foreach (DataRow holderRow in rows)
            {
                LeadInvestor li = new LeadInvestor();
                li.Name = holderRow["issueHolder"].ToString();
                li.InvestorID = holderRow["investorID"].ToString();
                if (!issueHolders.Exists(ih => ih.Name == li.Name))
                    issueHolders.Add(li);
            }
            return issueHolders;
        } //GetHolders
    } //class

} //namespace