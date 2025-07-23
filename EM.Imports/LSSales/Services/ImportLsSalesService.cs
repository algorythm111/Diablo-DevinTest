using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using EM.Imports.Common.Services.Interfaces;
using Datadog.Trace.Annotations;
using EM.Entities.Importer.Enums;
using EM.Imports.LSSales.Services.Interfaces;
using EM.Imports.LSSales.DataAccess.Interfaces;
using EM.BusinessLogic.Workflow.Enums;
using EM.Imports.LSSales.DataAccess.Models;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Brokers;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.LongShares.Enums;
using EM.Entities.Helpers;

namespace EM.Imports.LSSales.Services
{
    public class ImportLsSalesService : IImportLsSalesService
    {
        private readonly ILogger<ImportLsSalesService> _logger;
        private readonly IValidateService _validateService;
        private readonly IImportLsSalesDal _importLsSalesDal;
        private readonly IImportService _importService;
        private readonly ICompanyRepository _companyRepository;
        private readonly IFeatureRepository _featureRepository;
        private readonly ILongSharesRepository _longsharesRepository;
        private readonly LongSharesEnumTranslator _lsEnumTranslator;
        private readonly IPartnerIntegrationRepository _partnerIntegrationRepository;

        private readonly string[] DateFormats = { "M/d/yyyy", "MM/d/yyyy", "M/dd/yyyy", "MM/dd/yyyy"};
        private const string DateFormatOracle = "MM/DD/YYYY";

        private enum LsSalesErrorCode
        {
            RowError,
            InvalidClientCompanyId, 
            InvalidRecordClientCompanyId,
            InvalidSaleDate,
            InvalidNumberOfShares, 
            InvalidSalePrice, 
            InvalidLotId,
            RowLevelError, 
            ValueRequired,
            LongSharesNotEnabled,
            InActiveLot,
            UnknownError
        }

        public ImportLsSalesService(IImportLsSalesDal importLsSalesDal,
            ILogger<ImportLsSalesService> logger,
            IValidateService validateService,
            IImportService importService,
            ICompanyRepository companyRepository,
            IFeatureRepository featureRepository,
            ILongSharesRepository longSharesRepository,
            LongSharesEnumTranslator lsEnumTranslator,
            IPartnerIntegrationRepository partnerIntegrationRepository)
        {
            _importLsSalesDal = importLsSalesDal;
            _logger = logger;
            _validateService = validateService;
            _importService = importService;
            _companyRepository = companyRepository;
            _featureRepository = featureRepository;
            _longsharesRepository = longSharesRepository;
            _lsEnumTranslator = lsEnumTranslator;
            _partnerIntegrationRepository = partnerIntegrationRepository;
        }

        [Trace]
        public void Import(decimal runLogId, string clientCompanyId)
        {
            var stagingInfo = _importLsSalesDal.GetStagingInfo(runLogId).FirstOrDefault();
            int counter = 1;
            while (stagingInfo != null && stagingInfo.FirstUnprocessedFileRecordNumber.HasValue)
            {
                var result = _importLsSalesDal.UpdateRecordStatus(runLogId, stagingInfo.FirstUnprocessedFileRecordNumber.Value, RecordStatus.Processing);
                if (result.Successful && result.RecordsChanged > 0) //Only process the record if the status was actually updated
                {
                    var record = _importLsSalesDal.GetRecord(runLogId, stagingInfo.FirstUnprocessedFileRecordNumber.Value, DateFormatOracle).FirstOrDefault();
                    if (record == null)
                    {
                        _validateService.InsertErrorLog(runLogId, 0, ImportErrorType.CustomErrorMessage, (int)LsSalesErrorCode.RowLevelError, errorMessage: "Staged record not found.");
                        continue;
                    }

                    if (IsValid(record, clientCompanyId))
                    {
                        _validateService.TryParseDate(record.RunLogid, record.FileRecNum, (int)LsSalesErrorCode.InvalidSaleDate, nameof(record.SaleDate), record.SaleDate, DateFormats, out DateTime? date);
                        var trxId = _longsharesRepository.CreateLongShareSaleTransaction(decimal.Parse(record.NumberOfShares), decimal.Parse(record.LotId), decimal.Parse(record.SalePrice), date);
                        if (trxId > 0)
                        {
                            _longsharesRepository.HandleCompletedAndSoldLsTransactions(new List<decimal> { trxId });

                        }
                        else
                        {
                            _validateService.InsertErrorLog(record.RunLogid, record.FileRecNum, ImportErrorType.CustomErrorMessage, (int)LsSalesErrorCode.UnknownError, errorMessage: "Transaction Creation Failed", keyValue : record.LotId);
                        }
                    }

                    _importLsSalesDal.UpdateRecordStatus(record.RunLogid, record.FileRecNum, RecordStatus.Complete);

                    //TODO: Below logic was ported from the stored procedure pattern. 
                    //      Values updated can be computed from existing data.  We may want the UI to compute on page refresh instead of updated this way. 
                    if (counter % 100 == 0) _importService.UpdateRunLog(runLogId, (stagingInfo.CompletedCount) + 1);
                }
                stagingInfo = _importLsSalesDal.GetStagingInfo(runLogId).FirstOrDefault();
                counter++;
            }
            _importService.UpdateRunLog(runLogId, stagingInfo?.CompletedCount ?? 0, true);
        }

