using Datadog.Trace.Annotations;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Interfaces.Translators;
using EM.BusinessLogic.Transactions.Enums;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using static EM.DTO.BulkAccountingUpdate.Enum.BulkAccountingEnum;

namespace EM.Entities.Helpers
{
    public class AwardEnumTranslator : IAwardEnumTranslator
    {
        public const string CANCELLATION_REASON_CANE = "CANE";
        public const string CANCELLATION_REASON_TERMINATION = "CANT";
        public Dictionary<AwardType, List<string>> AwardTypeDbValues { get; } = new Dictionary<AwardType, List<string>>()
        {
            {AwardType.ISO, new List<string>(){ "I", "ISO" } },
            {AwardType.NQSO, new List<string>(){ "N", "NQSO" } },
            {AwardType.SSAR, new List<string>(){ "SSAR"} },
            {AwardType.CSAR, new List<string>(){ "CSAR" } },
            {AwardType.PNQ, new List<string>(){ "PNQ" } },
            {AwardType.RSA, new List<string>(){ "A", "RSA" } },
            {AwardType.RSP, new List<string>(){ "P", "RSP" } },
            {AwardType.RSU, new List<string>(){ "U", "RSU" } },
            {AwardType.PSS, new List<string>(){ "PSS" } },
            {AwardType.CRSU, new List<string>(){ "CRSU" } },
            {AwardType.PSU, new List<string>(){ "PSU" } },
            {AwardType.CPSU, new List<string>(){ "CPSU" } },
            {AwardType.DSU, new List<string>(){ "DSU" } },
            {AwardType.PSA, new List<string>(){ "PSA" } },
            {AwardType.UKU, new List<string>(){ "UKU" } },
            {AwardType.UKA, new List<string>(){ "UKA" } },
            {AwardType.PSSB, new List<string>(){ "PSS-B" } },
            {AwardType.PSSM, new List<string>(){ "PSS-M" } },
            {AwardType.PSSH, new List<string>(){ "PSS-H" } },
            {AwardType.PSUB, new List<string>(){ "PSU-B" } },
            {AwardType.PSUM, new List<string>(){ "PSU-M" } },
            {AwardType.PSUH, new List<string>(){ "PSU-H" } },
            {AwardType.CPSUB, new List<string>(){ "CPSU-B" } },
            {AwardType.CPSUM, new List<string>(){ "CPSU-M" } },
            {AwardType.CPSUH, new List<string>(){ "CPSU-H" } },
            {AwardType.PIU, new List<string>(){ "PIU" } },
        };

        [Trace]
        public static Expression<Func<string, AwardType?>> GetAwardTypeTranslator()
        {
            return code => code.ToUpper().Trim() == "ALL" ? AwardType.ALL :
                code.ToUpper().Trim() == "I" ? AwardType.ISO :
                code.ToUpper().Trim() == "ISO" ? AwardType.ISO :
                code.ToUpper().Trim() == "N" ? AwardType.NQSO :
                code.ToUpper().Trim() == "NQSO" ? AwardType.NQSO :
                code.ToUpper().Trim() == "SSAR" ? AwardType.SSAR :
                code.ToUpper().Trim() == "CSAR" ? AwardType.CSAR :
                code.ToUpper().Trim() == "PNQ" ? AwardType.PNQ :
                code.ToUpper().Trim() == "A" ? AwardType.RSA :
                code.ToUpper().Trim() == "RSA" ? AwardType.RSA :
                code.ToUpper().Trim() == "P" ? AwardType.RSP :
                code.ToUpper().Trim() == "RSP" ? AwardType.RSP :
                code.ToUpper().Trim() == "U" ? AwardType.RSU :
                code.ToUpper().Trim() == "RSU" ? AwardType.RSU :
                code.ToUpper().Trim() == "PSS" ? AwardType.PSS :
                code.ToUpper().Trim() == "CRSU" ? AwardType.CRSU :
                code.ToUpper().Trim() == "PSU" ? AwardType.PSU :
                code.ToUpper().Trim() == "CPSU" ? AwardType.CPSU :
                code.ToUpper().Trim() == "DSU" ? AwardType.DSU :
                code.ToUpper().Trim() == "PSA" ? AwardType.PSA :
                code.ToUpper().Trim() == "UKU" ? AwardType.UKU :
                code.ToUpper().Trim() == "UKA" ? AwardType.UKA :
                code.ToUpper().Trim() == "PSS-B" ? AwardType.PSSB :
                code.ToUpper().Trim() == "PSS-M" ? AwardType.PSSM :
                code.ToUpper().Trim() == "PSS-H" ? AwardType.PSSH :
                code.ToUpper().Trim() == "PSU-B" ? AwardType.PSUB :
                code.ToUpper().Trim() == "PSU-M" ? AwardType.PSUM :
                code.ToUpper().Trim() == "PSU-H" ? AwardType.PSUH :
                code.ToUpper().Trim() == "CPSU-B" ? AwardType.CPSUB :
                code.ToUpper().Trim() == "CPSU-M" ? AwardType.CPSUM :
                code.ToUpper().Trim() == "CPSU-H" ? AwardType.CPSUH :
                code.ToUpper().Trim() == "PIU" ? AwardType.PIU :
                (AwardType?)null;
        }

