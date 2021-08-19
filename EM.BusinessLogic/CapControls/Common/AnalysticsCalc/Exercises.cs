using System;
using System.Collections.Generic;
using System.Data;
using EM.BusinessLogic.CapControls.Enum;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.CapControls.Common
{
    [Serializable]
    public class Exercises
    {
        public Dictionary<string, Exercise> BaseList { get; set; }
        public Dictionary<decimal, Exercise> ExerciseList { get; set; }
        public Dictionary<decimal, Exercise> OptionAggListWorking { get; set; }
        public Dictionary<string, Exercise> OptionAggListFull { get; set; }
        public Dictionary<string, Exercise> OptionAggListSeries { get; set; }
        public Dictionary<string, decimal> OptionAggListSeriesTotal { get; set; }
        public Dictionary<string, Exercise> WarAggListSeries { get; set; }
        public Dictionary<string, Exercise> SarAggListSeries { get; set; }
        public Dictionary<string, Exercise> ConAggListSeries { get; set; }
        public Dictionary<decimal, Exercise> WarrantAggListWorking { get; set; }
        public Dictionary<string, Exercise> WarrantPrefAggList { get; set; }
        public Dictionary<string, Exercise> DebtPrefAggList { get; set; }
        public Dictionary<string, Exercise> DebtPrefAggListFromTo { get; set; }
        public Dictionary<decimal, Exercise> SARSAggListWorking { get; set; }
        public Dictionary<decimal, Exercise> DebtAggListWorking { get; set; }
        public SortedList<decimal, decimal> DeltaList { get; set; }
        public Dictionary<string, Decimal> AggSeriesPrice;
        public Dictionary<string, Decimal> AggSeriesShares;

        public decimal TotalProceedsFromOptWar { get; set; }
        public decimal TotalProceedsFromOptInclude { get; set; }
        public decimal TotalProceedsFromWarInclude { get; set; }
        public decimal TotalProceedsFromWarPrefInclude { get; set; }
        public decimal TotalProceedsFromConInclude { get; set; }
        public decimal TotalSharesFromOpt { get; set; }
        public decimal TotalSharesFromWar { get; set; }
        public decimal TotalSharesFromWarPref { get; set; }
        public decimal TotalSharesFromCon { get; set; }
        public decimal TotalSharesFromConPref { get; set; }
        public decimal TotalProceedsFromSAR { get; set; }
        public decimal TotalAmountSars { get; set; }
        public decimal TotalProceedsFromConDebt { get; set; }
        public decimal TotalOptWarExercisedIntoCommon { get; set; }
        public decimal TotalConDebtIntoCommon { get; set; }
        public decimal TotalConDebtToPay { get; set; }
        public decimal FinalPrice { get; set; }
        public decimal TotalConDebtConverted { get; set; }
        public decimal TotalConDebtUnconverted { get; set; }
        public decimal TotalSarsPayoutInclude { get; set; }

        private int clientID;
        private DateTime closeDate;
        private Adjustments Adjustments;
        public Exercises()
        {
        }
        public Exercises(int curClientID, DateTime curCloseDate, Adjustments adj, DataTable exDT, DataTable debtDT)
        {
            clientID = curClientID;
            closeDate = curCloseDate;
            Adjustments = adj;

            LoadExerciseList(exDT, debtDT);
        }

        [Transaction]
        public string BuildConvertsKey(Exercise e)
        {
            string key = "";
            //            if (CalcLevel == CalcLevels.Series)
            key = e.ConvertsInto.ToString() + "|" + e.Price.ToString();
            //            else
            //                key = e.ConvertsInto.ToString () + "|" + e.Price.ToString() + "|" + e.IssueDate.ToString();

            return key;
        }

        [Transaction]
        public string BuildFromPriceKey(Exercise e)
        {
            string key = "";
            key = e.SeriesID.ToString() + "|" + e.Price.ToString();

            return key;
        }

        [Transaction]
        public void ResetIncludeList()
        {
            foreach (KeyValuePair<decimal, Exercise> v in ExerciseList)
            {
                Exercise e = v.Value;
                e.Include = false;
            }
            foreach (KeyValuePair<decimal, Exercise> v in OptionAggListWorking)
            {
                Exercise e = v.Value;
                e.Include = false;
            }
            foreach (KeyValuePair<string, Exercise> v in OptionAggListFull)
            {
                Exercise e = v.Value;
                e.Include = false;
            }

            foreach (KeyValuePair<decimal, Exercise> v in WarrantAggListWorking)
            {
                Exercise e = v.Value;
                e.Include = false;
            }
            foreach (KeyValuePair<string, Exercise> v in WarrantPrefAggList)
            {
                Exercise e = v.Value;
                e.Include = false;
            }
            foreach (KeyValuePair<decimal, Exercise> v in DebtAggListWorking)
            {
                Exercise e = v.Value;
                e.Include = false;
            }
            foreach (KeyValuePair<string, Exercise> v in DebtPrefAggList)
            {
                Exercise e = v.Value;
                e.Include = false;
            }
            foreach (KeyValuePair<string, Exercise> v in DebtPrefAggListFromTo)
            {
                Exercise e = v.Value;
                e.Include = false;
            }
            foreach (KeyValuePair<decimal, Exercise> v in SARSAggListWorking)
            {
                Exercise e = v.Value;
                e.Include = false;
            }
        }

        [Transaction]
        public void LoadOptionAnalysis(DataTable exDT)
        {

            DataTable dt = exDT;

            BaseList = new Dictionary<string, Exercise>();
            ExerciseList = new Dictionary<decimal, Exercise>();
            OptionAggListWorking = new Dictionary<decimal, Exercise>();
            OptionAggListFull = new Dictionary<string, Exercise>();
            WarrantAggListWorking = new Dictionary<decimal, Exercise>();
            WarrantPrefAggList = new Dictionary<string, Exercise>();
            DebtPrefAggList = new Dictionary<string, Exercise>();
            DebtPrefAggListFromTo = new Dictionary<string, Exercise>();
            SARSAggListWorking = new Dictionary<decimal, Exercise>();
            DebtAggListWorking = new Dictionary<decimal, Exercise>();
            DeltaList = new SortedList<decimal, decimal>();

            foreach (DataRow row in dt.Rows)
            {
                ExerciseTypes exType = ExerciseTypes.Option;

                if ((Convert.ToByte(row["grantType"]) == 7))
                    exType = ExerciseTypes.Option;
                else if ((Convert.ToByte(row["grantType"]) == 8))
                    exType = ExerciseTypes.Warrant;
                else if ((Convert.ToByte(row["grantType"]) == 12))
                    exType = ExerciseTypes.SARS;

                if (!BaseList.ContainsKey(row["issueID"].ToString()))
                {

                    BaseList.Add(row["issueID"].ToString(),
                            new Exercise((row["exercisePrice"] != DBNull.Value) ? (decimal)row["exercisePrice"] : (decimal)0,
                            (decimal)row["numberOfOptions"], exType,
                           (row["NumberOfRights"] != DBNull.Value) ? (decimal)row["NumberOfRights"] : (decimal)0, 0, 0, 0,
                           ((row["WarrantConvertsInto"] != DBNull.Value) ? row["WarrantConvertsInto"].ToString() : null),
                           Convert.ToBoolean(row["WarrantIntoCommon"]),
                           ((row["WarrantIntoSeniority"] != DBNull.Value) ? Convert.ToInt32(row["WarrantIntoSeniority"]) : (int)0), row["WarrantIntoSeriesName"].ToString(),
                           Convert.ToDateTime(row["originalIssueDate"]), Convert.ToInt32(row["InvestorID"]), row["securitySeriesID"].ToString(), row["securitySeriesName"].ToString(), row["clientProvidedID"].ToString(),
                           Convert.ToDecimal(row["unitsIssued"]), Convert.ToDecimal(row["ExPrevious"]),
                           (row["IsAPFApplied"] != DBNull.Value) ? Convert.ToBoolean(row["IsAPFApplied"]) : false,
                           row["AwardType"].ToString(), (row["VestTriggerMultiple"] != DBNull.Value) ? (decimal)row["VestTriggerMultiple"] : (decimal)0
                           , (row["PIUGrantPrice"] != DBNull.Value) ? (decimal)row["PIUGrantPrice"] : (decimal)0));
                }
            }
        }

        [Transaction]
        public void LoadDebtAnalysis(DataTable debtDT)
        {
            DataTable dt = debtDT;

            foreach (DataRow row in dt.Rows)
            {
                ExerciseTypes exType = ExerciseTypes.ConDebt;

                DebtDetail dd = null;
                if (Adjustments.DebtDetail.ContainsKey(row["issueID"].ToString()))
                {
                    dd = Adjustments.DebtDetail[row["issueID"].ToString()];
                }
                else if (Adjustments.DebtDetailPref.ContainsKey(row["issueID"].ToString()))
                {
                    dd = Adjustments.DebtDetailPref[row["issueID"].ToString()];
                }

                if (dd != null)
                {

                    BaseList.Add(row["issueID"].ToString(),
                        new Exercise((decimal)row["convertPPS"], 0, exType, 0, dd.RemainShares, (dd.ConvertsInterestCT) ? dd.OustandingDebtValue : dd.PrincipalFromDebts, dd.OustandingDebtValue,
                                                row["ConvertSeriesID"].ToString(), Convert.ToBoolean(row["DebtIntoCommon"]),
                                                (row["DebtIntoSeniority"] == DBNull.Value) ? 0 : Convert.ToInt32(row["DebtIntoSeniority"]), row["DebtIntoSeriesName"].ToString(),
                                                Convert.ToDateTime(row["originalIssueDate"]), Convert.ToInt32(row["InvestorID"]), row["securitySeriesID"].ToString(),
                                                row["securitySeriesName"].ToString(), row["clientProvidedID"].ToString(),
                                                Convert.ToDecimal(row["unitsIssued"]), Convert.ToDecimal(row["ExPrevious"]), false,
                                                "N/A",0, 0));

                }
            }
            //}
        }

        [Transaction]
        public void AggregateExercise()
        {
            int maxSeniority = 0;
            // Aggregate by price
            foreach (KeyValuePair<string, Exercise> v in BaseList)
            {
                Exercise e = v.Value;
                // We need to exclude warrants into prefered from common list
                if (((e.ExType == ExerciseTypes.Warrant) && (e.ConvertsToCommon)) || ((e.ExType == ExerciseTypes.ConDebt) && (e.ConvertsToCommon)) || ((e.ExType != ExerciseTypes.Warrant) && (e.ExType != ExerciseTypes.ConDebt)))
                {
                    // Add to delta list
                    if (!DeltaList.ContainsKey(e.Price))
                        DeltaList.Add(e.Price, e.Price);

                    if (ExerciseList.ContainsKey(e.Price))
                    {
                        Exercise ex = ExerciseList[e.Price];
                        ex.Shares += e.Shares;
                        ex.Amount += e.Amount;
                        ex.Rights += e.Rights;
                        ex.ConShares += e.ConShares;
                        ex.ConAvailableToConvert += e.ConAvailableToConvert;
                        ex.ConUnconverted += e.ConUnconverted;
                    }
                    else
                        ExerciseList.Add(e.Price, new Exercise(e.Price, e.Shares, ExerciseTypes.Option, e.Rights, e.ConShares,
                            e.ConAvailableToConvert, e.ConUnconverted, null, false, 0, e.ConvertsSeriesName, e.IssueDate, e.InvestorID,
                            e.SeriesID, e.SeriesName, e.ID, e.Issued, e.ExPrevious, e.IsAPFApplied, e.AwardType, e.VestTriggerMultiple, 
                            e.PIUGrantPrice));
                }

                if (e.ExType == ExerciseTypes.Option)
                {                    
                    if (OptionAggListWorking.ContainsKey(e.Price))
                    {
                        OptionAggListWorking[e.Price].Shares += e.Shares;
                        OptionAggListWorking[e.Price].Amount += e.Amount;
                        if (!OptionAggListWorking[e.Price].IsAPFApplied && e.IsAPFApplied)
                        {
                            OptionAggListWorking[e.Price].IsAPFApplied = e.IsAPFApplied;
                        }
                        if(e.VestTriggerMultiple > 1 && !OptionAggListWorking[e.Price].GrantPriceVestTriggerMultiple.ContainsKey(e.Price / e.VestTriggerMultiple))
                        {
                            OptionAggListWorking[e.Price].GrantPriceVestTriggerMultiple.Add(e.Price / e.VestTriggerMultiple, e.VestTriggerMultiple);
                        }

                        if (!OptionAggListFull.ContainsKey(e.SeriesID + "|" + e.Price))
                        {
                            OptionAggListFull.Add(e.SeriesID + "|" + e.Price, e);
                        }
                    }
                    else
                    {
                        Exercise exercise = new Exercise(e.Price, e.Shares, ExerciseTypes.Option, e.Rights, e.ConShares,
                            e.ConAvailableToConvert, e.ConUnconverted, null, false, 0, e.ConvertsSeriesName, e.IssueDate, e.InvestorID,
                            e.SeriesID, e.SeriesName, e.ID, e.Issued, e.ExPrevious, e.IsAPFApplied, e.AwardType, e.VestTriggerMultiple, e.PIUGrantPrice);
                        exercise.GrantPriceVestTriggerMultiple = new Dictionary<decimal, decimal>();
                        if (e.VestTriggerMultiple > 1)
                        {
                            exercise.GrantPriceVestTriggerMultiple.Add(e.Price / e.VestTriggerMultiple, e.VestTriggerMultiple);
                        }
                        OptionAggListWorking.Add(e.Price, exercise);
                        OptionAggListFull.Add(e.SeriesID + "|" + e.Price, exercise);
                    }                       
                }

                else if (e.ExType == ExerciseTypes.Warrant)
                {
                    if (e.ConvertsToCommon)
                    {
                        if (WarrantAggListWorking.ContainsKey(e.Price))
                        {
                            WarrantAggListWorking[e.Price].Shares += e.Shares;
                            WarrantAggListWorking[e.Price].Amount += e.Amount;
                        }
                        else
                            WarrantAggListWorking.Add(e.Price, new Exercise(e.Price, e.Shares, ExerciseTypes.Warrant, e.Rights, e.ConShares,
                                e.ConAvailableToConvert, e.ConUnconverted, null, true, 0, e.ConvertsSeriesName, e.IssueDate, e.InvestorID,
                                e.SeriesID, e.SeriesName, e.ID, e.Issued, e.ExPrevious, e.IsAPFApplied, e.AwardType, e.VestTriggerMultiple, 
                                e.PIUGrantPrice));
                    }
                    else
                    {
                        // Get max seniority
                        if (e.ConvertsSeniority > maxSeniority)
                            maxSeniority = e.ConvertsSeniority;

                        // Build a compound key
                        string key = e.ConvertsInto.ToString() + "|" + e.Price.ToString();
                        //                        key = BuildConvertsKey(e);
                        if (WarrantPrefAggList.ContainsKey(key))
                        {
                            WarrantPrefAggList[key].Shares += e.Shares;
                            WarrantPrefAggList[key].Amount += e.Amount;
                        }
                        else
                            WarrantPrefAggList.Add(key, new Exercise(e.Price, e.Shares, ExerciseTypes.Warrant, e.Rights, e.ConShares,
                                e.ConAvailableToConvert, e.ConUnconverted, e.ConvertsInto, false, e.ConvertsSeniority, e.ConvertsSeriesName, 
                                e.IssueDate, e.InvestorID, e.SeriesID, e.SeriesName, e.ID, e.Issued, e.ExPrevious, e.IsAPFApplied, e.AwardType, 
                                e.VestTriggerMultiple, e.PIUGrantPrice));
                    }
                }
                else if (e.ExType == ExerciseTypes.SARS)
                {
                    //                    string key = BuildKey(e);
                    if (SARSAggListWorking.ContainsKey(e.Price))
                    {
                        SARSAggListWorking[e.Price].Rights += e.Rights;
                    }
                    else
                        SARSAggListWorking.Add(e.Price, new Exercise(e.Price, e.Shares, ExerciseTypes.SARS, e.Rights, e.ConShares, e.ConAvailableToConvert, 
                            e.ConUnconverted, null, false, 0, e.ConvertsSeriesName, e.IssueDate, e.InvestorID, e.SeriesID, e.SeriesName, e.ID, 
                            e.Issued, e.ExPrevious, e.IsAPFApplied, e.AwardType, e.VestTriggerMultiple, e.PIUGrantPrice));
                }
                else if (e.ExType == ExerciseTypes.ConDebt)
                {
                    if (e.ConvertsToCommon)
                    {
                        //                        string key = BuildKey(e);

                        if (DebtAggListWorking.ContainsKey(e.Price))
                        {
                            DebtAggListWorking[e.Price].Shares += e.Shares;
                            DebtAggListWorking[e.Price].Amount += e.Amount;
                            DebtAggListWorking[e.Price].ConShares += e.ConShares;
                            DebtAggListWorking[e.Price].ConProceeds += e.ConProceeds;
                            DebtAggListWorking[e.Price].ConAvailableToConvert += e.ConAvailableToConvert;
                            DebtAggListWorking[e.Price].ConUnconverted += e.ConUnconverted;
                        }
                        else
                            DebtAggListWorking.Add(e.Price, new Exercise(e.Price, e.Shares, ExerciseTypes.ConDebt, e.Rights, e.ConShares, 
                                e.ConAvailableToConvert, e.ConUnconverted, null, false, 0, e.ConvertsSeriesName, e.IssueDate, e.InvestorID, 
                                e.SeriesID, e.SeriesName, e.ID, e.Issued, e.ExPrevious, e.IsAPFApplied, e.AwardType, e.VestTriggerMultiple, 
                                e.PIUGrantPrice));
                    }
                    else
                    {
                        // Get max seniority
                        if (e.ConvertsSeniority > maxSeniority)
                            maxSeniority = e.ConvertsSeniority;

                        // Build a compound key
                        string key = e.ConvertsInto.ToString() + "|" + e.Price.ToString();
                        //                        key = BuildConvertsKey(e);
                        if (DebtPrefAggList.ContainsKey(key))
                        {
                            DebtPrefAggList[key].Shares += e.Shares;
                            DebtPrefAggList[key].Amount += e.Amount;
                            DebtPrefAggList[key].ConShares += e.ConShares;
                            DebtPrefAggList[key].ConProceeds += e.ConProceeds;
                            DebtPrefAggList[key].ConAvailableToConvert += e.ConAvailableToConvert;
                            DebtPrefAggList[key].ConUnconverted += e.ConUnconverted;
                        }
                        else
                            DebtPrefAggList.Add(key, new Exercise(e.Price, e.Shares, ExerciseTypes.Warrant, e.Rights, e.ConShares, 
                                e.ConAvailableToConvert, e.ConUnconverted, e.ConvertsInto, false, e.ConvertsSeniority, e.ConvertsSeriesName, 
                                e.IssueDate, e.InvestorID, e.SeriesID, e.SeriesName, e.ID, e.Issued, e.ExPrevious, e.IsAPFApplied, 
                                e.AwardType, e.VestTriggerMultiple, e.PIUGrantPrice));

                        // Build a compound key
                        key = e.ConvertsInto.ToString() + "|" + e.SeriesID + "|" + e.Price.ToString();
                        //                        key = BuildConvertsKey(e);
                        if (DebtPrefAggListFromTo.ContainsKey(key))
                        {
                            DebtPrefAggListFromTo[key].Shares += e.Shares;
                            DebtPrefAggListFromTo[key].Amount += e.Amount;
                            DebtPrefAggListFromTo[key].ConShares += e.ConShares;
                            DebtPrefAggListFromTo[key].ConProceeds += e.ConProceeds;
                            DebtPrefAggListFromTo[key].ConAvailableToConvert += e.ConAvailableToConvert;
                            DebtPrefAggListFromTo[key].ConUnconverted += e.ConUnconverted;
                        }
                        else
                            DebtPrefAggListFromTo.Add(key, new Exercise(e.Price, e.Shares, ExerciseTypes.Warrant, e.Rights, e.ConShares, 
                                e.ConAvailableToConvert, e.ConUnconverted, e.ConvertsInto, false, e.ConvertsSeniority, e.ConvertsSeriesName, 
                                e.IssueDate, e.InvestorID, e.SeriesID, e.SeriesName, e.ID, e.Issued, e.ExPrevious, e.IsAPFApplied, 
                                e.AwardType, e.VestTriggerMultiple, e.PIUGrantPrice));
                    }
                }
            }
        }

        [Transaction]
        public void LoadExerciseList(DataTable exDT, DataTable debtDT)
        {
            LoadOptionAnalysis(exDT);
            LoadDebtAnalysis(debtDT);
            AggregateExercise();
        }

        [Transaction]
        public void CalculateExerciseTotals(decimal curPPS)
        {
            TotalProceedsFromOptWar = 0;
            TotalProceedsFromOptInclude = 0;
            TotalProceedsFromWarInclude = 0;
            TotalProceedsFromWarPrefInclude = 0;
            TotalProceedsFromConInclude = 0;
            TotalSharesFromOpt = 0;
            TotalSharesFromWar = 0;
            TotalSharesFromCon = 0;
            TotalProceedsFromSAR = 0;
            TotalOptWarExercisedIntoCommon = 0;
            TotalConDebtIntoCommon = 0;
            TotalProceedsFromConDebt = 0;
            TotalConDebtToPay = 0;
            TotalConDebtConverted = 0;
            TotalConDebtUnconverted = 0;
            TotalSarsPayoutInclude = 0;
            TotalSharesFromWarPref = 0;
            TotalSharesFromConPref = 0;
            TotalAmountSars = 0;

            foreach (KeyValuePair<decimal, Exercise> v in ExerciseList)
            {
                Exercise e = v.Value;

                e.CalculateTotals(curPPS);

                if (e.Include)
                {
                    TotalAmountSars += e.SARAmount;
                    TotalProceedsFromSAR += e.SARTotalCash;
                    TotalProceedsFromConDebt += e.ConProceeds;
                    TotalOptWarExercisedIntoCommon += e.Shares;
                    TotalConDebtIntoCommon += e.ConShares;
                    TotalProceedsFromOptWar += e.Amount;
                    TotalConDebtConverted += e.ConAvailableToConvert;
                    TotalConDebtUnconverted += e.ConUnconverted;
                    TotalConDebtToPay += Math.Abs(e.ConUnconverted - e.ConAvailableToConvert);
                }
                else
                {
                    TotalConDebtToPay += e.ConUnconverted;
                }
            }

            foreach (KeyValuePair<decimal, Exercise> v in OptionAggListWorking)
            {                
                Exercise e = v.Value;
                if (ExerciseList[e.Price].Include)
                {
                    TotalProceedsFromOptInclude += e.Amount;
                    TotalSharesFromOpt += e.Shares;
                }
            }

            foreach (KeyValuePair<decimal, Exercise> v in WarrantAggListWorking)
            {
                Exercise e = v.Value;
                //                string key = BuildKey(e);
                if (ExerciseList[e.Price].Include)
                {
                    TotalProceedsFromWarInclude += e.Amount;
                    TotalSharesFromWar += e.Shares;
                }
            }
            foreach (KeyValuePair<string, Exercise> v in WarrantPrefAggList)
            {
                Exercise e = v.Value;

                if (e.Include)
                {
                    // Bump up total proceeds
                    TotalProceedsFromOptWar += e.Amount;
                    TotalProceedsFromWarPrefInclude += e.Amount;
                    TotalSharesFromWarPref += e.Shares;
                }
            }
            foreach (KeyValuePair<decimal, Exercise> v in DebtAggListWorking)
            {
                Exercise e = v.Value;
                //                string key = BuildKey(e);
                if (ExerciseList[e.Price].Include)
                {
                    TotalProceedsFromConInclude += e.ConProceeds;
                    TotalSharesFromCon += e.ConShares;
                    e.TotalConDebtToPay = Math.Abs(e.ConUnconverted - e.ConAvailableToConvert);
                }
                else
                {
                    e.TotalConDebtToPay = e.ConUnconverted;
                }
            }

            foreach (KeyValuePair<string, Exercise> v in DebtPrefAggList)
            {
                Exercise e = v.Value;
                e.CalculateTotals(curPPS);

                if (e.Include)
                {
                    // Bump up total proceeds
                    TotalProceedsFromConDebt += e.ConProceeds;
                    TotalProceedsFromConInclude += e.ConProceeds;
                    TotalSharesFromConPref += e.ConShares;
                    TotalConDebtConverted += e.ConAvailableToConvert;
                    TotalConDebtUnconverted += e.ConUnconverted;

                    e.TotalConDebtToPay = Math.Abs(e.ConUnconverted - e.ConAvailableToConvert);
                    TotalConDebtToPay += e.TotalConDebtToPay;
                }
                else
                {
                    TotalConDebtToPay += e.ConUnconverted;
                    e.TotalConDebtToPay = e.ConUnconverted;
                }
            }

            foreach (KeyValuePair<string, Exercise> v in DebtPrefAggListFromTo)
            {
                Exercise e = v.Value;
                e.CalculateTotals(curPPS);

                if (e.Include)
                {
                    // Bump up total proceeds
                    TotalProceedsFromConDebt += e.ConProceeds;
                    TotalProceedsFromConInclude += e.ConProceeds;
                    TotalSharesFromConPref += e.ConShares;
                    TotalConDebtConverted += e.ConAvailableToConvert;
                    TotalConDebtUnconverted += e.ConUnconverted;

                    e.TotalConDebtToPay = Math.Abs(e.ConUnconverted - e.ConAvailableToConvert);
                    TotalConDebtToPay += e.TotalConDebtToPay;
                }
                else
                {
                    TotalConDebtToPay += e.ConUnconverted;
                    e.TotalConDebtToPay = e.ConUnconverted;
                }
            }

            foreach (KeyValuePair<decimal, Exercise> v in SARSAggListWorking)
            {
                Exercise e = v.Value;
                e.CalculateTotals(curPPS);

                //                string key = BuildKey(e);
                if (ExerciseList[e.Price].Include)
                {
                    //                sarAvail += wiCalc.Exercises[o.Price].Rights;
                    //                sarEx += wiCalc.Exercises[o.Price].Rights;
                    TotalSarsPayoutInclude += ExerciseList[e.Price].SARTotalCash;
                }
            }
        }       

        [Transaction]
        public void AggregateBySeriesEV(Dictionary<string, Guid> SeriesGuids, decimal pps, Outcomes outcomes, Adjustments adj, bool fromLiq, Dictionary<string, decimal> SeriesCash)
        {
            OptionAggListSeries = new Dictionary<string, Exercise>();
            OptionAggListSeriesTotal = new Dictionary<string, decimal>();
            WarAggListSeries = new Dictionary<string, Exercise>();
            SarAggListSeries = new Dictionary<string, Exercise>();
            ConAggListSeries = new Dictionary<string, Exercise>();

            foreach (KeyValuePair<string, Exercise> v in BaseList)
            {
                Exercise e = v.Value;

                if (e.ExType == ExerciseTypes.Option)
                {
                    if (OptionAggListSeries.ContainsKey(e.SeriesID))
                    {
                        OptionAggListSeries[e.SeriesID].Shares += ((ExerciseList[e.Price].Include) ? e.Shares : 0);
                        OptionAggListSeries[e.SeriesID].Amount += ((ExerciseList[e.Price].Include) ? e.Amount : 0);

                        if (ExerciseList[e.Price].Include)
                            OptionAggListSeries[e.SeriesID].CostBasis += (e.Shares * e.Price);

                        // Add to total for waterfall graph
                        OptionAggListSeriesTotal[e.SeriesID] += e.Shares;
                    }
                    else
                    {

                        Exercise ne = new Exercise(e.Price, ((ExerciseList[e.Price].Include) ? e.Shares : 0), ExerciseTypes.Option, e.Rights, 
                            e.ConShares, e.ConAvailableToConvert, e.ConUnconverted, null, false, 0, e.ConvertsSeriesName, e.IssueDate, 
                            e.InvestorID, e.SeriesID, e.SeriesName, e.ID, e.Issued, e.ExPrevious, e.IsAPFApplied, e.AwardType, e.VestTriggerMultiple, 
                            e.PIUGrantPrice);
                        ne.CalculateTotals(pps);
                        ne.UniqueID = Guid.NewGuid();
                        if (SeriesGuids.ContainsKey(ne.SeriesID))
                            ne.UniqueID = SeriesGuids[ne.SeriesID];
                        else
                            SeriesGuids.Add(ne.SeriesID, ne.UniqueID);

                        if (ExerciseList[e.Price].Include)
                            ne.CostBasis = e.Shares * e.Price;

                        OptionAggListSeries.Add(e.SeriesID, ne);
                        OptionAggListSeriesTotal.Add(e.SeriesID, e.Shares);
                    }
                }
                if (e.ExType == ExerciseTypes.SARS)
                {
                    e.CalculateTotals(pps);
                    if (SarAggListSeries.ContainsKey(e.SeriesID))
                    {
                        SarAggListSeries[e.SeriesID].Rights += ((ExerciseList[e.Price].Include) ? e.Rights : 0);
                        SarAggListSeries[e.SeriesID].SARTotalCash += ((ExerciseList[e.Price].Include) ? e.SARTotalCash : 0);
                        SarAggListSeries[e.SeriesID].SARAmount += ((ExerciseList[e.Price].Include) ? e.SARAmount : 0);

                        // Add to total for waterfall graph
                        OptionAggListSeriesTotal[e.SeriesID] += e.Rights;

                    }
                    else
                    {
                        Exercise ne = new Exercise(e.Price, ((ExerciseList[e.Price].Include) ? e.Shares : 0), ExerciseTypes.SARS, 
                            e.Rights, e.ConShares, e.ConAvailableToConvert, e.ConUnconverted, null, false, 0, e.ConvertsSeriesName, 
                            e.IssueDate, e.InvestorID, e.SeriesID, e.SeriesName, e.ID, e.Issued, e.ExPrevious, e.IsAPFApplied, 
                            e.AwardType, e.VestTriggerMultiple, e.PIUGrantPrice);
                        //                        ne.CalculateTotals(pps);
                        ne.UniqueID = Guid.NewGuid();
                        if (SeriesGuids.ContainsKey(ne.SeriesID))
                            ne.UniqueID = SeriesGuids[ne.SeriesID];
                        else
                            SeriesGuids.Add(ne.SeriesID, ne.UniqueID);

                        SarAggListSeries.Add(e.SeriesID, ne);
                        OptionAggListSeriesTotal.Add(e.SeriesID, e.Rights);
                    }
                }
                if ((e.ExType == ExerciseTypes.Warrant))
                {
                    if (e.ConvertsToCommon)
                    {
                        if (WarAggListSeries.ContainsKey(e.SeriesID))
                        {
                            WarAggListSeries[e.SeriesID].Shares += ((ExerciseList[e.Price].Include) ? e.Shares : 0);
                            WarAggListSeries[e.SeriesID].Amount += ((ExerciseList[e.Price].Include) ? e.Amount : 0);

                            if (ExerciseList[e.Price].Include)
                                WarAggListSeries[e.SeriesID].CostBasis += e.Shares * e.Price;

                            OptionAggListSeriesTotal[e.SeriesID] += e.Shares;
                        }
                        else
                        {
                            Exercise ne = new Exercise(e.Price, ((ExerciseList[e.Price].Include) ? e.Shares : 0), ExerciseTypes.Warrant, 
                                e.Rights, e.ConShares, e.ConAvailableToConvert, e.ConUnconverted, null, false, 0, e.ConvertsSeriesName, 
                                e.IssueDate, e.InvestorID, e.SeriesID, e.SeriesName, e.ID, e.Issued, e.ExPrevious, e.IsAPFApplied, 
                                e.AwardType, e.VestTriggerMultiple, e.PIUGrantPrice);
                            ne.CalculateTotals(pps);
                            ne.UniqueID = Guid.NewGuid();
                            if (SeriesGuids.ContainsKey(ne.SeriesID))
                                ne.UniqueID = SeriesGuids[ne.SeriesID];
                            else
                                SeriesGuids.Add(ne.SeriesID, ne.UniqueID);

                            if (ExerciseList[e.Price].Include)
                                ne.CostBasis = e.Shares * e.Price;

                            WarAggListSeries.Add(e.SeriesID, ne);
                            OptionAggListSeriesTotal.Add(e.SeriesID, e.Shares);
                        }
                    }
                    else
                    {
                        // Warrant to preferred
                        string key = this.BuildConvertsKey(e);
                        bool include = false;

                        if (fromLiq)
                        {
                            Outcome ot = outcomes.WarrantOutcomeList[key];
                            include = ot.IncludeInLiq;
                        }
                        else
                            include = WarrantPrefAggList[key].Include;


                        if (!include)
                        {
                            Exercise ne = new Exercise(e.Price, 0, ExerciseTypes.Warrant, e.Rights, e.ConShares, e.ConAvailableToConvert, 
                                e.ConUnconverted, null, false, 0, e.ConvertsSeriesName, e.IssueDate, e.InvestorID, e.SeriesID, e.SeriesName, 
                                e.ID, e.Issued, e.ExPrevious, e.IsAPFApplied, e.AwardType, e.VestTriggerMultiple, e.PIUGrantPrice);
                            ne.ConvertsToCommon = false;
                            ne.CalculateTotals(pps);
                            ne.UniqueID = Guid.NewGuid();

                            if (SeriesGuids.ContainsKey(ne.SeriesID))
                                ne.UniqueID = SeriesGuids[ne.SeriesID];
                            else
                                SeriesGuids.Add(ne.SeriesID, ne.UniqueID);

                            if (!WarAggListSeries.ContainsKey(e.SeriesID))
                                WarAggListSeries.Add(e.SeriesID, ne);
                        }
                        else
                        {
                            if (outcomes.SeriesChoiceList.ContainsKey(e.SeriesID.ToString()))
                            {
                                Outcome o = outcomes.SeriesChoiceList[e.SeriesID.ToString()];
                                o.CostBasis += e.Shares * e.Price;
                            }
                        }
                    }
                }

                if ((e.ExType == ExerciseTypes.ConDebt))
                {
                    e.CalculateTotals(pps);

                    if (e.ConvertsToCommon)
                    {
                        DebtDetail dt = null;

                        if (adj.DebtDetail.ContainsKey(v.Key))
                            dt = adj.DebtDetail[v.Key];

                        if (ConAggListSeries.ContainsKey(e.SeriesID))
                        {
                            ConAggListSeries[e.SeriesID].ConShares += e.ConShares;

                            if (dt != null)
                                ConAggListSeries[e.SeriesID].CostBasis += dt.Principal;

                            if (ExerciseList[e.Price].Include)
                            {
                                e.TotalConDebtToPay += Math.Abs(e.ConUnconverted - e.ConAvailableToConvert);
                                ConAggListSeries[e.SeriesID].TotalConDebtToPay += Math.Abs(e.ConUnconverted - e.ConAvailableToConvert);
                            }
                            else
                            {
                                e.TotalConDebtToPay += e.ConUnconverted;
                                ConAggListSeries[e.SeriesID].TotalConDebtToPay += e.ConUnconverted;
                            }
                        }
                        else
                        {
                            Exercise tEx = new Exercise(e.Price, e.Shares, ExerciseTypes.ConDebt, e.Rights, e.ConShares, 
                                e.ConAvailableToConvert, e.ConUnconverted, null, false, 0, e.ConvertsSeriesName, e.IssueDate, e.InvestorID, 
                                e.SeriesID, e.SeriesName, e.ID, e.Issued, e.ExPrevious, e.IsAPFApplied, e.AwardType, e.VestTriggerMultiple, 
                                e.PIUGrantPrice);
                            if (ExerciseList[e.Price].Include)
                                tEx.TotalConDebtToPay = Math.Abs(e.ConUnconverted - e.ConAvailableToConvert);
                            else
                                tEx.TotalConDebtToPay = e.ConUnconverted;
                            tEx.UniqueID = Guid.NewGuid();

                            if (dt != null)
                                tEx.CostBasis = dt.Principal;

                            if (SeriesGuids.ContainsKey(tEx.SeriesID))
                                tEx.UniqueID = SeriesGuids[tEx.SeriesID];
                            else
                                SeriesGuids.Add(tEx.SeriesID, tEx.UniqueID);

                            tEx.Include = ExerciseList[e.Price].Include;

                            ConAggListSeries.Add(e.SeriesID, tEx);
                        }
                    }
                    else
                    {
                        DebtDetail dt = null;

                        if (adj.DebtDetailPref.ContainsKey(v.Key))
                            dt = adj.DebtDetailPref[v.Key];

                        // debt to preferred
                        string key = this.BuildConvertsKey(e);

                        bool include = false;

                        if (fromLiq)
                        {
                            Outcome ot = outcomes.ConOutcomeList[key];
                            include = ot.IncludeInLiq;
                        }
                        else
                            include = DebtPrefAggList[key].Include;


                        if (!include)
                        {
                            if (ConAggListSeries.ContainsKey(e.SeriesID))
                            {
                                if (dt != null)
                                    ConAggListSeries[e.SeriesID].CostBasis += dt.Principal;

                                ConAggListSeries[e.SeriesID].ConShares += e.ConShares;
                            }
                            else
                            {
                                Exercise tEx = new Exercise(e.Price, e.Shares, ExerciseTypes.ConDebt, e.Rights, e.ConShares, 
                                    e.ConAvailableToConvert, e.ConUnconverted, null, false, 0, e.ConvertsSeriesName, e.IssueDate, 
                                    e.InvestorID, e.SeriesID, e.SeriesName, e.ID, e.Issued, e.ExPrevious, e.IsAPFApplied, 
                                    e.AwardType, e.VestTriggerMultiple, e.PIUGrantPrice);
                                tEx.ConvertsInto = e.ConvertsInto;
                                tEx.UniqueID = Guid.NewGuid();

                                tEx.ConvertsToCommon = false;

                                foreach (KeyValuePair<string, Exercise> kvp in DebtPrefAggListFromTo)
                                {
                                    Exercise dpe = kvp.Value;
                                    if (dpe.SeriesID == tEx.SeriesID)
                                        tEx.TotalConDebtToPay += dpe.TotalConDebtToPay;
                                }
                                //                                tEx.TotalConDebtToPay = dt.OustandingDebtValue;

                                if (dt != null)
                                    tEx.CostBasis = dt.Principal;

                                if (SeriesGuids.ContainsKey(tEx.SeriesID))
                                    tEx.UniqueID = SeriesGuids[tEx.SeriesID];
                                else
                                    SeriesGuids.Add(tEx.SeriesID, tEx.UniqueID);

                                ConAggListSeries.Add(e.SeriesID, tEx);
                            }
                        }
                        else
                        {
                            decimal totalConPay = 0;
                            foreach (KeyValuePair<string, Exercise> kvp in DebtPrefAggListFromTo)
                            {
                                Exercise dpe = kvp.Value;
                                if (dpe.SeriesID == e.SeriesID)
                                    totalConPay += dpe.TotalConDebtToPay;
                            }

                            if (!SeriesCash.ContainsKey(e.SeriesID))
                                SeriesCash.Add(e.SeriesID, totalConPay);
                        }
                    }
                }
            }
        }

        [Transaction]
        public void GetSeriesPriceProceeds(decimal curPPS)
        {
            AggSeriesPrice = new Dictionary<string, decimal>();
            AggSeriesShares = new Dictionary<string, decimal>();


            foreach (KeyValuePair<string, Exercise> v in BaseList)
            {
                Exercise e = v.Value;
                decimal proceeds = 0;
                decimal shares = 0;

                if (e.ConvertsToCommon)
                {
                    // Check if it exercised
                    if (ExerciseList.ContainsKey(e.Price))
                    {
                        if (ExerciseList[e.Price].Include)
                        {
                            if (e.ExType == ExerciseTypes.ConDebt)
                            {
                                proceeds = ExerciseList[e.Price].ConProceeds;
                                shares = e.ConShares;
                            }
                            else if (e.ExType == ExerciseTypes.SARS)
                            {
                                proceeds = ExerciseList[e.Price].SARTotalCash;
                                shares = e.Rights;
                            }
                            else
                            {
                                proceeds = (e.Shares * curPPS) - (e.Shares * e.Price);

                                //// Proceeds should not be less than zero
                                //if (proceeds < 0)
                                //    proceeds = 0;

                                shares = e.Shares;
                            }

                        }
                    }

                    string key = BuildFromPriceKey(e);

                    decimal val = 0;
                    if (AggSeriesPrice.ContainsKey(key))
                    {
                        val = proceeds - e.Amount;
                        AggSeriesPrice[key] += val;
                        AggSeriesShares[key] += shares;
                    }
                    else
                    {
                        val = proceeds - e.Amount;
                        AggSeriesPrice.Add(key, val);
                        AggSeriesShares.Add(key, shares);
                    }
                }
            }
        }
    }
}

