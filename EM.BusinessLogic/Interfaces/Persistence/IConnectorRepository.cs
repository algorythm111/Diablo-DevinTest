using EM.BusinessLogic.Communications;
using EM.BusinessLogic.Connectors;
using EM.BusinessLogic.Connectors.Enums;
using EM.BusinessLogic.ESPPProvider;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Workflow;
using EM.DTO.Connectors;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IConnectorRepository
    {
        Connector GetConnectorById(int connectorId);
        List<ConnectorRelationship> GetConnectorRelationships();
        List<TransferJob> GetTransferJobs(int companyId, ConnectorType connectorType, ConnectorInterfaceType connectorInterfaceType, int pageSize, int page);
        IQueryable<ImportStatusLogQueryResult> QueryCImpStatusLogs(int companyId, int roleId);
        List<TransferJob> GetTransferJobsByRole(int companyId, ConnectorType connectorType, ConnectorInterfaceType connectorInterfaceType, int pageSize, int page, int role, IEnumerable<string> esppPlanAdminFileDataTypes = null, bool esppFile = false);
        int GetTransferJobCount(int companyId, ConnectorType connectorType, ConnectorInterfaceType connectorInterfaceType);
        ISaveResult ExportData(int companyId, ExportType exportType, int connectorId, int brokerId, int userId, DateTime asOfDate, bool includePrevious, DateTime? startDate = null, DateTime? endDate = null, bool isDelta = false, bool includeFilters = true, bool esppFile = false, int? selectedFileTypeId = null);
        ISaveResult ExportData(List<int> fields, int companyId, ExportType exportType, int connectorId, int brokerId, int userId, DateTime asOfDate, bool includePrevious, DateTime? startDate = null, DateTime? endDate = null, bool isDelta = false, bool includeFilters = true);
        ISaveResult ExportDataByFileIds(List<int> fileIds, int companyId, ExportType exportType, int connectorId, int brokerId, int userId, DateTime asOfDate, bool includePrevious, DateTime? startDate = null, DateTime? endDate = null, bool isDelta = false, bool includeFilters = true);
        ConnectorCompanyProfile GetConnectorCompanyProfile(int companyId, ConnectorType connectorType, decimal? connectorId = null);
        ConnectorCompanyProfile GetConnectorCompanyProfile(int companyId, ConnectorType connectorType, ConnectorInterfaceType connectorInterfaceType);
        ISaveResult UpdateConnectorCompanyProfile(int companyId, int userId, ConnectorType connectorType, ConnectorCompanyProfile profile);
        ISaveResult SetTransferApproval(int companyId, int userId, int connectorId, bool isApproved);
        Dictionary<int, string> GetImportFileTypes(int companyId, int connectorId);
        Dictionary<int, string> GetEsppExportFileTypes(int companyId, int connectorId);
        ISaveResult ImportFile(int companyId, int userId, ConnectorCompanyProfile connector, int fileTypeId, byte[] file, string fileName = "", int? layoutId = null);
        List<TransferJobError> GetTransferErrors(int companyId, int transferId, int connectorFileId, ConnectorType connectorType);
        Task<ISaveResult> StageImportDataAsync(int companyId, int userId, int transferId, TransferEdit transferEdit, CancellationToken cancellationToken);
        Task<TransferErrorRows> GetTransferErrorRows(int companyId, int transferId);
        Task<ISaveResult> CancelActiveTransferEditValidationRequest(int companyId, int transferId);
        Task<bool> CheckActiveEditTransfer(int companyId, int transferId, CancellationToken cancellationToken = default);
        List<ConnectorFile> GetConnectorFiles(int connectorId, int companyId, string transferTypeCode);
        List<ConnectorCompanyFile> GetConnectorCompanyFiles(int connectorId, int companyId, bool includeConfigurablesOnly, bool esppFile);
        ISaveResult EnableDisableCompanyFiles(int connectorId, int companyId, string transferTypeCode, int userId, int[] enabledFileIds);
        ISaveResult UpdateConnectorFilesTransferMode(int connectorId, int companyId, int userId, CompanyFileTransferModeDTO enabledFileIds);
        int GetActiveExportFileCount(int companyId, int connectorId);
        List<FilterConfigurationDefinition> GetCompanyFileFiltersForExport(int companyId, int connectorId);
        ISaveResult CancelPendingTransfers(int companyId);
        ISaveResult CreateUpdateFilterConfiguration(int companyId, int userId, ConnectorCompanyProfile connector, FilterConfigurationDefinition filterConfigurations);
        ISaveResult DeleteFilterConfiguration(int companyId, int connectorId, NameValueCollection filterRemovalCollection);
        List<FilterConfigurationDefinition> GetFilterConfigurations(int companyId, ConnectorCompanyProfile connector);
        string GetConnectorCompanies(ConnectorType connectorType, ConnectorInterfaceType connectorInterfaceType);
        List<ESPPTransferFile> GetConnectorCompanyTransferFiles(ConnectorType connectorType, ConnectorInterfaceType connectorInterfaceType, int? companyId, DateTime? fromDate, DateTime? toDate);
        List<ESPPTransferStatusEvent> GetConnectorCompanyTransferStatus(ConnectorType connectorType, ConnectorInterfaceType connectorInterfaceType, int? companyId, int? fileId, DateTime? fromDate, DateTime? toDate);
        Document DownloadFile(int companyID, int transferQueueId);
        Task<List<ConnectorCompanyFile>> GetConnectorCompanyFiles(int companyId, int connectorId, string connectorCompanyCode, CancellationToken cancellationToken = default);
        Task<bool> IsScheduledEsppPurchaseExportToBrokerAlreadyExist(int companyId, int connectorId, DateTime scheduleDate, CancellationToken cancellationToken = default);
        Task<ISaveResult> ScheduleEsppPurchaseExport(int connectorCompanyFileId, int connectorId, int companyId, ExportType exportCode, int userId, DateTime asOfDate, DateTime purchaseDate, string ticker, CancellationToken cancellationToken = default);
        void UpdateQueuedEsppPurchaseRecordsToPendingState();
        Task<bool> IsConnectorCompanyFileIdExist(int companyId, int connectorId, int connectorCompanyFileId);
        ManualHoldExportOption GetOrUpdateManualHold(int companyId);
    }
}