        [Trace]
        public AwardType TranslateAwardType(string code)
        {
            if (code.ToUpper().Trim() == "ALL") return AwardType.ALL;
            if (code.ToUpper().Trim() == "I") return AwardType.ISO;
            if (code.ToUpper().Trim() == "ISO") return AwardType.ISO;
            if (code.ToUpper().Trim() == "N") return AwardType.NQSO;
            if (code.ToUpper().Trim() == "NQSO") return AwardType.NQSO;
            if (code.ToUpper().Trim() == "SSAR") return AwardType.SSAR;
            if (code.ToUpper().Trim() == "CSAR") return AwardType.CSAR;
            if (code.ToUpper().Trim() == "PNQ") return AwardType.PNQ;
            if (code.ToUpper().Trim() == "A") return AwardType.RSA;
            if (code.ToUpper().Trim() == "RSA") return AwardType.RSA;
            if (code.ToUpper().Trim() == "P") return AwardType.RSP;
            if (code.ToUpper().Trim() == "RSP") return AwardType.RSP;
            if (code.ToUpper().Trim() == "U") return AwardType.RSU;
            if (code.ToUpper().Trim() == "RSU") return AwardType.RSU;
            if (code.ToUpper().Trim() == "PSS") return AwardType.PSS;
            if (code.ToUpper().Trim() == "CRSU") return AwardType.CRSU;
            if (code.ToUpper().Trim() == "PSU") return AwardType.PSU;
            if (code.ToUpper().Trim() == "CPSU") return AwardType.CPSU;
            if (code.ToUpper().Trim() == "DSU") return AwardType.DSU;
            if (code.ToUpper().Trim() == "PSA") return AwardType.PSA;
            if (code.ToUpper().Trim() == "UKU") return AwardType.UKU;
            if (code.ToUpper().Trim() == "UKA") return AwardType.UKA;
            if (code.ToUpper().Trim() == "PSS-B") return AwardType.PSSB;
            if (code.ToUpper().Trim() == "PSS-M" || code.ToUpper().Trim() == "PSSM") return AwardType.PSSM;
            if (code.ToUpper().Trim() == "PSS-H" || code.ToUpper().Trim() == "PSSH") return AwardType.PSSH;
            if (code.ToUpper().Trim() == "PSU-B") return AwardType.PSUB;
            if (code.ToUpper().Trim() == "PSU-M" || code.ToUpper().Trim() == "PSUM") return AwardType.PSUM;
            if (code.ToUpper().Trim() == "PSU-H" || code.ToUpper().Trim() == "PSUH") return AwardType.PSUH;
            if (code.ToUpper().Trim() == "CPSU-B") return AwardType.CPSUB;
            if (code.ToUpper().Trim() == "CPSU-M" || code.ToUpper().Trim() == "CPSUM") return AwardType.CPSUM;
            if (code.ToUpper().Trim() == "CPSU-H" || code.ToUpper().Trim() == "CPSUH") return AwardType.CPSUH;
            if (code.ToUpper().Trim() == "PIU") return AwardType.PIU;
            throw new ArgumentException("Cannot translate " + code + " to a AwardType enum");
        }

        [Trace]
        public string TranslateAwardType(AwardType code)
        {
            return this.TranslateAwardType(code, string.Empty);
        }