        private bool IsValid(LsSaleRecord record, string clientCompanyId)
        {
            var partnerId = GetPartnerId(clientCompanyId, record);
            var company = _companyRepository.GetCompanyByClientCompanyID(record.ClientCompanyId);
            if (company.Id == 0)
            {
                _validateService.InsertErrorLog(record.RunLogid, record.FileRecNum, ImportErrorType.CustomErrorMessage, (int)LsSalesErrorCode.InvalidClientCompanyId, errorMessage: "Client Company record not found.", keyValue: record.ClientCompanyId);
            }
            else if (AllRequiredFieldsArePresentAndInCorrectFormat(record)
                && partnerId > 0 && IsLsSalesFeatureEnabledForCompany(company.Id, partnerId, record)
                && IsValidLotId(record, company.Id) && LotIsActive(record, company.Id) && LotHasEnoughShares(record))
            {
                return true;
            }
            return false;
        }

        private decimal GetPartnerId(string clientCompanyId, LsSaleRecord record)
        {
            var company = _companyRepository.GetCompanyByClientCompanyID(clientCompanyId);
            decimal? partnerId = 0;
            if (company.Id == 0)
            {
                _validateService.InsertErrorLog(record.RunLogid, record.FileRecNum, ImportErrorType.CustomErrorMessage, (int)LsSalesErrorCode.InvalidClientCompanyId, errorMessage: "Partner Client Company record not found.", keyValue: record.ClientCompanyId);
            }
            else
            {
                partnerId = _partnerIntegrationRepository.GetPartnerIdByCompanyId(company.Id);
            }
            if (partnerId == null || partnerId == 0)
            {
                _validateService.InsertErrorLog(record.RunLogid, record.FileRecNum, ImportErrorType.CustomErrorMessage, (int)LsSalesErrorCode.InvalidClientCompanyId, errorMessage: "Company not registered as partner", keyValue : record.ClientCompanyId);
            }
            return (decimal)partnerId;
        }

        private bool IsLsSalesFeatureEnabledForCompany(decimal companyId, decimal partnerId, LsSaleRecord record)
        {

            var featureEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.LongShares, companyId);
            if (featureEnabled.Enabled && featureEnabled.IsPartnerFeature && featureEnabled.PartnerIds.Contains((int)partnerId))
            {
                return true;
            }
            else
            {
                _validateService.InsertErrorLog(record.RunLogid, record.FileRecNum, ImportErrorType.CustomErrorMessage, (int)LsSalesErrorCode.LongSharesNotEnabled, errorMessage: "Longshares feature not enabled for company",keyValue: record.ClientCompanyId);
            }
            return false;
        }

