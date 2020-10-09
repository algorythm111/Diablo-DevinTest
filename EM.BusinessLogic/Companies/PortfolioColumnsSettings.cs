namespace EM.BusinessLogic.Companies
{
    public class PortfolioColumnsSettings
    {
        // Stock Option columns
        public bool SOAction { get; set; }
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
        public bool SONetShares { get; set; }
        public bool SONetShareValues { get; set; }
        public bool SOSharesWithheldForTaxes { get; set; }
        public bool SOGrantExpiration { get; set; }
        public bool SOTotal { get; set; }

        //Restricted Awards Columns
        public bool RAAction { get; set; }
        public bool RAGrantNumber { get; set; }
        public bool RAGrantDate { get; set; }
        public bool RAGrantType { get; set; }
        public bool RAMarketPriceAtGrant { get; set; }
        public bool RAPlan { get; set; }
        public bool RAGranted { get; set; }
        public bool RAVested { get; set; }
        public bool RAReleased { get; set; }
        public bool RACancelled { get; set; }
        public bool RAUnvested { get; set; }
        public bool RAReleasable { get; set; }
        public bool RADeferredVested { get; set; }
        public bool RAValueAtVest { get; set; }
        public bool RACurrentMarketPrice { get; set; }
        public bool RAVestedValue { get; set; }
        public bool RAUnvestedValue { get; set; }
        public bool RANetShares { get; set; }
        public bool RANetShareValues { get; set; }
        public bool RASharesWithheldForTaxes { get; set; }
        public bool RATotal { get; set; }
        public bool RADeferredVestedValue { get; set; }

        //Performance Awards Columns
        public bool PAAction { get; set; }
        public bool PAGrantNumber { get; set; }
        public bool PAGrantDate { get; set; }
        public bool PAGrantType { get; set; }
        public bool PAValueAtGrantPerShare { get; set; }
        public bool PAPlan { get; set; }
        public bool PAGranted { get; set; }
        public bool PAEarnableShares { get; set; }
        public bool PAEarnableSharesValue { get; set; }
        public bool PAVested { get; set; }
        public bool PAReleased { get; set; }
        public bool PACancelled { get; set; }
        public bool PAUnvested { get; set; }
        public bool PAValueAtVest { get; set; }
        public bool PAReleasable { get; set; }
        public bool PADeferredVested { get; set; }
        public bool PACurrentMarketPrice { get; set; }
        public bool PAVestedValue { get; set; }
        public bool PAUnvestedValue { get; set; }
        public bool PANetShares { get; set; }
        public bool PANetShareValues { get; set; }
        public bool PASharesWithheldForTaxes { get; set; }
        public bool PATotal { get; set; }
        public bool PADeferredVestedValue { get; set; }

        //Convertible Debt Columns
        public bool CDAction { get; set; }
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
        public bool CDTotal { get; set; }

        //SAFE Columns
        public bool SFAction { get; set; }
        public bool SFId { get; set; }
        public bool SFIssueDate { get; set; }
        public bool SFPrincipal { get; set; }
        public bool SFConversionPrice { get; set; }
        public bool SFDiscount { get; set; }
        public bool SFDiscountPrice { get; set; }
        public bool SFEstimatedConversionShares { get; set; }
        public bool SFConversionSecurity { get; set; }
        public bool SFConverted { get; set; }
        public bool SFConversionDate { get; set; }
        public bool SFTotal { get; set; }

        //Performance Option Columns
        public bool POAction { get; set; }
        public bool POGrantNumber { get; set; }
        public bool POGrantDate { get; set; }
        public bool POGrantExpiration { get; set; }
        public bool POGrantType { get; set; }
        public bool POGrantPrice { get; set; }
        public bool POPlan { get; set; }
        public bool POGranted { get; set; }
        public bool POEarnableShares { get; set; }
        public bool POEarnableSharesValue { get; set; }
        public bool POVestedExercisable { get; set; }
        public bool POExcercised { get; set; }
        public bool POExcercisePending { get; set; }
        public bool POCancelled { get; set; }
        public bool POExcercisable { get; set; }
        public bool POUnvested { get; set; }
        public bool POCurrentMarketPrice { get; set; }
        public bool POVestedValue { get; set; }
        public bool POUnvestedValue { get; set; }
        public bool POExercisableValue { get; set; }
        public bool PONetShares { get; set; }
        public bool PONetSharesValue { get; set; }
        public bool POSharesWithheldForTaxes { get; set; }
        public bool POTotal { get; set; }
      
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

        //Holdings
        public bool HDAcquiredDate { get; set; }
        public bool HDSource { get; set; }
        public bool HDCostBasis { get; set; }
        public bool HDQuantity { get; set; }
        public bool HDTransferred { get; set; }
        public bool HDPendingSale { get; set; }
        public bool HDAvailable { get; set; }
        public bool HDEstimatedGain { get; set; }
        public bool HDEstimatedProceed { get; set; }
        public bool HDAvailableSaleDate { get; set; }

        // Profit Interest
        public bool PIGrantAgreementAction { get; set; }
        public bool PIGrantNumber { get; set; }
        public bool PIGrantDate { get; set; }
        public bool PIGrantType { get; set; }
        public bool PIGrantPrice { get; set; }
        public bool PIValueAtGrant { get; set; }
        public bool PIPlan { get; set; }
        public bool PIGranted { get; set; }
        public bool PIVested { get; set; }
        public bool PIUnvested { get; set; }
        public bool PIReleased { get; set; }
        public bool PICancelled { get; set; }
        public bool PICurrentFairValue { get; set; }
        public bool PIVestedValue { get; set; }
        public bool PIUnvestedValue { get; set; }
        public bool PITotalRow { get; set; }

        //Warrants
        public bool WRWarrantNumber { get; set; }
        public bool WRIssueDate { get; set; }
        public bool WRExpirationDate { get; set; }
        public bool WRSharePrice { get; set; }
        public bool WRShares { get; set; }
        public bool WRStatus { get; set; }
        public bool WRClass { get; set; }
        public bool WRCancellationDate { get; set; }
        public bool WRTotal { get; set; }

    }
}