        [Trace]
        public string TranslateAwardType(AwardType code, string oracleTable)
        {
            if (code == AwardType.SSAR) return "SSAR";
            if (code == AwardType.CSAR) return "CSAR";
            if (code == AwardType.PNQ) return "PNQ";
            if (code == AwardType.PSS) return "PSS";
            if (code == AwardType.CRSU) return "CRSU";
            if (code == AwardType.PSU) return "PSU";
            if (code == AwardType.CPSU) return "CPSU";
            if (code == AwardType.DSU) return "DSU";
            if (code == AwardType.UKU) return "UKU";
            if (code == AwardType.UKA) return "UKA";
            //if (code == AwardType.PSA) return "PSA";

            if (oracleTable.ToUpper() == "EMS_AWARD_TYPE" || oracleTable.ToUpper() == "BS__EMS_OPTION_GRANT_NEXT_NUM" ||
                oracleTable.ToUpper() == "BS__EMS_STK_OPT_PLAN_PROVISION" || oracleTable.ToUpper() == "EMS_RS_TAX_PMNT_METHOD" ||
                oracleTable.ToUpper() == "EMS_PLAN_TERM_ACTION")
            {
                if (code == AwardType.ISO) return "I";
                if (code == AwardType.NQSO) return "N";
                if (code == AwardType.RSA) return "A";
                if (code == AwardType.RSP) return "P";
                if (code == AwardType.RSU) return "U";
            }

            if (oracleTable.ToUpper() == "EMS_PLAN_PAYMENT_METHOD")
            {
                if (code == AwardType.ISO) return "ISO";
                if (code == AwardType.NQSO) return "N";
                if (code == AwardType.RSA) return "A";
                if (code == AwardType.RSP) return "P";
                if (code == AwardType.RSU) return "U";
            }

            if (oracleTable.ToUpper() == "EMS_REPORT")
            {
                if (code == AwardType.ISO) return "ISO";
                if (code == AwardType.NQSO) return "NQSO";
                if (code == AwardType.RSA) return "RSA";
                if (code == AwardType.RSP) return "RSP";
                if (code == AwardType.RSU) return "RSU";
            }

            // defaults
            if (code == AwardType.PSSB) return "PSS";
            //if (code == AwardType.PSA) return "PSS";
            if (code == AwardType.PSSM) return "PSS";
            if (code == AwardType.PSSH) return "PSS";
            if (code == AwardType.PSUB) return "PSU";
            if (code == AwardType.PSUM) return "PSU";
            if (code == AwardType.PSUH) return "PSU";
            if (code == AwardType.CPSUB) return "CPSU";
            if (code == AwardType.CPSUM) return "CPSU";
            if (code == AwardType.CPSUH) return "CPSU";
            if (code == AwardType.ISO) return "I";
            if (code == AwardType.NQSO) return "N";
            if (code == AwardType.RSA) return "A";
            if (code == AwardType.RSP) return "P";
            if (code == AwardType.RSU) return "U";
            if (code == AwardType.PIU) return "PIU";

            throw new ArgumentException("Unsupported value for " + code);
        }

        [Trace]
        public DividendEquivalentType TranslateDividendEquivalentType(string code)
        {
            if (code.ToUpper().Trim() == "C") return DividendEquivalentType.Cash;
            if (code.ToUpper().Trim() == "N") return DividendEquivalentType.NA;
            if (code.ToUpper().Trim() == "E") return DividendEquivalentType.EitherCashOrStock;
            if (code.ToUpper().Trim() == "S") return DividendEquivalentType.Stock;
            if (code.ToUpper().Trim() == "A") return DividendEquivalentType.CashAccrued;
            throw new ArgumentException("Cannot translate " + code + " to a DividendEquivalentType enum");
        }

        [Trace]
        public string TranslateDividendEquivalentType(DividendEquivalentType code)
        {
            if (code == DividendEquivalentType.Cash) return "C";
            if (code == DividendEquivalentType.NA) return "N";
            if (code == DividendEquivalentType.EitherCashOrStock) return "E";
            if (code == DividendEquivalentType.Stock) return "S";
            if (code == DividendEquivalentType.CashAccrued) return "A";
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Trace]
        public DividendEquivalentVestingMethod TranslateDividendEquivalentVestingMethod(string code)
        {
            if (code.ToUpper().Trim() == "E") return DividendEquivalentVestingMethod.EntireSchedule;
            if (code.ToUpper().Trim() == "R") return DividendEquivalentVestingMethod.RemainingSchedule;
            if (code.ToUpper().Trim() == "U") return DividendEquivalentVestingMethod.UnvestedSchedule;
            throw new ArgumentException("Cannot translate " + code + " to a DividendEquivalentVestingMethod enum");
        }

        [Trace]
        public string TranslateDividendEquivalentVestingMethod(DividendEquivalentVestingMethod code)
        {
            if (code == DividendEquivalentVestingMethod.EntireSchedule) return "E";
            if (code == DividendEquivalentVestingMethod.RemainingSchedule) return "R";
            if (code == DividendEquivalentVestingMethod.UnvestedSchedule) return "U";
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Trace]
        public AwardPaymentMethod TranslateAwardPaymentMethod(string code)
        {
            if (code.ToUpper().Trim() == "" || code.ToUpper().Trim() == "X") return AwardPaymentMethod.Undefined;
            if (code.ToUpper().Trim() == "CASH") return AwardPaymentMethod.CashCheck;
            if (code.ToUpper().Trim() == "ACCOUNT") return AwardPaymentMethod.FromAccount;
            if (code.ToUpper().Trim() == "LOAN") return AwardPaymentMethod.Loan;
            if (code.ToUpper().Trim() == "PAYROLL") return AwardPaymentMethod.PayrollWithholding;
            if (code.ToUpper().Trim() == "STC") return AwardPaymentMethod.SellToCover;
            if (code.ToUpper().Trim() == "STOCKSWAP") return AwardPaymentMethod.StockSwap;
            if (code.ToUpper().Trim() == "WHTC") return AwardPaymentMethod.WithholdToCover;
            if (code.ToUpper().Trim() == "SA") return AwardPaymentMethod.SellAll;
            if (code.ToUpper().Trim() == "SR") return AwardPaymentMethod.SellRemaining;
            if (code.ToUpper().Trim() == "PROCEEDS") return AwardPaymentMethod.FromSaleProceeds;
            throw new ArgumentException("Cannot translate " + code + " to a AwardPaymentMethod enum");
        }

