namespace EM.BusinessLogic.Companies
{
    public class PortfolioColumnsSettings
    {
        // Stock Option columns
        public bool SOGrantNumber { get; set; }
        public bool SOGrantDate { get; set; }
        public bool SOGrantType { get; set; }
        public bool SOGrantPrice { get; set; }
        public bool SOPlan { get; set; }
        public bool SOGranted { get; set; }
        public bool SOVested { get; set; }
        public bool SOExercised { get; set; }
        public bool SOCancelled { get; set; }
        public bool SOExercisable { get; set; }
        public bool SOUnvested { get; set; }
        public bool SOCurrMktShare { get; set; }
        public bool SOVestedValue { get; set; }
        public bool SOUnvestedValue { get; set; }
        public bool SOExercisableValue { get; set; }
        public bool SOExercisePending { get; set; }

        //Restricted Awards Columns
        public bool RAGrantNumber { get; set; }
        public bool RAGrantDate { get; set; }
        public bool RAGrantType { get; set; }
        public bool RAValAtGrant { get; set; }
        public bool RAPlan { get; set; }
        public bool RAGranted { get; set; }
        public bool RAVested { get; set; }
        public bool RAReleased { get; set; }
        public bool RACancelled { get; set; }
        public bool RAUnvested { get; set; }
        public bool RACurrMktShare { get; set; }
        public bool RAVestedValue { get; set; }
        public bool RAUnvestedValue { get; set; }
        public bool RAReleasable { get; set; }
        public bool RADeferredVested { get; set; }

        //Performance Awards Columns
        public bool PAGrantNumber { get; set; }
        public bool PAGrantDate { get; set; }
        public bool PAGrantType { get; set; }
        public bool PAValAtGrant { get; set; }
        public bool PAPlan { get; set; }
        public bool PAGranted { get; set; }
        public bool PAVested { get; set; }
        public bool PAReleased { get; set; }
        public bool PACancelled { get; set; }
        public bool PAUnvested { get; set; }
        public bool PACurrMktShare { get; set; }
        public bool PAVestedValue { get; set; }
        public bool PAUnvestedValue { get; set; }
        public bool PAReleasable { get; set; }
        public bool PADeferredVested { get; set; }

        //Convertible Debt Columns
        public bool CDId { get; set; }
        public bool CDIssueDate { get; set; }
        public bool CDPrincipal { get; set; }
        public bool CDInterestRate { get; set; }
        public bool CDInterestAccrued { get; set; }
        public bool CDConversionPrice { get; set; }
        public bool CDDiscountPercent { get; set; }
        public bool CDDiscountPrice { get; set; }
        public bool CDEstimatedConversionShares { get; set; }
        public bool CDConversionSecurity { get; set; }
        public bool CDConverted { get; set; }
        public bool CDConversionDate { get; set; }
        public bool CDMaturityDate { get; set; }

        //SAFE Columns
        public bool SFId { get; set; }
        public bool SFIssueDate { get; set; }
        public bool SFPrincipal { get; set; }
        public bool SFConversionPrice { get; set; }
        public bool SFDiscountPercent { get; set; }
        public bool SFDiscountPrice { get; set; }
        public bool SFEstimatedConversionShares { get; set; }
        public bool SFConversionSecurity { get; set; }
        public bool SFConverted { get; set; }
        public bool SFConversionDate { get; set; }

        //Performance Options Columns
        public bool POGrantNumber { get; set; }
        public bool POAction { get; set; }
        public bool POGrantType { get; set; }
        public bool POGrantDate { get; set; }
        public bool POSharesGranted { get; set; }
        public bool POUnvestedOutstanding { get; set; }
        public bool POExcercised { get; set; }
        public bool POExcercisable { get; set; }
        public bool POGrantPrice { get; set; }

        //Cash Dividends Columns
        public bool DIDivId { get; set; }
        public bool DITransactionId { get; set; }
        public bool DISequenceNumber { get; set; }
        public bool DIRecordDate { get; set; }
        public bool DIPaymentDate { get; set; }
        public bool DISecurityAwardType { get; set; }
        public bool DICashPerShareUnit { get; set; }
        public bool DISharesUnitsHeld { get; set; }
        public bool DICashValue { get; set; }
        public bool DITotal { get; set; }

        public PortfolioColumnsSettings()
        { }

