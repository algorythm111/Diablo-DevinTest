using System;
using System.Collections.Generic;
using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Users;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IESPPOfferingPeriodsRepository
    {
        List<ESPPOfferingPeriod> GetEsppOfferingPeriodsList(int companyId);
        List<ESPPOfferingPeriod> GetEsppOfferingPeriodsListbyPlanId(int companyId,int planId);
        List<ESPPOfferingPeriod> GetEsppOfferingPeriodsListByEquityHolderId(int companyId, int equityHolderId);
        List<ESPPOfferingPeriodShallow> GetEsppOfferingPeriodsListByEquityHolderIdShallow(int companyId, int equityHolderId, bool includeResetOfferingPeriods);
        List<ESPPOfferingPeriodShallow> GetEsppOfferingPeriodsListByEquityHolderCode(int companyId, string equityHolderCode, bool includeResetOfferingPeriods);
        ESPPOfferingPeriod GetEsppOfferingPeriod(int companyId, int offeringPeriodId);
        ESPPOfferingPeriod GetEsppOfferingPeriod(int companyId, string offeringPeriodNumber);

        ISaveResult SaveOfferingPeriod(int companyId, ESPPOfferingPeriod period);
        ISaveResult DeleteOfferingPeriod(int companyId, int offeringPeriodId);

        List<ESPPPurchasePeriod> GetPurchasePeriods(int companyId, int offeringPeriodId);
        ESPPPurchasePeriod GetPurchasePeriod(int companyId, int offeringPeriodId, int purchasePeriodId);
        ISaveResult SavePurchasePeriod(int companyId, int offeringPeriod, ESPPPurchasePeriod purchasePeriod);
        List<ESPPEnrollmentPeriod> GetEnrollmentPeriods(int companyId, int offeringPeriodId);
        ISaveResult SaveEnrollmentPeriod(int companyId, int offeringPeriodId, ESPPEnrollmentPeriod enrollmentPeriod);
        ISaveResult DeleteEnrollmentPeriod(int companyId, int offeringPeriodId, int enrollmentPeriodId);

        List<ESPPEnrollment> GetOfferingPeriodEnrollments(int companyId, int offeringPeriodId, int? enrollmentId);
        string CheckForOverlappingOPs(int companyId, int enrollmentPeriod, int equityHolderId);
        List<ESPPElection> GetOfferingPeriodEnrollmentHistory(int companyId, int offeringPeriodId, int enrollmentId, int pageSize, int pageNum, Dictionary<string, List<string>> filters = null, string sortColumn = "Id", bool sortDescending = false);
        int CountOfferingPeriodEnrollmentHistory(int companyId, int offeringPeriodId, int enrollmentId, Dictionary<string, List<string>> filters = null);
        ESPPEnrollment GetEnrollment(int companyId, int offeringPeriodId, int enrollmentId);
        ISaveResult CreateEnrollment(int companyId, int offeringPeriodId, ESPPEnrollment enrollment, int userId, int sessionId);
        //ISaveResult UpdateEnrollment(int companyId, int offeringPeriodId, ESPPEnrollment enrollment, int userId, int sessionId);
        ISaveResult DeleteEnrollment(int companyId, int enrollmentId);
        ISaveResult SaveEnrollmentResidualHandling(int offeringPeriodId, ESPPEnrollment enrollment);
        ISaveResult setGrantDateMVForEnrollments(int inOfferingPeriodId);
        ISaveResult updateResidualSettingToPlan(int inOfferingPeriodId);
        
        ISaveResult DeleteEnrollmentBatch(int companyId, int[] enrollmentIds, SessionValues session);
        ISaveResult AddMidCyleElection(int companyId, int offeringPeriodId, int enrollmentId, ESPPElection election, int userId, int sessionId, bool isDateChanged,string type);
        ISaveResult DeleteMidCycleElection(int enrollmentId, DateTime electionDate);

        ISaveResult DeleteElection(int enrollmentId, DateTime electionDate, char electionType);

        List<ESPPEligibility> GetOfferingPeriodEligibilities(int companyId, int offeringPeriodId);

        List<ESPPEligibility> GetOfferingPeriodEligibilitiesWithPaging(int companyId, int offeringPeriodId, int pageSize, int pageNum, Dictionary<string, List<string>> filters = null, string sortColumn = "Id", bool sortDescending = false);
        int CountOfferingPeriodEligibilities(int companyId, int offeringPeriodId, Dictionary<string, List<string>> filters = null);

        ESPPEligibility GetEligibilityDetails(int companyId, int eligibilityId);
        ISaveResult AddEligibility(int companyId, int userId, ESPPEligibility eligibility);
        ISaveResult UpdateEligibilty(int companyId, int userId, ESPPEligibility eligibility);
        ISaveResult DeleteEligibilty(int companyId, int eligibilityId);
        List<EquityHolder> GetEnrollmentParticipantList(int companyId, int userId, int offeringPeriodId, int enrollmentPeriodId, string searchTerm);

        //37294  
        //List<ESPPEligibility> GetEligibilityParticipantList(int companyId, string searchTerm);
        List<ESPPEligibility> GetEligibilityParticipantList(int companyId, string searchTerm, int enrollmentPeriodId);


        List<ESPPContribution> GetPurchasePeriodContributions(int companyId, int purchasePeriodId, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = "Id", bool sortDescending = false);
        ISaveResult SavePurchasePeriodContribution(int companyId, ESPPContribution contribution, int userId);
        ISaveResult DeletePurchasePeriodContribution(int companyId, int transactionId);
        ISaveResult DeleteAllContributions(int purchasePeriodId);
        int CountContributions(int companyId, int purchasePeriodId, Dictionary<string, List<string>> filters = null);

        List<ESPPPurchase> GetPurchasePeriodPurchases(int companyId, int purchasePeriodId, int pageSize, int page,
            Dictionary<string, List<string>> filters = null, string sortColumn = "Id", bool sortDescending = false);
        List<ESPPPurchase> GetPurchasePeriodMasterPurchases(int companyId);
        ISaveResult SavePurchase(int companyId, int planId, int offeringPeriodId, int purchasePeriodId, DateTime purchaseDate, decimal purchasePrice, int userId, int isTrial, DateTime? settlementDate, int[] equityholderIds);
        int GetAvailableShares(int planId, DateTime purchaseDate);

        bool AreResidualsUsedInNextPurchase(int purchasePeriodId);

        DateTime? GetFiscalCalendarYear(int offeringPeriodId, DateTime purchaseDate);
        Tuple<int, List<ESPPPurchase>> PreviewPurchase(int companyId, int planId, int offeringPeriodId,
            int purchasePeriodId, DateTime purchaseDate, decimal purchasePrice,
            int userId, int isTrial, DateTime? settlementDate,  DateTime? availableForSaleDate, int pageSize, int page, Dictionary<string, List<string>> filters = null,
            string sortColumn = "Id", bool sortDescending = false);
        Tuple<int, List<ESPPPurchase>> GetPurchasePeriodPurchasesWithSprocNew(int companyId, int userId, int purchasePeriodId, int includetemptable, int pageSize, int page,
            Dictionary<string, List<string>> filters = null, string sortColumn = "Id", bool sortDescending = false);
        ISaveResult SaveIndividualPurchase(int companyId, ESPPPurchase purchase, int userId);
        ISaveResult DeletePurchase(int companyId, int transactionId, int userId);

        ISaveResult DeletePurchaseBatch(int[] purchaseTransactionIds, int userId);
        ISaveResult DeleteEntirePurchase(int companyId, int purchasePeriodId, int userId);
        Tuple<int, List<TempEnrollments>> GetEnrollmentsWithSprocNew(int companyId, int userId,int offeringPeriodId,
            int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = "Id",
            bool sortDescending = false);

        string GetEnrollmentCurrencyForEquityHolder(int companyId, int offeringPeriodId, int purchasePeriodId, int equityHolderId);
        List<EquityHolder> GetEquityholderListForContribution(int companyId, int offeringPeriodId,
            int purchasePeriodId, string searchTerm, int page, int pageSize);

        int CountEquityholderListForContribution(int companyId, int offeringPeriodId, int purchasePeriodId,
            string searchTerm);
        ISaveResult UndoActivateOfferingPeriod(int companyId, int offeringPeriodId);
        ISaveResult SaveActivateOfferingPeriod(int inFromOpId, int inActivateOpId, string inRollFwdType, int inInclude, int inWithdraw,  int userId, List<EquityHolder> equityholders = null);
        Tuple<int, List<ESPPActivationResult>> PreviewActivationResult(int inFromOpId, int inActivateOpId, string inRollFwdType,  int inInclude, int inWithdraw,  int userId, int pageSize, int page, List<EquityHolder> equityholders = null);
        Tuple<int, List<ESPPActivationRefund>> PreviewActivationRefund(int inFromOpId, int inActivateOpId, string inRollFwdType,  int inInclude, int inWithdraw, int userId, int pageSize, int page, List<EquityHolder> equityholders = null);
        List<ESPPOfferingPeriod> GetOfferingPeriodsListForActivation(int offeringPeriodId);
        int GetActiveEnrollmentPeriod(int offeringPeriodId);
        int GetActiveEnrollmentPeriodId(int offeringPeriodId);

        ESPPEligibilityOptions GetEsppEligibilityOptions(int companyId);
        Tuple<int, List<ESPPEnrollmentList>> GetESPPEnrollmentList(int companyId, int pageSize, int page,
                    Dictionary<string, List<string>> filters = null, string sortColumn = "Id", bool sortDescending = false);
        string GetContinueWithPurchase(int purchasePeriodId);
        string GetCompensationCountryCurrency(int equityHolderId, int companyId);
        void SetRestrictionPredicate(int userId, int companyId);
    }
}