        public static Expression<Func<string, AwardPaymentMethod>> GetAwardPaymentMethodTranslator()
        {
            return x =>
                x.ToUpper().Trim() == "CASH" ? AwardPaymentMethod.CashCheck :
                x.ToUpper().Trim() == "ACCOUNT" ? AwardPaymentMethod.FromAccount :
                x.ToUpper().Trim() == "LOAN" ? AwardPaymentMethod.Loan :
                x.ToUpper().Trim() == "PAYROLL" ? AwardPaymentMethod.PayrollWithholding :
                x.ToUpper().Trim() == "STC" ? AwardPaymentMethod.SellToCover :
                x.ToUpper().Trim() == "STOCKSWAP" ? AwardPaymentMethod.StockSwap :
                x.ToUpper().Trim() == "WHTC" ? AwardPaymentMethod.WithholdToCover :
                x.ToUpper().Trim() == "SA" ? AwardPaymentMethod.SellAll :
                x.ToUpper().Trim() == "SR" ? AwardPaymentMethod.SellRemaining :
                x.ToUpper().Trim() == "PROCEEDS" ? AwardPaymentMethod.FromSaleProceeds :
                AwardPaymentMethod.Undefined;
        }

        [Trace]
        public string TranslateAwardPaymentMethod(AwardPaymentMethod code)
        {
            if (code == AwardPaymentMethod.CashCheck) return "CASH";
            if (code == AwardPaymentMethod.FromAccount) return "ACCOUNT";
            if (code == AwardPaymentMethod.Loan) return "LOAN";
            if (code == AwardPaymentMethod.PayrollWithholding) return "PAYROLL";
            if (code == AwardPaymentMethod.SellToCover) return "STC";
            if (code == AwardPaymentMethod.StockSwap) return "STOCKSWAP";
            if (code == AwardPaymentMethod.WithholdToCover) return "WHTC";
            if (code == AwardPaymentMethod.SellAll) return "SA";
            if (code == AwardPaymentMethod.SellRemaining) return "SR";
            if (code == AwardPaymentMethod.FromSaleProceeds) return "PROCEEDS";
            if (code == AwardPaymentMethod.Undefined) return "";
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Trace]
        public ShareElectionMethod TranslateShareElectionMethod(string code)
        {
            if (code.ToUpper().Trim() == "" || code.ToUpper().Trim() == "X") return ShareElectionMethod.Undefined;
            if (code.ToUpper().Trim() == "SA") return ShareElectionMethod.SellAll;
            if (code.ToUpper().Trim() == "SR") return ShareElectionMethod.SellRemaining;
            if (code.ToUpper().Trim() == "HA") return ShareElectionMethod.HoldAll;
            if (code.ToUpper().Trim() == "HR") return ShareElectionMethod.HoldRemaining;
            throw new ArgumentException("Cannot translate " + code + " to a ShareElectionMethod enum");
        }

        [Trace]
        public string TranslateShareElectionMethod(ShareElectionMethod code)
        {
            if (code == ShareElectionMethod.SellAll) return "SA";
            if (code == ShareElectionMethod.SellRemaining) return "SR";
            if (code == ShareElectionMethod.HoldAll) return "HA";
            if (code == ShareElectionMethod.HoldRemaining) return "HR";
            if (code == ShareElectionMethod.Undefined) return "";
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Trace]
        public ElectionMethod TranslateElectionMethod(string code)
        {
            if (code.ToUpper().Trim() == "") return ElectionMethod.Undefined;
            if (code.ToUpper().Trim() == "SA") return ElectionMethod.SellAll;
            if (code.ToUpper().Trim() == "SR") return ElectionMethod.SellRemaining;
            if (code.ToUpper().Trim() == "HA") return ElectionMethod.HoldAll;
            if (code.ToUpper().Trim() == "HR") return ElectionMethod.HoldRemaining;
            if (code.ToUpper().Trim() == "WHTC") return ElectionMethod.WithholdToCover;
            if (code.ToUpper().Trim() == "STC") return ElectionMethod.SellToCover;
            throw new ArgumentException("Cannot translate " + code + " to an ElectionMethod enum");
        }

        [Trace]
        public string TranslateElectionMethod(ElectionMethod code)
        {
            if (code == ElectionMethod.SellAll) return "SA";
            if (code == ElectionMethod.HoldAll) return "HA";
            if (code == ElectionMethod.SellRemaining) return "SR";
            if (code == ElectionMethod.WithholdToCover) return "WHTC";
            if (code == ElectionMethod.SellToCover) return "STC";
            if (code == ElectionMethod.HoldRemaining) return "HR";
            if (code == ElectionMethod.Undefined) return "";
            throw new ArgumentException("Unsupported value for " + code);
        }