        private bool AllRequiredFieldsArePresentAndInCorrectFormat(LsSaleRecord record)
        {
            bool isValid = true;

            isValid &= _validateService.RequiredFieldHasValue(
                record.RunLogid, record.FileRecNum,
                (int)LsSalesErrorCode.ValueRequired,
                nameof(record.ClientCompanyId), record.ClientCompanyId, record.ParticipantId);

            isValid &= _validateService.RequiredFieldHasValue(
                record.RunLogid, record.FileRecNum,
                (int)LsSalesErrorCode.ValueRequired,
                nameof(record.ParticipantId), record.ParticipantId, record.ClientCompanyId);

            isValid &= _validateService.RequiredFieldHasValue(
                record.RunLogid, record.FileRecNum,
                (int)LsSalesErrorCode.ValueRequired,
                nameof(record.SaleDate), record.SaleDate, record.ParticipantId);

            isValid &= _validateService.RequiredFieldHasValue(
                record.RunLogid, record.FileRecNum,
                (int)LsSalesErrorCode.ValueRequired,
                nameof(record.NumberOfShares), record.NumberOfShares, record.ParticipantId);

            isValid &= _validateService.RequiredFieldHasValue(
                record.RunLogid, record.FileRecNum,
                (int)LsSalesErrorCode.ValueRequired,
                nameof(record.SalePrice), record.SalePrice, record.ParticipantId);

            isValid &= _validateService.RequiredFieldHasValue(
                record.RunLogid, record.FileRecNum,
                (int)LsSalesErrorCode.ValueRequired,
                nameof(record.LotId), record.LotId, record.ParticipantId);

            isValid &= _validateService.TryParseDate(
                record.RunLogid, record.FileRecNum,
                (int)LsSalesErrorCode.InvalidSaleDate,
                nameof(record.SaleDate), record.SaleDate, DateFormats, out DateTime? parsedDate);

            isValid &= _validateService.TryParseDecimal(
                record.RunLogid, record.FileRecNum,
                (int)LsSalesErrorCode.InvalidSalePrice,
                nameof(record.SalePrice), record.SalePrice, out decimal? salePriceValue);

            isValid &= _validateService.TryParseDecimal(
                record.RunLogid, record.FileRecNum,
                (int)LsSalesErrorCode.InvalidNumberOfShares,
                nameof(record.NumberOfShares), record.NumberOfShares, out decimal? numberOfSharesValue);

            isValid &= _validateService.TryParseDecimal(
                record.RunLogid, record.FileRecNum,
                (int)LsSalesErrorCode.InvalidLotId,
                nameof(record.LotId), record.LotId, out decimal? lotIdValue);

            return isValid;
        }


        private bool IsValidLotId(LsSaleRecord record, decimal companyId)
        {
            var lot = _importLsSalesDal.GetLongsharesLot(decimal.Parse(record.LotId), companyId, record.ParticipantId);
            if (lot != null && lot.LOTID > 0)
            {
                return true;
            }
            _validateService.InsertErrorLog(record.RunLogid, record.FileRecNum, ImportErrorType.CustomErrorMessage, (int)LsSalesErrorCode.InvalidLotId, errorMessage: "Invalid LotId", keyValue : record.LotId);
            return false;
        }

        private bool LotIsActive(LsSaleRecord record, decimal companyId)
        {
            var lot = _importLsSalesDal.GetLongsharesLot(decimal.Parse(record.LotId), companyId, record.ParticipantId);
            var activeStatusStr = _lsEnumTranslator.TranslateLotStatus(LotStatus.Active);
            _validateService.TryParseDate(record.RunLogid, record.FileRecNum, (int)LsSalesErrorCode.InvalidSaleDate, nameof(record.SaleDate), record.SaleDate, DateFormats, out DateTime? date);

            if (lot.STATUS != activeStatusStr)
            {
                _validateService.InsertErrorLog(record.RunLogid, record.FileRecNum, ImportErrorType.CustomErrorMessage, (int)LsSalesErrorCode.InActiveLot, errorMessage: "Lot is Inactive", keyValue: record.LotId);
                return false;
            }
            if (lot.LOTDATE > date)
            {
                _validateService.InsertErrorLog(record.RunLogid, record.FileRecNum, ImportErrorType.CustomErrorMessage, (int)LsSalesErrorCode.InvalidSaleDate, errorMessage: "Sale date cannot be before lot date", keyValue: record.SaleDate);
                return false;
            }
            if(date > DateTime.Now.Date)
            {
                _validateService.InsertErrorLog(record.RunLogid, record.FileRecNum, ImportErrorType.CustomErrorMessage, (int)LsSalesErrorCode.InvalidSaleDate, errorMessage: "Sale date cannot be future dated", keyValue: record.SaleDate);
                return false;
            }
            return true;
        }


        private bool LotHasEnoughShares(LsSaleRecord record)
        {
            var availableShares = _longsharesRepository.GetOutstandingSharesInLot(decimal.Parse(record.LotId));
            if (decimal.Parse(record.NumberOfShares) <= availableShares)
            {
                return true;
            }
            _validateService.InsertErrorLog(record.RunLogid, record.FileRecNum, ImportErrorType.CustomErrorMessage, (int)LsSalesErrorCode.InvalidNumberOfShares, errorMessage: "Not enough shares present in Lot", keyValue: record.NumberOfShares);
            return false;
        }
    }
}
