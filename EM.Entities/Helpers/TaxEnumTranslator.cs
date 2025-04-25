using System;
using System.Linq.Expressions;
using EM.BusinessLogic.Taxes.Enums;
using Datadog.Trace.Annotations;

namespace EM.Entities.Helpers
{
    public class TaxEnumTranslator
    {
        [Trace]
        public TaxPaymentMethod TranslateTaxPaymentMethod(string code)
        {
            if (string.IsNullOrEmpty(code) || code.ToUpper().Trim() == "" || code.ToUpper().Trim() == "X" || code.ToUpper().Trim() == "NONE") return TaxPaymentMethod.Undefined;
            if (code.ToUpper().Trim() == "CASH") return TaxPaymentMethod.CashCheck;
            if (code.ToUpper().Trim() == "ACCOUNT") return TaxPaymentMethod.FromAccount;
            if (code.ToUpper().Trim() == "LOAN") return TaxPaymentMethod.Loan;
            if (code.ToUpper().Trim() == "PAYROLL") return TaxPaymentMethod.PayrollWithholding;
            if (code.ToUpper().Trim() == "PROCEEDS") return TaxPaymentMethod.FromSaleProceeds;
            if (code.ToUpper().Trim() == "STC") return TaxPaymentMethod.SellToCover;
            if (code.ToUpper().Trim() == "STOCKSWAP") return TaxPaymentMethod.StockSwap;
            if (code.ToUpper().Trim() == "WHTC") return TaxPaymentMethod.WithholdToCover;
            if (code.ToUpper().Trim() == "SA") return TaxPaymentMethod.SellAll;
            throw new ArgumentException("Cannot translate " + code + " to a TaxPaymentMethod enum");
        }


        public static Expression<Func<string, TaxPaymentMethod>> GetTaxPaymentMethodTranslator()
        {
            return x =>
                x.ToUpper().Trim() == "CASH" ? TaxPaymentMethod.CashCheck :
                x.ToUpper().Trim() == "ACCOUNT" ? TaxPaymentMethod.FromAccount :
                x.ToUpper().Trim() == "LOAN" ? TaxPaymentMethod.Loan :
                x.ToUpper().Trim() == "PAYROLL" ? TaxPaymentMethod.PayrollWithholding :
                x.ToUpper().Trim() == "PROCEEDS" ? TaxPaymentMethod.FromSaleProceeds :
                x.ToUpper().Trim() == "STC" ? TaxPaymentMethod.SellToCover :
                x.ToUpper().Trim() == "STOCKSWAP" ? TaxPaymentMethod.StockSwap :
                x.ToUpper().Trim() == "WHTC" ? TaxPaymentMethod.WithholdToCover :
                x.ToUpper().Trim() == "SA" ? TaxPaymentMethod.SellAll :
                TaxPaymentMethod.Undefined;
        }

        [Trace]
        public string TranslateTaxPaymentMethod(TaxPaymentMethod code)
        {
            if (code == TaxPaymentMethod.CashCheck) return "CASH";
            if (code == TaxPaymentMethod.FromAccount) return "ACCOUNT";
            if (code == TaxPaymentMethod.Loan) return "LOAN";
            if (code == TaxPaymentMethod.PayrollWithholding) return "PAYROLL";
            if (code == TaxPaymentMethod.SellToCover) return "STC";
            if (code == TaxPaymentMethod.StockSwap) return "STOCKSWAP";
            if (code == TaxPaymentMethod.WithholdToCover) return "WHTC";
            if (code == TaxPaymentMethod.SellAll) return "SA";
            if (code == TaxPaymentMethod.FromSaleProceeds) return "PROCEEDS";
            if (code == TaxPaymentMethod.Undefined) return "";

            throw new ArgumentException("Unsupported value for " + code);
        }