        [Trace]
        public PerformanceAwardType TranslatePerformanceAwardType(int code)
        {
            if (code == 0) return PerformanceAwardType.None;
            if (code == 1) return PerformanceAwardType.Multiplier;
            if (code == 2) return PerformanceAwardType.Banking;
            throw new ArgumentException("Cannot translate " + code + " to a PerformanceAwardType enum");
        }

        [Trace]
        public int TranslatePerformanceAwardType(PerformanceAwardType code)
        {
            if (code == PerformanceAwardType.None) return 0;
            if (code == PerformanceAwardType.Multiplier) return 1;
            if (code == PerformanceAwardType.Banking) return 2;
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Trace]
        public PerformanceOverrideAcctEffectiveDateType TranslatePerfOverrideAcctEffectiveDateType(int code)
        {
            if (code == 0) return PerformanceOverrideAcctEffectiveDateType.None;
            if (code == 1) return PerformanceOverrideAcctEffectiveDateType.VestingDate;
            if (code == 2) return PerformanceOverrideAcctEffectiveDateType.Other;
            throw new ArgumentException("Cannot translate " + code + " to a PerformanceOverrideAcctEffectiveDateType enum");
        }

        [Trace]
        public int TranslatePerfOverrideAcctEffectiveDateType(PerformanceOverrideAcctEffectiveDateType code)
        {
            if (code == PerformanceOverrideAcctEffectiveDateType.None) return 0;
            if (code == PerformanceOverrideAcctEffectiveDateType.VestingDate) return 1;
            if (code == PerformanceOverrideAcctEffectiveDateType.Other) return 2;
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Trace]
        public PerformanceTreatmentType TranslatePerformanceTreatmentType(int code)
        {
            if (code == 0) return PerformanceTreatmentType.None;
            if (code == 1) return PerformanceTreatmentType.Performance;
            if (code == 2) return PerformanceTreatmentType.Market;
            throw new ArgumentException("Cannot translate " + code + " to a PerformanceTreatmentType enum");
        }

        [Trace]
        public int TranslatePerformanceTreatmentType(PerformanceTreatmentType code)
        {
            if (code == PerformanceTreatmentType.None) return 0;
            if (code == PerformanceTreatmentType.Performance) return 1;
            if (code == PerformanceTreatmentType.Market) return 2;
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Trace]
        public int TranslatePerformanceTreatmentType(String perfTreatmentType)
        {
            if (string.IsNullOrEmpty(perfTreatmentType) || perfTreatmentType.Equals("None", StringComparison.InvariantCultureIgnoreCase)) return 0;
            if (perfTreatmentType.Equals("Performance", StringComparison.InvariantCultureIgnoreCase)) return 1;
            if (perfTreatmentType.Equals("Market", StringComparison.InvariantCultureIgnoreCase)) return 2;
            throw new ArgumentException("Unsupported value for " + perfTreatmentType);
        }

        [Trace]
        public GrantStatus TranslateAwardStatus(string code)
        {
            if (code.ToUpper().Trim() == "R") return GrantStatus.Repriced;
            if (code.ToUpper().Trim() == "P") return GrantStatus.Pending;
            if (code.ToUpper().Trim() == "C") return GrantStatus.Cancelled;
            if (code.ToUpper().Trim() == "A") return GrantStatus.Active;
            if (code.ToUpper().Trim() == "I") return GrantStatus.Inactive;
            throw new ArgumentException("Cannot translate " + code + " to a AwardStatus enum");
        }

        [Trace]
        public string TranslateAwardStatus(GrantStatus code)
        {
            if (code == GrantStatus.Active) return "A";
            if (code == GrantStatus.Pending) return "P";
            if (code == GrantStatus.Repriced) return "R";
            if (code == GrantStatus.Cancelled) return "C";
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Trace]
        public bool TryTranslateAwardStatus(GrantStatus code, out string status)
        {
            status = null;
            if (code == GrantStatus.Active) status = "A";
            if (code == GrantStatus.Pending) status = "P";
            if (code == GrantStatus.Repriced) status = "R";
            if (code == GrantStatus.Cancelled) status = "C";
            return !string.IsNullOrWhiteSpace(status);
        }

        [Trace]
        public GrantStatus TranslateAwardStatusWithShareBalance(string code, decimal shareBalance)
        {
            var status = TranslateAwardStatus(code);

            if (shareBalance > 0 && status != GrantStatus.Repriced && status != GrantStatus.Pending)
            {
                status = GrantStatus.Active;
            }
            else if (shareBalance <= 0 && status != GrantStatus.Repriced && status != GrantStatus.Pending)
            {
                status = GrantStatus.Inactive;
            }

            return status;
        }

