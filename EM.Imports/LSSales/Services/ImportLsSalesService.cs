using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using EM.Imports.Common.Services.Interfaces;
using NewRelic.Api.Agent;
using EM.Entities.Importer.Enums;
using EM.Imports.LSSales.Services.Interfaces;
using EM.Imports.LSSales.DataAccess.Interfaces;
using EM.BusinessLogic.Workflow.Enums;
using EM.Imports.LSSales.DataAccess.Models;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Brokers;
using EM.BusinessLogic.Features.Enums;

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

        private const string DateFormat = "MM/dd/yyyy";
        private const string DateFormatOracle = "MM/DD/YYYY";

        private enum LsSalesErrorCode
        {
            InvalidParticipantId = 1,
            ParticipantNotFound = 2,
            RowNumber = 3,
            InvalidClientCompanyId = 4,
            InvalidRecordClientCompanyId = 5,
            InvalidSaleDate = 6,
            InvalidNumberOfShares = 7,
            InvalidSalePrice = 8,
            InvalidLotId = 9,
            RowLevelError = 10,
            ValueRequired = 11,
            LongSharesNotEnabled = 12,
            UnknownError = 13
        }

        public ImportLsSalesService(IImportLsSalesDal importLsSalesDal,
            ILogger<ImportLsSalesService> logger,
            IValidateService validateService,
            IImportService importService,
            ICompanyRepository companyRepository,
            IFeatureRepository featureRepository)
        {
            _importLsSalesDal = importLsSalesDal;
            _logger = logger;
            _validateService = validateService;
            _importService = importService;
            _companyRepository = companyRepository;
            _featureRepository = featureRepository;
        }

        [Transaction]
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
                        _validateService.InsertErrorLog(record.RunLogid, record.FileRecNum, ImportErrorType.CustomErrorMessage, (int)LsSalesErrorCode.RowLevelError, errorMessage: "Staged record not found.");
                        continue;
                    }

                    if (IsValid(record, clientCompanyId))
                    {
                        //Create record here
                    }

                    _importLsSalesDal.UpdateRecordStatus(record.RunLogid, record.FileRecNum, RecordStatus.Complete);

                    //TODO: Below logic was ported from the stored procedure pattern. 
                    //      Values updated can be computed from existing data.  We may want the UI to compute on page refresh instead of updated this way. 
                    if (counter % 100 == 0) _importService.UpdateRunLog(runLogId, (stagingInfo?.CompletedCount ?? 0) + 1);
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
                _validateService.InsertErrorLog(record.RunLogid, record.FileRecNum, ImportErrorType.CustomErrorMessage, (int)LsSalesErrorCode.InvalidClientCompanyId, errorMessage: "Client Company record not found.");
            }
            else if (AllRequiredFieldsArePresentAndInCorrectFormat(record) && partnerId > 0 && IsLsSalesFeatureEnabledForCompany(company.Id, partnerId, record))
            {
                return true;
            }
            return false;
        }

        private decimal GetPartnerId(string clientCompanyId, LsSaleRecord record)
        {
            var partner = new BrokerPartner();
            var company = _companyRepository.GetCompanyByClientCompanyID(clientCompanyId);
            if (company.Id == 0)
            {
                _validateService.InsertErrorLog(record.RunLogid, record.FileRecNum, ImportErrorType.CustomErrorMessage, (int)LsSalesErrorCode.InvalidClientCompanyId, errorMessage: "Partner Client Company record not found.");
            }
            else
            {
                partner = _companyRepository.GetBrokerPartnerByCompanyId(company.Id);
            }
            if (partner.CompanyId == 0)
            {
                _validateService.InsertErrorLog(record.RunLogid, record.FileRecNum, ImportErrorType.CustomErrorMessage, (int)LsSalesErrorCode.InvalidClientCompanyId, errorMessage: "Company not registered as partner");
            }
            return partner.CompanyId;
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
                _validateService.InsertErrorLog(record.RunLogid, record.FileRecNum, ImportErrorType.CustomErrorMessage, (int)LsSalesErrorCode.LongSharesNotEnabled, errorMessage: "Longshares feature not enabled for company");
            }
            return false;
        }

        private bool AllRequiredFieldsArePresentAndInCorrectFormat(LsSaleRecord record)
        {
            if (_validateService.RequiredFieldHasValue(record.RunLogid, record.FileRecNum, (int)LsSalesErrorCode.ValueRequired, nameof(record.ClientCompanyId), record.ClientCompanyId)
                && _validateService.RequiredFieldHasValue(record.RunLogid, record.FileRecNum, (int)LsSalesErrorCode.ValueRequired, nameof(record.ParticipantId), record.ParticipantId)
                && _validateService.RequiredFieldHasValue(record.RunLogid, record.FileRecNum, (int)LsSalesErrorCode.ValueRequired, nameof(record.SaleDate), record.SaleDate)
                && _validateService.RequiredFieldHasValue(record.RunLogid, record.FileRecNum, (int)LsSalesErrorCode.ValueRequired, nameof(record.NumberOfShares), record.NumberOfShares)
                && _validateService.RequiredFieldHasValue(record.RunLogid, record.FileRecNum, (int)LsSalesErrorCode.ValueRequired, nameof(record.SalePrice), record.SalePrice)
                && _validateService.RequiredFieldHasValue(record.RunLogid, record.FileRecNum, (int)LsSalesErrorCode.ValueRequired, nameof(record.LotId), record.LotId)
                && _validateService.TryParseDate(record.RunLogid, record.FileRecNum, (int)LsSalesErrorCode.InvalidSaleDate, nameof(record.SaleDate), record.SaleDate, DateFormat, out DateTime? date)
                && _validateService.TryParseDecimal(record.RunLogid, record.FileRecNum, (int)LsSalesErrorCode.InvalidSalePrice, nameof(record.SalePrice), record.SalePrice, out decimal? salePriceValue)
                && _validateService.TryParseDecimal(record.RunLogid, record.FileRecNum, (int)LsSalesErrorCode.InvalidSalePrice, nameof(record.NumberOfShares), record.NumberOfShares, out decimal? numberOfSharesValue)
                && _validateService.TryParseDecimal(record.RunLogid, record.FileRecNum, (int)LsSalesErrorCode.InvalidSalePrice, nameof(record.LotId), record.LotId, out decimal? lotIdValue)
                && numberOfSharesValue.HasValue && numberOfSharesValue.Value > 0)
            {
                return true;
            }

            return false;
        }


    }
}