        public PortfolioColumnsSettings(bool sOGrantNumber, bool sOGrantDate, bool sOGrantType, bool sOGrantPrice,
            bool sOPlan, bool sOGranted, bool sOVested, bool sOExercised, bool sOCancelled, bool sOExercisable,
            bool sOUnvested, bool sOCurrMktShare, bool sOVestedValue, bool sOUnvestedValue, bool sOExercisableValue, bool sOExercisePending,
            bool rAGrantNumber, bool rAGrantDate, bool rAGrantType, bool rAValAtGrant, bool rAPlan, bool rAGranted,
            bool rAVested, bool rAReleased, bool rACancelled, bool rAUnvested, bool rACurrMktShare, bool rAVestedValue,
            bool rAUnvestedValue, bool rAReleasable, bool rADeferredVested,
            bool pAGrantNumber, bool pAGrantDate, bool pAGrantType, bool pAValAtGrant, bool pAPlan, bool pAGranted,
            bool pAVested, bool pAReleased, bool pACancelled, bool pAUnvested, bool pACurrMktShare, bool pAVestedValue,
            bool pAUnvestedValue, bool pAReleasable, bool pADeferredVested, bool cDId, bool cDIssueDate, bool cDPrincipal,
            bool cDInterestRate, bool cDInterestAccrued, bool cDConversionPrice, bool cDDiscountPercent, bool cDDiscountPrice,
            bool cDEstimatedConversionShares, bool cDConversionSecurity, bool cDConverted, bool cDConversionDate,
            bool cDMaturityDate, bool sFId, bool sFIssueDate, bool sFPrincipal, bool sFConversionPrice, bool sFDiscountPercent,
            bool sFDiscountPrice, bool sFEstimatedConversionShares, bool sFConversionSecurity, bool sFConverted, bool sFConversionDate,
            bool pOGrantNumber, bool pOAction, bool pOGrantType, bool pOGrantDate, bool pOSharesGranted, bool pOUnvestedOutstanding,
            bool pOExcercised, bool pOExcercisable, bool pOGrantPrice, bool dIDivId, bool dITransactionId, bool dISequenceNumber,
            bool dIRecordDate, bool dIPaymentDate, bool dISecurityAwardType, bool dICashPerShareUnit, bool dISharesUnitsHeld, 
            bool dICashValue, bool dITotal)
        {
            SOGrantNumber = sOGrantNumber;
            SOGrantDate = sOGrantDate;
            SOGrantType = sOGrantType;
            SOGrantPrice = sOGrantPrice;
            SOPlan = sOPlan;
            SOGranted = sOGranted;
            SOVested = sOVested;
            SOExercised = sOExercised;
            SOCancelled = sOCancelled;
            SOExercisable = sOExercisable;
            SOUnvested = sOUnvested;
            SOCurrMktShare = sOCurrMktShare;
            SOVestedValue = sOVestedValue;
            SOUnvestedValue = sOUnvestedValue;
            SOExercisableValue = sOExercisableValue;
            SOExercisePending = sOExercisePending;
            RAGrantNumber = rAGrantNumber;
            RAGrantDate = rAGrantDate;
            RAGrantType = rAGrantType;
            RAValAtGrant = rAValAtGrant;
            RAPlan = rAPlan;
            RAGranted = rAGranted;
            RAVested = rAVested;
            RAReleased = rAReleased;
            RACancelled = rACancelled;
            RAUnvested = rAUnvested;
            RACurrMktShare = rACurrMktShare;
            RAVestedValue = rAVestedValue;
            RAUnvestedValue = rAUnvestedValue;
            RAReleasable = rAReleasable;
            RADeferredVested = rADeferredVested;
            PAGrantNumber = pAGrantNumber;
            PAGrantDate = pAGrantDate;
            PAGrantType = pAGrantType;
            PAValAtGrant = pAValAtGrant;
            PAPlan = pAPlan;
            PAGranted = pAGranted;
            PAVested = pAVested;
            PAReleased = pAReleased;
            PACancelled = pACancelled;
            PAUnvested = pAUnvested;
            PACurrMktShare = pACurrMktShare;
            PAVestedValue = pAVestedValue;
            PAUnvestedValue = pAUnvestedValue;
            PAReleasable = pAReleasable;
            PADeferredVested = pADeferredVested;
            CDId = cDId;
            CDIssueDate = cDIssueDate;
            CDPrincipal = cDPrincipal;
            CDInterestRate = cDInterestRate;
            CDInterestAccrued = cDInterestAccrued;
            CDConversionPrice = cDConversionPrice;
            CDDiscountPercent = cDDiscountPercent;
            CDDiscountPrice = cDDiscountPrice;
            CDEstimatedConversionShares = cDEstimatedConversionShares;
            CDConversionSecurity = cDConversionSecurity;
            CDConverted = cDConverted;
            CDConversionDate = cDConversionDate;
            CDMaturityDate = cDMaturityDate;
            SFId = sFId;
            SFIssueDate = sFIssueDate;
            SFPrincipal = sFPrincipal;
            SFConversionPrice = sFConversionPrice;
            SFDiscountPercent = sFDiscountPercent;
            SFDiscountPrice = sFDiscountPrice;
            SFEstimatedConversionShares = sFEstimatedConversionShares;
            SFConversionSecurity = sFConversionSecurity;
            SFConverted = sFConverted;
            SFConversionDate = sFConversionDate;
            POGrantNumber = pOGrantNumber;
            POAction = pOAction;
            POGrantType = pOGrantType;
            POGrantDate = pOGrantDate;
            POSharesGranted = pOSharesGranted;
            POUnvestedOutstanding = pOUnvestedOutstanding;
            POExcercised = pOExcercised;
            POExcercisable = pOExcercisable;
            POGrantPrice = pOGrantPrice;
            DIDivId = dIDivId;
            DITransactionId = dITransactionId;
            DISequenceNumber = dISequenceNumber;
            DIRecordDate = dIRecordDate;
            DIPaymentDate = dIPaymentDate;
            DISecurityAwardType = dISecurityAwardType;
            DICashPerShareUnit = dICashPerShareUnit;
            DISharesUnitsHeld = dISharesUnitsHeld;
            DICashValue = dICashValue;
            DITotal = dITotal;
        }
    }
}