        [Trace]
        public GrantStatus TranslateGrantStatus(string code)
        {
            if (code.ToUpper().Trim() == "V") return GrantStatus.Replaced;
            if (code.ToUpper().Trim() == "R") return GrantStatus.Repriced;
            if (code.ToUpper().Trim() == "P") return GrantStatus.Pending;
            if (code.ToUpper().Trim() == "C") return GrantStatus.Cancelled;
            if (code.ToUpper().Trim() == "A") return GrantStatus.Active;
            if (code.ToUpper().Trim() == "X") return GrantStatus.Terminated;
            if (code.ToUpper().Trim() == "I") return GrantStatus.Inactive;
            throw new ArgumentException("Cannot translate " + code + " to a GrantStatus enum");
        }

        [Trace]
        public string TranslateGrantStatus(GrantStatus code)
        {
            if (code == GrantStatus.Replaced) return "V";
            if (code == GrantStatus.Repriced) return "R";
            if (code == GrantStatus.Pending) return "P";
            if (code == GrantStatus.Cancelled) return "C";
            if (code == GrantStatus.Active) return "A";
            if (code == GrantStatus.Terminated) return "X";
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Trace]
        public bool TryTranslateGrantStatus(GrantStatus code, out string status)
        {
            status = null;
            if (code == GrantStatus.Replaced) status = "V";
            if (code == GrantStatus.Repriced) status = "R";
            if (code == GrantStatus.Pending) status = "P";
            if (code == GrantStatus.Cancelled) status = "C";
            if (code == GrantStatus.Active) status = "A";
            if (code == GrantStatus.Terminated) status = "X";
            return !string.IsNullOrWhiteSpace(status);
        }

        [Trace]
        public GrantStatus TranslateGrantStatusWithShareBalance(string code, decimal shareBalance)
        {
            var status = TranslateGrantStatus(code);

            if (shareBalance > 0 && status != GrantStatus.Repriced && status != GrantStatus.Pending)
            {
                status = GrantStatus.Active;
            }
            else if (shareBalance <= 0 && status != GrantStatus.Repriced && status != GrantStatus.Pending)
            {
                status = GrantStatus.Inactive;
            }

            return status;
        }

        [Trace]
        public AwardSuspensionType TranslateAwardSuspensionType(int code)
        {
            if (code == 0) return AwardSuspensionType.None;
            if (code == 1) return AwardSuspensionType.Termination;
            if (code == 2) return AwardSuspensionType.Other;
            throw new ArgumentException("Cannot translate " + code + " to a AwardSuspensionType enum");
        }

        [Trace]
        public int TranslateAwardSuspensionType(AwardSuspensionType code)
        {
            if (code == AwardSuspensionType.None) return 0;
            if (code == AwardSuspensionType.Termination) return 1;
            if (code == AwardSuspensionType.Other) return 2;
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Trace]
        public SpecialInstructions TranslateSpecialInstructions(int code)
        {
            if (code == 0) return SpecialInstructions.None;
            if (code == 1) return SpecialInstructions.Bypass;
            if (code == 2) return SpecialInstructions.NoReporting;
            if (code == 3) return SpecialInstructions.SpecialProcess;
            throw new ArgumentException("Cannot translate " + code + " to a SpecialInstructions enum");
        }

        [Trace]
        public int TranslateSpecialInstructions(SpecialInstructions code)
        {
            if (code == SpecialInstructions.None) return 0;
            if (code == SpecialInstructions.Bypass) return 1;
            if (code == SpecialInstructions.NoReporting) return 2;
            if (code == SpecialInstructions.SpecialProcess) return 3;
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Trace]
        public SpecialInstructions TranslateSpecialInstructions(string code)
        {
            if (code.ToUpper().Trim() == "NONE") return SpecialInstructions.None;
            if (code.ToUpper().Trim() == "BYPASS") return SpecialInstructions.Bypass;
            if (code.ToUpper().Trim() == "NO REPORTING") return SpecialInstructions.NoReporting;
            if (code.ToUpper().Trim() == "SPECIAL PROCESS") return SpecialInstructions.SpecialProcess;
            throw new ArgumentException("Cannot transalte " + code + " to a SpecialInstructions enum");
        }

        [Trace]
        public EmployeeAwardAccountingMethod TranslateAccountingMethodWhenEmployee(string code)
        {
            if (code.ToUpper().Trim() == "F") return EmployeeAwardAccountingMethod.Fixed;
            if (code.ToUpper().Trim() == "V") return EmployeeAwardAccountingMethod.Variable;
            throw new ArgumentException("Cannot translate " + code + " to a AccountingMethodWhenEmployee enum");
        }

        [Trace]
        public string TranslateAccountingMethodWhenEmployee(EmployeeAwardAccountingMethod code)
        {
            if (code == EmployeeAwardAccountingMethod.Fixed) return "F";
            if (code == EmployeeAwardAccountingMethod.Variable) return "V";
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Trace]
        public GrantActionStatus TranslateGrantActionStatus(int code)
        {
            if (code == 0) return GrantActionStatus.Pending;
            if (code == 1) return GrantActionStatus.Acknowledged;
            if (code == 2) return GrantActionStatus.Accepted;
            if (code == 3) return GrantActionStatus.Declined;
            if (code == 4) return GrantActionStatus.None;
            throw new ArgumentException("Cannot translate " + code + " to a GrantActionStatus enum");
        }

