(function () {
    angular.module('admin.status').service('statusGateway', svcFn);

    svcFn.$inject = ["$resource", "gatewaySvc", "$q"];
    function svcFn($resource, gatewaySvc, $q) {
        var me = this;

        me.getOrders = function () {
            var getOrdersResource = gatewaySvc.createResource('/EM/api/transaction/orders');
            return getOrdersResource.query().$promise;
        };

        me.loadAssociatedAward = function (awardId) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/award/rs/:id', { id: awardId });
            var grantPromise = apiResource.query().$promise;
            return grantPromise;
        };

        me.loadAssociatedGrant = function (grantId) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/award/options/:id', { id: grantId });
            var grantPromise = apiResource.query().$promise;
            return grantPromise;
        };

        me.getBroker = function (brokerId) {
            var brokerDetails = gatewaySvc.createResourceWithParams("/em/api/broker/:brokerId", { brokerId: brokerId });
            return brokerDetails.query().$promise;
        };

        me.getExerciseForOrder = function (exerciseId) {
            var exerResource = gatewaySvc.createResourceWithParams("/em/api/transaction/exercise/:id", { id: exerciseId });
            return exerResource.query().$promise;
        };

        me.getAdvisor = function (advisorId) {
            var advResource = gatewaySvc.createResourceWithParams("/em/api/broker/advisor/:id", { id: advisorId });
            return advResource.query().$promise;
        };

        me.getImporterLogs = function (pageSize, pageNum) {
            var impResource = gatewaySvc.createResourceWithParams('/EM/api/workflow/importlog', { pageSize: pageSize, page: pageNum });
            return impResource.query().$promise;
        };

        me.getAllImporterLogs = function (pageSize, pageNum) {
            var impResource = gatewaySvc.createResourceWithParams('/EM/api/workflow/allimportlog', { pageSize: pageSize, page: pageNum });
            return impResource.query().$promise;
        };

        me.getBatchStatusLogs = function (pageSize, pageNum) {
            var batchResource = gatewaySvc.createResourceWithParams('/EM/api/batchstatus/batchstatuslog', { pageSize: pageSize, page: pageNum });
            return batchResource.query().$promise;
        };

        me.getBatchReportData = function (batchNo) {
            let batchResource = gatewaySvc.createResourceWithParams('/EM/api/batchstatus/batchreport', { batchNo: batchNo });
            return batchResource.query().$promise;
        };

        me.getImporterLogErrors = function (importLogId) {
            var impResource = gatewaySvc.createResourceWithParams('/EM/api/workflow/importlog/:id', { id: importLogId });
            return impResource.query().$promise;
        };

        me.getImporterLogErrorTypes = function (importLogId) {
            var impResource = gatewaySvc.createResourceWithParams('/EM/api/workflow/importlog/:id/types', { id: importLogId });
            return impResource.query().$promise;
        };

        me.getImporterLogData = function (importLogId) {
            var impResource = gatewaySvc.createResourceWithParams('/EM/api/workflow/importlogdata/:id', { id: importLogId });
            return impResource.query().$promise;
        };

        me.deleteImportLogs = function (id) {
            var impResource = gatewaySvc.createResourceWithParams('/EM/api/workflow/importlog/:id', { id: id });
            return impResource.delete().$promise;
        };

        me.getS16Events = function () {
            var s16Resource = gatewaySvc.createResourceWithParams('/EM/api/section16/events', { pageSize: 10000, page: 1 });
            return s16Resource.query().$promise;
        };

        me.updateS16FilingDate = function (section16id, filingDate) {
            var s16Resource = gatewaySvc.createResourceWithParams('/EM/api/section16/events/:id', { id: section16id });
            return s16Resource.update(filingDate).$promise;
        };

        me.deleteS16Event = function (section16id) {
            var s16Resource = gatewaySvc.createResourceWithParams('/EM/api/section16/events/:id', { id: section16id });
            return s16Resource.delete().$promise;
        };

        me.getHRPCevents = function (pageSize, pageNum, filters, sort) {
            var hrpcResource = gatewaySvc.createResourceWithParams('/EM/api/integrations/issuertransfers', { pageSize: pageSize, pageNum: pageNum, filters: filters, sort: sort });
            return hrpcResource.query().$promise;
        };

        me.getHRPCimportOptions = function () {
            var hrpcResource = gatewaySvc.createResourceWithParams('/EM/api/integrations/importoptions');
            return hrpcResource.query().$promise;
        };

        me.getHRPCerrors = function (runid) {
            var hrpcResource = gatewaySvc.createResourceWithParams('/EM/api/integrations/issuertransfers/:runid/errors', { runid: runid });
            return hrpcResource.query().$promise;
        };

        me.getBrokerProfile = function () {
            var connectorResource = gatewaySvc.createResourceWithParams('/em/api/connector/broker');
            return connectorResource.query().$promise;
        };

        me.updateBrokerProfile = function (profile) {
            var brokerResource = gatewaySvc.createResourceWithParams('/em/api/connector/broker/:connectorCompanyId', { connectorCompanyId: profile.connectorCompanyId });
            return brokerResource.update(profile).$promise;
        };

        me.brokerExport = function (connectorId, brokerId, exportType, asOfDate, includePrevious, startDate, endDate, isDelta, includeFilters) {
            var brokerResource = gatewaySvc.createResourceWithParams('/em/api/connector/:connectorId/export', { connectorId: connectorId, brokerId: brokerId, exportType: exportType, asOfDate: asOfDate, includePrevious: includePrevious, startDate: startDate, endDate: endDate, isDelta: isDelta, includeFilters: includeFilters });
            return brokerResource.set().$promise;
        };

        me.brokerExport = function (connectorId, brokerId, exportType, asOfDate, includePrevious, startDate, endDate, isDelta, includeFilters, esppFile, selectedFileTypeId) {
            var brokerResource = gatewaySvc.createResourceWithParams('/em/api/connector/:connectorId/export', { connectorId: connectorId, brokerId: brokerId, exportType: exportType, asOfDate: asOfDate, includePrevious: includePrevious, startDate: startDate, endDate: endDate, isDelta: isDelta, includeFilters: includeFilters, esppFile: esppFile, selectedFileTypeId: selectedFileTypeId });
            return brokerResource.set().$promise;
        };

        // New method for broker export with request object (includes manual export file IDs)
        me.brokerExportWithRequest = function (connectorId, request) {
            var brokerResource = gatewaySvc.createResourceWithParams('/em/api/connector/:connectorId/export', { connectorId: connectorId });
            return brokerResource.set(angular.toJson(request)).$promise;
        };

        me.brokerImport = function (connectorId, brokerId, fileTypeId, file) {
            var brokerResource = gatewaySvc.basicFilePostResource('/em/api/connector/:connectorId/import/:fileTypeId', { connectorId: connectorId, brokerId: brokerId, fileTypeId: fileTypeId });
            return brokerResource.set(file).$promise;
        };

        me.cancelPending = function () {
            var brokerResource = gatewaySvc.createResource('/em/api/connector/broker/transfers/cancelpending');
            return brokerResource.set().$promise;
        };

        me.setApproval = function (brokerId, approve) {
            var brokerResource = gatewaySvc.createResourceWithParams('/em/api/connector/:brokerId/approval', { brokerId: brokerId });
            return brokerResource.set(approve).$promise;
        };

        me.getImportFileTypes = function (connectorId) {
            var brokerResource = gatewaySvc.createResourceWithParams('/em/api/connector/:connectorId/import/filetypes', { connectorId: connectorId });
            return brokerResource.query().$promise;
        };

        me.getTransfers = function (connectorCompanyId, pageSize, pageNum) {
            var brokerResource = gatewaySvc.createResourceWithParams('/em/api/connector/:connectorCompanyId/transfers', { connectorCompanyId: connectorCompanyId, pageSize: pageSize, page: pageNum });
            return brokerResource.query().$promise;
        };

        me.getEsppIntegrationImportFileTypes = function (connectorId) {
            var esppResource = gatewaySvc.createResourceWithParams('/em/api/connector/espp/:connectorId/import/filetypes', { connectorId: connectorId });
            return esppResource.query().$promise;
        };

        me.esppIntegrationImport = function (connectorId, fileTypeId, file) {
            var esppResource = gatewaySvc.basicFilePostResource('/em/api/connector/espp/:connectorId/import/:fileTypeId', { connectorId: connectorId, fileTypeId: fileTypeId });
            return esppResource.set(file).$promise;
        };

        me.esppIntegrationExport = function (connectorId, brokerId, exportType, asOfDate, includePrevious, startDate, endDate) {
            var esppResource = gatewaySvc.createResourceWithParams('/em/api/connector/espp/:connectorId/export', { connectorId: connectorId, brokerId: brokerId, exportType: exportType, asOfDate: asOfDate, includePrevious: includePrevious, startDate: startDate, endDate: endDate });
            return esppResource.set().$promise;
        };

        me.esppIntegrationExportByFileId = function (fileIds, connectorId, brokerId, exportType, asOfDate, includePrevious, startDate, endDate) {
            var esppResource = gatewaySvc.createResourceWithParams('/em/api/connector/espp/:connectorId/exportbyfileid', { connectorId: connectorId, brokerId: brokerId, exportType: exportType, asOfDate: asOfDate, includePrevious: includePrevious, startDate: startDate, endDate: endDate });
            return esppResource.set(angular.toJson(fileIds)).$promise;
        };

        me.getEsppTransfersByConnectorCompanyId = function (connectorCompanyId, pageSize, pageNum) {
            var esppResource = gatewaySvc.createResourceWithParams('/em/api/connector/:connectorCompanyId/espp/transfers', { connectorCompanyId: connectorCompanyId, pageSize: pageSize, page: pageNum });
            return esppResource.query().$promise;
        };

        me.getEsppExportFileActiveCount = function (connectorCompanyId) {
            var esppResource = gatewaySvc.createResourceWithParams('/em/api/connector/espp/:connectorCompanyId/export/activecount', { connectorCompanyId: connectorCompanyId });
            return esppResource.query().$promise;
        };

        me.getEsppExportFileTypes = function (connectorId) {
            var brokerResource = gatewaySvc.createResourceWithParams('/em/api/connector/espp/:connectorId/export', { connectorId: connectorId });
            return brokerResource.query().$promise;
        };

        me.getEsppCompanyFileFilters = function () {
            var esppResource = gatewaySvc.createResource('/em/api/connector/espp/export/companyfilefilters');
            return esppResource.query().$promise;
        };

        me.getEsppFilters = function (connectorCompanyId) {
            var esppResource = gatewaySvc.createResourceWithParams('/em/api/connector/espp/:connectorCompanyId/exportfilter/list', { connectorCompanyId: connectorCompanyId });
            return esppResource.query().$promise;
        };

        me.updateEsppFilter = function (connectorCompanyId, item) {
            var esppResource = gatewaySvc.createResourceWithParams('/em/api/connector/espp/:connectorCompanyId/exportfilter/update', { connectorCompanyId: connectorCompanyId });
            return esppResource.update(item).$promise;
        };

        me.deleteEsppFilter = function (connectorCompanyId, items) {
            var esppResource = gatewaySvc.createResourceWithParams('/em/api/connector/espp/:connectorCompanyId/exportfilter/delete', { connectorCompanyId: connectorCompanyId });
            return esppResource.delete(items).$promise;
        };

        me.getTransferErrors = function (transferId, connectorFileId) {
            var brokerResource = gatewaySvc.createResourceWithParams('/em/api/connector/transfers/:transferId/:connectorFileId/errors', { transferId: transferId, connectorFileId: connectorFileId });
            return brokerResource.query().$promise;
        };

        me.downloadFile = function (transferQueueId) {
            var downloadFile = gatewaySvc
                .createResourceWithParams('/em/api/connector/downloadfile/:transferQueueId',
                    { transferQueueId: transferQueueId },
                    false, false, true);
            return downloadFile.query().$promise;
        };

        me.getParticipantLookupOptions = function () {
            var lookupResource = gatewaySvc.createResource('/em/api/equityholder/options');
            return lookupResource.query().$promise;
        };

        me.getPlans = function () {
            var planListResource = gatewaySvc.createResource('/EM/api/plan/names');
            return planListResource.query().$promise;
        };

        me.getAwardOptions = function () {
            var lookupResource = gatewaySvc.createResource('/em/api/award/awardoptions');
            return lookupResource.query().$promise;
        };

        me.getPendingExerciseApprovals = function () {
            var exerRsc = gatewaySvc.createResource('/em/api/transaction/exercise/approval');
            return exerRsc.query().$promise;
        };

        me.updateExerApproval = function (exerciseId, isApproved) {
            var brokerResource = gatewaySvc.createResourceWithParams('/em/api/transaction/exercise/:id/approval', { id: exerciseId });
            return brokerResource.update(isApproved).$promise;
        };

        me.getPreclearanceRequests = function () {
            var exerRsc = gatewaySvc.createResource('/em/api/preclearance/preclearancerequests');
            return exerRsc.query().$promise;
        };

        me.processPreclearanceRequest = function (preclearanceId, preclearance) {
            var brokerResource = gatewaySvc.createResourceWithParams('/em/api/preclearance/preclearancerequest/:id/process', {
                id: preclearanceId
            });
            return brokerResource.update({
                sharesApproved: preclearance.sharesApproved,
                approvedEndDate: preclearance.approvedEndDate,
                approverComment: preclearance.approverComments,
                isApproved: preclearance.shouldApprove
            }).$promise;
        };

        me.getConnectorFiles = function (connectorId, fileType, includeConfigurablesOnly, esppFile) {
            var connectorResource = gatewaySvc.createResourceWithParams('/em/api/connector/:connectorId/files/:fileType/:includeConfigurablesOnly/:esppFile',
                { connectorId: connectorId, fileType: fileType, includeConfigurablesOnly: includeConfigurablesOnly, esppFile });
            return connectorResource.query().$promise;
        };

        me.enableDisableFiles = function (connectorId, enabledFiles) {
            var connectorResource = gatewaySvc.createResourceWithParams('/em/api/connector/:connectorId/enableDisableFiles', { connectorId: connectorId });
            return connectorResource.set(angular.toJson(enabledFiles)).$promise;
        };

        me.enableDisableFilesTransferMode = function (connectorId, fileIds) {
            var connectorResource = gatewaySvc.createResourceWithParams('/em/api/connector/:connectorId/enableDisableFilesTransferMode', { connectorId: connectorId });
            return connectorResource.set(angular.toJson(fileIds)).$promise;
        };

        me.enableDisableFilesHoldExportOptions = function () {
            var connectorResource = gatewaySvc.createResource('/em/api/connector/enableDisableFilesTransferMode/holdOption');
            return connectorResource.query().$promise;
        };

        me.checkActiveExports = function (connectorId) {
            var connectorResource = gatewaySvc.createResourceWithParams('/em/api/connector/:connectorId/activeExports', { connectorId: connectorId });
            return connectorResource.query().$promise;
        };

        me.getEsppPlans = function () {
            var esppPlanResource = gatewaySvc.createResourceWithParams('/em/api/espp/plans', {});
            return esppPlanResource.query().$promise;
        };

        me.getEsppOfferingPeriods = function () {
            var esppResource = gatewaySvc.createResourceWithParams('/em/api/espp/offeringperiods', {});
            return esppResource.query().$promise;
        };

        me.getEsppPurchasePeriods = function () {
            var esppResource = gatewaySvc.createResourceWithParams('/em/api/espp/purchaseperiods', {});
            return esppResource.query().$promise;
        };

        me.getEsppMasterPurchases = function () {
            var esppResource = gatewaySvc.createResourceWithParams('/em/api/espp/purchaseperiods/masterpurchases', {});
            return esppResource.query().$promise;
        };

        me.esppExport = function (exportItem) {
            var createManualExportPromise = gatewaySvc.createResource('/EM/api/espp/manualexport');
            return createManualExportPromise.set(exportItem).$promise;
        };

        me.esppExportForce = function (exportItem) {
            var createManualExportPromise = gatewaySvc.createResource('/EM/api/espp/manualexportforce');
            return createManualExportPromise.set(exportItem).$promise;
        };

        // Start Issuer
        me.getIssuerProfile = function () {
            var connectorResource = gatewaySvc.createResourceWithParams('/em/api/connector/issuer');
            return connectorResource.query().$promise;
        };

        me.updateIssuerProfile = function (profile) {
            var issuerResource = gatewaySvc.createResourceWithParams('/em/api/connector/issuer/:connectorCompanyId', { connectorCompanyId: profile.connectorCompanyId });
            return issuerResource.update(profile).$promise;
        };

        me.issuerExport = function (connectorId, exportType, asOfDate, startDate, endDate) {
            var issuerResource = gatewaySvc.createResourceWithParams('/em/api/connector/issuer/:connectorId/export', { connectorId: connectorId, exportType: exportType, asOfDate: asOfDate, startDate: startDate, endDate: endDate });
            return issuerResource.set().$promise;
        };

        me.getIssuerImportFileTypes = function (connectorId) {
            var issuerResource = gatewaySvc.createResourceWithParams('/em/api/connector/issuer/:connectorId/import/filetypes', { connectorId: connectorId });
            return issuerResource.query().$promise;
        };

        me.issuerImport = function (connectorId, fileTypeId, file) {
            var issuerResource = gatewaySvc.basicFilePostResource('/em/api/connector/issuer/:connectorId/import/:fileTypeId', { connectorId: connectorId, fileTypeId: fileTypeId });
            return issuerResource.set(file).$promise;
        };

        me.getIssuerTransfers = function (connectorCompanyId, pageSize, pageNum) {
            var issuerResource = gatewaySvc.createResourceWithParams('/em/api/connector/issuer/transfers', { pageSize: pageSize, page: pageNum });
            return issuerResource.query().$promise;
        };

        me.getIssuerTransferErrors = function (transferId, connectorFileId) {
            var issuerResource = gatewaySvc.createResourceWithParams('/em/api/connector/issuer/transfers/:transferId/:connectorFileId/errors', { transferId: transferId, connectorFileId: connectorFileId });
            return issuerResource.query().$promise;
        };

        me.getIssuerTransferErrorRows = function (transferId) {
            var issuerResource = gatewaySvc.createResourceWithParams('/em/api/connector/issuer/transfers/:transferId/errorrows', { transferId: transferId });
            return issuerResource.query().$promise;
        }

        me.stageTransferEditItems = function (transferId, stageItems) {
            var resource = gatewaySvc.createResourceWithParams('/em/api/connector/issuer/transfers/:transferId/stageitems', { transferId: transferId });
            return resource.set(stageItems).$promise;
        }

        me.cancelActiveTransferEdit = function (transferId) {
            var resource = gatewaySvc.createResourceWithParams('/em/api/connector/issuer/transfers/:transferId/cancelactivetransferedit', { transferId: transferId });
            return resource.update().$promise;
        }

        me.checkActiveEditTransfer = function (transferId) {
            var issuerResource = gatewaySvc.createResourceWithParams('/em/api/connector/issuer/transfers/:transferId/checkActiveEditTransfer', { transferId: transferId });
            return issuerResource.query().$promise;
        }
        // End Issuer

        // Start Custom Imports
        me.getCustomImportLayouts = function () {
            var resource = gatewaySvc.createResourceWithParams('/em/api/customimport/customImportLayouts');
            return resource.query().$promise;
        }

        me.customImport = function (fileInfo: settings.utilities.ImportFileInfo) {
            var resource = gatewaySvc.basicUint8FilePostResource('/em/api/customimport/import', {});
            return resource.set(fileInfo).$promise;
        }


        me.getEquityHolderAttributes = function () {
            var resource = gatewaySvc.createResourceWithParams('/em/api/equityholderattribute');
            return resource.query().$promise;
        }



        // End Custom Imports

        // ESPP NextGen

        me.getEsppConnectorCompanyFiles = function () {
            var connectorResource = gatewaySvc.createResourceWithParams('/em/api/connector/espp/connectorCompanyFiles');
            return connectorResource.query().$promise;
        };

        me.getEsppTransfers = function (pageSize, pageNum) {
            var esppResource = gatewaySvc.createResourceWithParams('/em/api/connector/espp/transfers', { pageSize: pageSize, page: pageNum });
            return esppResource.query().$promise;
        };

        me.esppIntegrationScheduleExport = function (connectorCompanyFileId, asOfDate, exportType, purchaseDate, ticker) {
            var esppResource = gatewaySvc.createResourceWithParams('/em/api/connector/espp/scheduleEsppPurchaseExport', { connectorCompanyFileId, asOfDate, exportType, purchaseDate, ticker });
            return esppResource.set().$promise;
        };

        me.esppIntegrationScheduleCorrectionExport = function (asOfDate, exportType, purchaseDate, ticker) {
            var esppResource = gatewaySvc.createResourceWithParams('/em/api/connector/espp/scheduleEsppPurchaseCorrectionExport', { asOfDate, exportType, purchaseDate, ticker });
            return esppResource.set().$promise;
        };

        me.getTickers = function () {
            var esppResource = gatewaySvc.createResource('/em/api/securities/tickers');
            return esppResource.query().$promise;
        };

        // End ESPP NextGen
    }

})();