        [Trace]
        public TaxEventType TranslateRSTaxEventType(string code)
        {
            if (code.ToUpper().Trim() == "NV") return TaxEventType.VestWithRelease;
            if (code.ToUpper().Trim() == "DV") return TaxEventType.VestWithDeferral;
            if (code.ToUpper().Trim() == "CRSUPAYOUT") return TaxEventType.CRSUPayoutWithRelease;
            if (code.ToUpper().Trim() == "CPSUPAYOUT") return TaxEventType.CPSUPayoutWithRelease;
            if (code.ToUpper().Trim() == "DR") return TaxEventType.DeferredRelease;
            if (code.ToUpper().Trim() == "83B") return TaxEventType._83b;
            if (code.ToUpper().Trim() == "RSUREDATE") return TaxEventType.RSURetirementEligibilityDate;
            if (code.ToUpper().Trim() == "RSUREVESTWREL") return TaxEventType.RSUVestWithReleaseAfterRetirementEligibility;
            if (code.ToUpper().Trim() == "RSUREVESTWDEF") return TaxEventType.RSUVestWithDeferralAfterRetirementEligibility;
            if (code.ToUpper().Trim() == "RSAREDATE") return TaxEventType.RSARetirementEligibilityDate;
            if (code.ToUpper().Trim() == "RSAREVESTWREL") return TaxEventType.RSAVestWithReleaseAfterRetirementEligibility;
            if (code.ToUpper().Trim() == "RSAREVESTWDEF") return TaxEventType.RSAVestWithDeferralAfterRetirementEligibility;
            if (code.ToUpper().Trim() == "DEUVESTNOTREL") return TaxEventType.DEUVestedNotReleased;
            if (code.ToUpper().Trim() == "VR83B") return TaxEventType.VR83b;
            throw new ArgumentException("Cannot translate " + code + " to a TaxEventType enum");
        }

        [Trace]
        public string TranslateRSTaxEventType(TaxEventType code)
        {
            if (code == TaxEventType.VestWithRelease) return "NV";
            if (code == TaxEventType.VestWithDeferral) return "DV";
            if (code == TaxEventType.CRSUPayoutWithRelease) return "CRSUPayout";
            if (code == TaxEventType.CPSUPayoutWithRelease) return "CPSUPayout";
            if (code == TaxEventType.DeferredRelease) return "DR";
            if (code == TaxEventType._83b) return "83b";
            if (code == TaxEventType.RSURetirementEligibilityDate) return "RSUREDate";
            if (code == TaxEventType.RSUVestWithReleaseAfterRetirementEligibility) return "RSUREVestWRel";
            if (code == TaxEventType.RSUVestWithDeferralAfterRetirementEligibility) return "RSUREVestWDef";
            if (code == TaxEventType.RSARetirementEligibilityDate) return "RSAREDate";
            if (code == TaxEventType.RSAVestWithReleaseAfterRetirementEligibility) return "RSAREVestWRel";
            if (code == TaxEventType.RSAVestWithDeferralAfterRetirementEligibility) return "RSAREVestWDef";
            if (code == TaxEventType.DEUVestedNotReleased) return "DEUVestNotRel";
            if (code == TaxEventType.VR83b) return "VR83b";
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Trace]
        public TaxItemType TranslateTaxItemType(string code)
        {
            if (code.ToUpper().Trim() == "R") return TaxItemType.Rate;
            if (code.ToUpper().Trim() == "A") return TaxItemType.Amount;
            throw new ArgumentException("Cannot translate " + code + " to a TaxItemType enum");
        }

        [Trace]
        public static Expression<Func<string, TaxItemType>> TranslateTaxItemType()
        {
            return code =>
                code.ToUpper().Trim() == "R" ? TaxItemType.Rate :
                code.ToUpper().Trim() == "A" ? TaxItemType.Amount :
                default;
        }

        [Trace]
        public string TranslateTaxItemType(TaxItemType code)
        {
            if (code == TaxItemType.Rate) return "R";
            if (code == TaxItemType.Amount) return "A";
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Trace]
        public TaxAddressApplication TranslateTaxAddressApplication(string code)
        {
            if (code.ToUpper().Trim() == "RESI") return TaxAddressApplication.Residence;
            if (code.ToUpper().Trim() == "HOME") return TaxAddressApplication.Home;
            if (code.ToUpper().Trim() == "WORK") return TaxAddressApplication.Work;
            if (code.ToUpper().Trim() == "HOST") return TaxAddressApplication.Host;
            if (code.ToUpper().Trim() == "TXGP") return TaxAddressApplication.TaxGroup;
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Trace]
        public string TranslateTaxAddressApplication(TaxAddressApplication code)
        {
            if (code == TaxAddressApplication.Residence) return "RESI";
            if (code == TaxAddressApplication.Work) return "WORK";
            if (code == TaxAddressApplication.Home) return "HOME";
            if (code == TaxAddressApplication.Host) return "HOST";
            if (code == TaxAddressApplication.TaxGroup) return "TXGP";
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Trace]
        public static Expression<Func<string, TaxAddressApplication>> TranslateTaxAddressApplication()
        {
            return x =>
                x.ToUpper().Trim() == "RESI" ? TaxAddressApplication.Residence :
                x.ToUpper().Trim() == "HOME" ? TaxAddressApplication.Home :
                x.ToUpper().Trim() == "WORK" ? TaxAddressApplication.Work :
                x.ToUpper().Trim() == "HOST" ? TaxAddressApplication.Host :
                x.ToUpper().Trim() == "TXGP" ? TaxAddressApplication.TaxGroup :
                default;
        }
    }
}