        [Trace]
        public int TranslateGrantActionStatus(GrantActionStatus code)
        {
            if (code == GrantActionStatus.Pending) return 0;
            if (code == GrantActionStatus.Acknowledged) return 1;
            if (code == GrantActionStatus.Accepted) return 2;
            if (code == GrantActionStatus.Declined) return 3;
            if (code == GrantActionStatus.None) return 4;
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Trace]
        public DispositionSource TranslateISODispositionSource(string code)
        {
            if (code.ToUpper().Trim() == "AT EXERCISE (SDS)") return DispositionSource.AtExerciseSDS;
            if (code.ToUpper().Trim() == "AT EXERCISE (WHTC)") return DispositionSource.AtExerciseWHTC;
            if (code.ToUpper().Trim() == "AT EXERCISE (SDS/WHTC)") return DispositionSource.AtExerciseSDSWHTC;
            if (code.ToUpper().Trim() == "SALE") return DispositionSource.Sale;
            if (code.ToUpper().Trim() == "GIFT") return DispositionSource.Gift;
            if (code.ToUpper().Trim() == "OTHER") return DispositionSource.Other;
            throw new ArgumentException("Cannot translate " + code + " to a DispositionSource enum");
        }

        [Trace]
        public string TranslateISODispositionSource(DispositionSource code)
        {
            if (code == DispositionSource.AtExerciseSDS) return "At Exercise (SDS)";
            if (code == DispositionSource.AtExerciseWHTC) return "At Exercise (WHTC)";
            if (code == DispositionSource.AtExerciseSDSWHTC) return "At Exercise (SDS/WHTC)";
            if (code == DispositionSource.Sale) return "Sale";
            if (code == DispositionSource.Gift) return "Gift";
            if (code == DispositionSource.Other) return "Other";
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Trace]
        public VestFrequency TranslateVestFrequency(string code)
        {
            if (code.ToUpper().Trim() == "1") return VestFrequency.OnceAtEnd;
            if (code.ToUpper().Trim() == "P") return VestFrequency.Periodically;
            throw new ArgumentException("Cannot translate " + code + " to a VestFrequency enum");
        }

        [Trace]
        public string TranslateVestFrequency(VestFrequency code)
        {
            if (code == VestFrequency.OnceAtEnd) return "1";
            if (code == VestFrequency.Periodically) return "P";
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Trace]
        public CancellationReason TranslateCancellationReason(string code, string comment = null)
        {
            if (code.ToUpper().Trim() == "CANT") return CancellationReason.Termination;
            if (code.ToUpper().Trim() == "CANP") return CancellationReason.Performance;
            if (code.ToUpper().Trim() == "EXP" && (string.IsNullOrEmpty(comment) || comment.ToLower().Equals("manual cancellation"))) return CancellationReason.Cancellation;
            if (code.ToUpper().Trim() == "EXP" && !comment.ToLower().Equals("manual cancellation")) return CancellationReason.Expiration;
            if (code.ToUpper().Trim() == "MOD") return CancellationReason.Modification;
            if (code.ToUpper().Trim() == "CANA" || code.ToUpper().Trim() == "CANC" || code.ToUpper().Trim() == CANCELLATION_REASON_CANE) return CancellationReason.Cancellation;
            if (code.ToUpper().Trim() == "TRAN") return CancellationReason.Transfer;
            throw new ArgumentException("Cannot translate " + code + " to a CancellationReason enum");
        }

        [Trace]
        public ExpenseTreatment? TranslateExpenseTreatment(string code, string expenseTreatmentCode = null)
        {
            if (code.ToUpper().Trim() == "CANP" || code.ToUpper().Trim() == "EXP" || code.ToUpper().Trim() == "MOD" || code.ToUpper().Trim() == "TRAN") return null;
            if (code.ToUpper().Trim() == "CANA") return ExpenseTreatment.Accelerate;
            if (code.ToUpper().Trim() == "CANC") return ExpenseTreatment.Reverse;
            if (code.ToUpper().Trim() == CANCELLATION_REASON_CANE) return ExpenseTreatment.ContinuetoExpense;
            if (code.ToUpper().Trim() == "CANT")
            {
                return TranslateCancellationReason(CancellationReason.Termination, expenseTreatmentCode);
            }
            throw new ArgumentException("Cannot translate " + code + " to a ExpenseTreatment enum");
        }

