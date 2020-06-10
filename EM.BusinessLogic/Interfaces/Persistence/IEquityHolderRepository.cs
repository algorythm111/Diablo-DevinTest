using System;
using System.Collections.Generic;
using EM.BusinessLogic.Common;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Equityholders.Enums;
using EM.BusinessLogic.Interfaces.Results;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IEquityHolderRepository
    {
        int CountEquityholders(int companyID, DateTime asOfDate, Dictionary<string, List<string>> filters = null);
        ICollection<EquityHolder> GetEquityholders(int companyID, int pageSize, int page, DateTime asOfDate, Dictionary<string, List<string>> filters = null, string sortColumn = "Id", bool sortDescending = false);
        Tuple<int, List<EquityHolder>>  GetEquityholdersWithSprocNew(int companyId, int pageSize, int page, DateTime asOfDate, Dictionary<string, List<string>> filters = null, string sortColumn = "Id", bool sortDescending = false);

        List<EquityHolder> GetEsppParticipantsForDisposition(int companyID, DateTime asOfDate,Dictionary<string, List<string>> filters = null, string sortColumn = "Id", bool sortDescending = false);
        List<EquityHolder> GetEsppParticipantsForPurchases(int companyId, int purchasePeriodId);

        bool Exists(int equityHolderID, int companyId);
        EquityHolder FindById(int equityHolderID, int companyId, DateTime asOfDate);
        EquityHolder FindByUserId(int userId, int companyId, DateTime asOfDate);
        EquityHolder FindByEquityholderCode(int companyId, string equityholderCode, bool caseInsensitive = false);
        int? FindIdByQualifier(int companyId, EquityHolderQualifier qualifier);
        ICollection<EquityHolder> FindByIds(ICollection<int> equityHolderIds, int companyId);
        List<EquityHolderDataShallow> GetEquityHolderData(int companyId, int equityHolderId);
        EquityHolderOptions GetEquityHolderOptions(int companyId);
        EquityHolderOptions GetEquityHolderOptionsWithFuture(int companyId);
        ISaveEquityHolderResult CreateEquityHolder(EquityHolder equityHolder, int companyId, int userId);
        ISaveEquityHolderResult UpdateEquityHolder(EquityHolder equityHolder, int companyId, int userId);
        ISaveResult DeleteEquityHolder(int id, int companyId);
        ISaveResult BulkUpdate(int companyID, int userId, int roleID, EquityHolderBulkUpdate bo);
        void SetStatusFlag(int equityHolderId, DateTime asOfDate, int userId, EquityHolderStatus status, string terminationType);
        List<DateSensitivePrimitive> GetCompensationSourcesHistory(int equityHolderId, int companyId);
        List<DateSensitivePrimitive> GetCitizenshipHistory(int equityHolderId, int companyId);
        List<DateSensitivePrimitive> GetExerciseTaxTreatmentHistory(int equityHolderId, int companyId);
        List<DateSensitivePrimitive> GetHomeCountryHistory(int equityHolderId, int companyId);
        List<DateSensitivePrimitive> GetHostCountryHistory(int equityHolderId, int companyId);
        List<DateSensitivePrimitive> GetExpatriateTaxStatusHistory(int equityHolderId, int companyId);
        List<DateSensitivePrimitive> GetRelationshipHistory(int equityHolderId, int companyId);
        List<DateSensitivePrimitive> GetHireDateHistory(int equityHolderId, int companyId);
        List<DateSensitivePrimitive> GetTerminationDateHistory(int equityHolderId, int companyId);
        List<DateSensitivePrimitive> GetTerminationTypeHistory(int equityHolderId, int companyId);
        List<DateSensitivePrimitive> GetStatusHistory(int equityHolderId, int companyId);
        List<DateSensitivePrimitive> GetBlackoutInsiderHistory(int equityHolderId, int companyId);
        List<DateSensitivePrimitive> GetOfficerHistory(int equityHolderId, int companyId);
        List<DateSensitivePrimitive> GetSection16History(int equityHolderId, int companyId);
        List<DateSensitivePrimitive> GetNamedExecutiveHistory(int equityHolderId, int companyId);
        List<DateSensitivePrimitive> GetOver10OwnerHistory(int equityHolderId, int companyId);
        List<DateSensitivePrimitive> GetDirectorHistory(int equityHolderId, int companyId);
        List<DateSensitivePrimitive> GetTitleHistory(int equityHolderId, int companyId);
        List<DateSensitivePrimitive> GetDepartmentHistory(int equityHolderId, int companyId);
        List<DateSensitivePrimitive> GetBranchHistory(int equityHolderId, int companyId);
        List<DateSensitivePrimitive> GetSectionHistory(int equityHolderId, int companyId);
        List<DateSensitivePrimitive> GetSubsidiaryHistory(int equityHolderId, int companyId);
        List<DateSensitivePrimitive> GetAnnualSalaryHistory(int equityHolderId, int companyId);
        List<DateSensitivePrimitive> GetTaxEntityCodeHistory(int equityHolderId, int companyId);
        List<DateSensitivePrimitive> GetExperienceGroupHistory(int equityHolderId, int companyId);
        List<Address> GetResidenceAddressHistory(int equityHolderId, int companyId);
        List<Address> GetBusinessAddressHistory(int equityHolderId, int companyId);
        List<CompensationEntry> GetCompensationHistory(int equityHolderId, int companyId);
        ISaveResult SetCompensationEntry(int companyId, CompensationEntry compEntry, int equityHolderId);
        ISaveResult UpdateCompensationSourceHistory(int equityHolderId, int companyId, DateTime asOfDate, int lookupId, int userId);
        ISaveResult UpdateCitizenshipHistory(int equityHolderId, int companyId, DateTime asOfDate, int lookupId, int userId);
        ISaveResult UpdateExerciseTaxTreatmentHistory(int equityHolderId, int companyId, DateTime asOfDate, int lookupId, int userId);
        ISaveResult UpdateHomeCountryHistory(int equityHolderId, int companyId, DateTime asOfDate, int lookupId, int userId);
        ISaveResult UpdateHostCountryHistory(int equityHolderId, int companyId, DateTime asOfDate, int lookupId, int userId);
        ISaveResult UpdateExpatriateTaxStatusHistory(int equityHolderId, int companyId, DateTime asOfDate, int lookupId, int userId);
        ISaveResult UpdateRelationshipHistory(int equityHolderId, int companyId, DateTime asOfDate, EquityHolderRelationship relationship, int userId);
        string GetEquityHolderCell(int equityHolderId, DateTime now);
        ISaveResult UpdateHireDateHistory(int equityHolderId, int companyId, DateTime asOfDate, int userId);
        ISaveResult UpdateTerminationDateHistory(int equityHolderId, int companyId, DateTime asOfDate, int userId);
        ISaveResult UpdateTerminationTypeHistory(int equityHolderId, int companyId, DateTime asOfDate, string newIdentifier, int userId);
        ISaveResult UpdateStatusHistory(int equityHolderId, int companyId, DateTime asOfDate, EquityHolderStatus status, int userId);
        ISaveResult UpdateBlackoutInsiderHistory(int equityHolderId, int companyId, DateTime asOfDate, bool value, int userId);
        ISaveResult UpdateOfficerHistory(int equityHolderId, int companyId, DateTime asOfDate, bool value, int userId);
        ISaveResult UpdateSection16History(int equityHolderId, int companyId, DateTime asOfDate, bool value, int userId);
        ISaveResult UpdateNamedExecutiveHistory(int equityHolderId, int companyId, DateTime asOfDate, bool value, int userId);
        ISaveResult UpdateOver10OwnerHistory(int equityHolderId, int companyId, DateTime asOfDate, bool value, int userId);
        ISaveResult UpdateDirectorHistory(int equityHolderId, int companyId, DateTime asOfDate, bool value, int userId);
        ISaveResult UpdateTitleHistory(int equityHolderId, int companyId, DateTime asOfDate, string newIdentifier, int userId);
        ISaveResult UpdateDepartmentHistory(int equityHolderId, int companyId, DateTime asOfDate, string newIdentifier, int userId);
        ISaveResult UpdateBranchHistory(int equityHolderId, int companyId, DateTime asOfDate, string newIdentifier, int userId);
        ISaveResult UpdateSectionHistory(int equityHolderId, int companyId, DateTime asOfDate, string newIdentifier, int userId);
        ISaveResult UpdateSubsidiaryHistory(int equityHolderId, int companyId, DateTime asOfDate, string newIdentifier, int userId);
        ISaveResult UpdateAnnualSalaryHistory(int equityHolderId, int companyId, DateTime asOfDate, decimal salary, int userId);
        ISaveResult UpdateTaxEntityCodeHistory(int equityHolderId, int companyId, DateTime asOfDate, int lookupId, int userId);
        ISaveResult UpdateExperienceGroupHistory(int equityHolderId, int companyId, DateTime asOfDate, string newIdentifier, int userId);
        ISaveResult UpdateResidenceAddressHistory(int equityHolderId, int companyId, Address address, int userId);
        ISaveResult UpdateBusinessAddressHistory(int equityHolderId, int companyId, Address address, int userId);
        ISaveResult DeleteCompensationSourceHistory(int equityHolderId, int companyId, DateTime asOfDate, int userId);
        ISaveResult DeleteCitizenshipHistory(int equityHolderId, int companyId, DateTime asOfDate);
        ISaveResult DeleteExerciseTaxTreatmentHistory(int equityHolderId, int companyId, DateTime asOfDate);
        ISaveResult DeleteHomeCountryHistory(int equityHolderId, int companyId, DateTime asOfDate);
        ISaveResult DeleteHostCountryHistory(int equityHolderId, int companyId, DateTime asOfDate);
        ISaveResult DeleteExpatriateTaxStatusHistory(int equityHolderId, int companyId, DateTime asOfDate);
        ISaveResult DeleteRelationshipHistory(int equityHolderId, int companyId, DateTime asOfDate);
        ISaveResult DeleteHireDateHistory(int equityHolderId, int companyId, DateTime asOfDate);
        ISaveResult DeleteTerminationDateHistory(int equityHolderId, int companyId, DateTime asOfDate);
        ISaveResult DeleteTerminationTypeHistory(int equityHolderId, int companyId, DateTime asOfDate);
        ISaveResult DeleteStatusHistory(int equityHolderId, int companyId, DateTime asOfDate, int userId);
        ISaveResult DeleteBlackoutInsiderHistory(int equityHolderId, int companyId, DateTime asOfDate);
        ISaveResult DeleteOfficerHistory(int equityHolderId, int companyId, DateTime asOfDate);
        ISaveResult DeleteSection16History(int equityHolderId, int companyId, DateTime asOfDate);
        ISaveResult DeleteNamedExecutiveHistory(int equityHolderId, int companyId, DateTime asOfDate);
        ISaveResult DeleteOver10OwnerHistory(int equityHolderId, int companyId, DateTime asOfDate);
        ISaveResult DeleteDirectorHistory(int equityHolderId, int companyId, DateTime asOfDate);
        ISaveResult DeleteTitleHistory(int equityHolderId, int companyId, DateTime asOfDate);
        List<int> GetEquityholdersId(int v);
        ISaveResult DeleteDepartmentHistory(int equityHolderId, int companyId, DateTime asOfDate);
        ISaveResult DeleteBranchHistory(int equityHolderId, int companyId, DateTime asOfDate);
        ISaveResult DeleteSectionHistory(int equityHolderId, int companyId, DateTime asOfDate);
        ISaveResult DeleteSubsidiaryHistory(int equityHolderId, int companyId, DateTime asOfDate);
        ISaveResult DeleteAnnualSalaryHistory(int equityHolderId, int companyId, DateTime asOfDate);
        ISaveResult DeleteTaxEntityCodeHistory(int equityHolderId, int companyId, DateTime asOfDate);
        ISaveResult DeleteExperienceGroupHistory(int equityHolderId, int companyId, DateTime asOfDate);
        ISaveResult DeleteResidenceAddressHistory(int equityHolderId, int companyId, DateTime asOfDate);
        ISaveResult DeleteBusinessAddressHistory(int equityHolderId, int companyId, DateTime asOfDate);
        Address GetAddress(int equityHolderID, int companyId, DateTime asOfDate, AddressType addressType);

        ISaveResult GetEquityholderReport(int companyId, int equityholderId, DateTime asOfDate);

        ParticipantAdvisor GetParticipantAdvisor(int equityHolderId, int companyId);
        ISaveResult CreateParticipantAdvisor(ParticipantAdvisor participantAdvisor, int userId);
        ISaveResult UpdateParticipantAdvisor(ParticipantAdvisor participantAdvisor, int userId);
        int? GetEquityHolderByAccountNumber(string accountNumber, int brokerId);
        string GetTickerSymbolByEquityHolderId(int equityHolderId);

        ParticipantAdvisor GetAdvisor(int equityHolderId, int companyId, int roleId);
        ISaveResult CreateAdvisor(ParticipantAdvisor participantAdvisor, int userId);
        ISaveResult UpdateAdvisor(ParticipantAdvisor participantAdvisor, int userId);

    }
}