        [Trace]
        public string TranslateCancellationReason(CancellationReason code, ExpenseTreatment? expenseTreatment = null)
        {
            if (code == CancellationReason.Termination) return "CANT";
            if (code == CancellationReason.Performance) return "CANP";
            if (code == CancellationReason.Expiration) return "EXP";
            if (code == CancellationReason.Modification) return "MOD";
            if (code == CancellationReason.Cancellation && expenseTreatment == null) return "EXP";
            if (code == CancellationReason.Cancellation && expenseTreatment == ExpenseTreatment.Accelerate) return "CANA";
            if (code == CancellationReason.Cancellation && expenseTreatment == ExpenseTreatment.Reverse) return "CANC";
            if (code == CancellationReason.Cancellation && expenseTreatment == ExpenseTreatment.ContinuetoExpense) return CANCELLATION_REASON_CANE;
            if (code == CancellationReason.Transfer) return "TRAN";
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Trace]
        public ExpenseTreatment? TranslateCancellationReason(CancellationReason code, string expenseTreatmentCode)
        {
            if (code == CancellationReason.Termination && !string.IsNullOrWhiteSpace(expenseTreatmentCode))
            {
                switch (expenseTreatmentCode)
                {
                    case "A":
                        return ExpenseTreatment.Accelerate;
                    case "R":
                        return ExpenseTreatment.Reverse;
                    case "C":
                        return ExpenseTreatment.ContinuetoExpense;
                }
            }

            return null;
        }

        [Trace]
        public string TranslateCancellationReasonCode(CancellationReason? code, ExpenseTreatment? expenseTreatment)
        {
            if (code == CancellationReason.Termination && expenseTreatment.HasValue)
            {
                switch (expenseTreatment)
                {
                    case ExpenseTreatment.Accelerate:
                        return ExpenseTreatmentCode.A.ToString();
                    case ExpenseTreatment.Reverse:
                        return ExpenseTreatmentCode.R.ToString();
                    case ExpenseTreatment.ContinuetoExpense:
                        return ExpenseTreatmentCode.C.ToString();
                }
            }

            return null;
        }

        [Trace]
        public string TranslateLongTimeUnit(string code)
        {
            if (code.ToUpper().Trim() == "DAY(S)") return "D";
            if (code.ToUpper().Trim() == "MONTH(S)") return "M";
            if (code.ToUpper().Trim() == "QUARTER(S)") return "Q";
            if (code.ToUpper().Trim() == "YEAR(S)") return "Y";
            throw new ArgumentException("Cannot translate " + code + " to a short time unit");
        }

        [Trace]
        public string TranslateShortTimeUnit(string code)
        {
            if (code.ToUpper().Trim() == "D") return "Day(s)";
            if (code.ToUpper().Trim() == "M") return "Month(s)";
            if (code.ToUpper().Trim() == "Q") return "Quarter(s)";
            if (code.ToUpper().Trim() == "Y") return "Year(s)";
            throw new ArgumentException("Cannot translate " + code + " to a long time unit");
        }

        [Trace]
        public string TranslateTranferAwardType(AwardType code)
        {

            if (code == AwardType.ISO) return "I";
            if (code == AwardType.NQSO) return "N";
            if (code == AwardType.SSAR) return "S";
            if (code == AwardType.CSAR) return "C";
            if (code == AwardType.PNQ) return "P";
            if (code == AwardType.RSA) return "R";
            if (code == AwardType.RSP) return "T";
            if (code == AwardType.RSU) return "U";
            if (code == AwardType.PSS) return "V";
            if (code == AwardType.CRSU) return "W";
            if (code == AwardType.PSU) return "X";
            if (code == AwardType.CPSU) return "Y";
            if (code == AwardType.PSA) return "A";
            if (code == AwardType.PSSB) return "B";
            if (code == AwardType.PSSM) return "M";
            if (code == AwardType.PSSH) return "H";
            if (code == AwardType.PSUB) return "L";
            if (code == AwardType.PSUM) return "E";
            if (code == AwardType.PSUH) return "Q";
            if (code == AwardType.PSUB) return "K";
            if (code == AwardType.CPSUM) return "J";
            if (code == AwardType.CPSUH) return "D";
            if (code == AwardType.PIU) return "O";
            if (code == AwardType.PIU) return "Z";
            throw new ArgumentException("Cannot translate " + code + " to a AwardType enum");
        }

        /// <summary>
        /// Convert banking award type to hybrid award type
        /// </summary>
        /// <param name="awardType"></param>
        /// <param name="isHybridModel"></param>
        /// <param name="isPerformanceHybridEnabled"></param>
        /// <returns></returns>

        [Trace]
        public AwardType TranslateBankingToHybridAwardType(AwardType awardType, bool isHybridModel, bool isPerformanceHybridEnabled)
        {
            if (isHybridModel && isPerformanceHybridEnabled)
            {
                switch (awardType)
                {
                    case AwardType.CPSUB:
                        return AwardType.CPSUH;
                    case AwardType.PSSB:
                        return AwardType.PSSH;
                    case AwardType.PSUB:
                        return AwardType.PSUH;
                    default:
                        return awardType;
                }
            }
            else
                return awardType;
        }
    }
}
