(function () {
    "use strict";
    angular.module("reports.batch").service("batchReportGatewaySvc", gwFn);

    gwFn.$inject = ["$resource", "gatewaySvc", "$q"];
    function gwFn($resource, gatewaySvc, $q) {
        var me = this;
        // batch report
         // BATCH REPORTS 
        me.getBatchReportsList = function () {
            var getBatchReportsList = gatewaySvc.createResourceWithParams("/EM/api/reports/batch", null, false);
            return getBatchReportsList.query().$promise;
        };

        me.getBatchReportDetails = function (batchReportId) {
            var getBatchReportDetails = gatewaySvc.createResourceWithParams("/EM/api/reports/batch/:id", { id: batchReportId }, false);
            return getBatchReportDetails.query().$promise;
        };
        
        me.persistBatchReport = function (batchReport) {
            var saveBatchReport = gatewaySvc.createResourceWithParams("/EM/api/reports/batch/:id", { id: batchReport.id }, false);
            return saveBatchReport.update(batchReport).$promise;
        };

        me.deleteBatchReport = function (batchId) {
            var deleteBatchReport = gatewaySvc.createResourceWithParams("/EM/api/reports/batch/:id", { id: batchId }, false);
            return deleteBatchReport.delete().$promise;
        };

        me.copyBatchReport = function (batchId) {
            var resource = gatewaySvc.createResourceWithParams("/EM/api/reports/batch/:id/copy", { id: batchId }, false);
            return resource.set().$promise;
        };

        me.saveBatchReportTypes = function (batchId, batchReportTypes) {
            var setBatchReportTypes = gatewaySvc.createResourceWithParams("/EM/api/reports/batch/:id/types", { id: batchId }, false);
            return setBatchReportTypes.set(batchReportTypes).$promise;
        };
        // -----------------
        // entry (reports)
        // BATCH REPORT ENTRY
        me.loadReportDetails = function (batchReportEntryId) {
            var getReportDetails = gatewaySvc.createResourceWithParams("/EM/api/reports/batch/report/:id", { id: batchReportEntryId }, false);
            return getReportDetails.query().$promise;
        };
        
        me.saveReportEntry = function (sre) {
            var saveReportEntry = gatewaySvc.createResourceWithParams("/EM/api/reports/batch/report/:id", { id: sre.id }, false);
            return saveReportEntry.update(sre).$promise;
        };
        
        me.addReportToBatch = function (batchReportId, reportCode) {
            var addReportEntry = gatewaySvc.createResourceWithParams("/EM/api/reports/batch/:batchReportId/report", { batchReportId: batchReportId }, false);
            return addReportEntry.set(angular.toJson(reportCode)).$promise;
        };

        me.deleteReportFromBatch = function (batchReportId, reportCode) {
            var deleteReportEntry = gatewaySvc.createResourceWithParams("/EM/api/reports/batch/:batchReportId/report/:reportCode", {  batchReportId: batchReportId, reportCode: reportCode}, false);
            return deleteReportEntry.delete().$promise;
        };

        me.getAllReports = function () {
            var getReports = gatewaySvc.createResourceWithParams("/EM/api/reports/batch/report/", null, false);
            return getReports.query().$promise;
        };
        
        // ---------------------
        // queue
        // BATCH REPORT QUEUE
        me.getBatchQueue = function () {
            var getBatchQueue = gatewaySvc.createResourceWithParams("/EM/api/reports/batch/queue", null, false);
            return getBatchQueue.query().$promise;
        };

        me.deleteBatchReportJob = function (batchReportJobId) {
            var deleteBatchReportJob = gatewaySvc.createResourceWithParams("/EM/api/reports/batch/queue/:batchReportJobId", { batchReportJobId: batchReportJobId }, false);
            return deleteBatchReportJob.delete().$promise;
        };

        // ---------------------
        // schedule
         // BATCH REPORT SCHEDULE
        me.getScheduleOptionsForBatch = function (batchReportId) {
            var getScheduleOptionsForBatch = gatewaySvc.createResourceWithParams("/EM/api/reports/batch/schedule/:batchReportId", { batchReportId: batchReportId }, false);
            return getScheduleOptionsForBatch.query().$promise;
        };

        me.getScheduleForBatch = function (batchReportId) {
            var getScheduleForBatch = gatewaySvc.createResourceWithParams("/EM/api/reports/batch/:batchReportId/schedule", { batchReportId: batchReportId }, false);
            return getScheduleForBatch.query().$promise;
        };
        
        me.persistSchedule = function (batchSchedule) {
            var updateSchedule = gatewaySvc.createResourceWithParams("/EM/api/reports/batch/:batchReportId/schedule", { batchReportId: batchSchedule.reportBatchId }, false);
            return updateSchedule.set(batchSchedule).$promise;
        };

        //action 1 => suspend, 2 => resume
        me.actionSchedule = function (batchReportId, scheduleId, state) {
            var actionSchedule = gatewaySvc.createResourceWithParams("/EM/api/reports/batch/:batchReportId/schedule/:scheduleId", { batchReportId: batchReportId, scheduleId: scheduleId }, false);
            return actionSchedule.update(state).$promise;
        };

        // ---------------------
        // submit
          // BATCH REPORT SUBMIT
        me.loadSubmitOptions = function (batchReportId) {
            var loadSubmitOptions = gatewaySvc.createResourceWithParams("/EM/api/reports/batch/:batchReportId/submit", { batchReportId: batchReportId }, false);
            return loadSubmitOptions.query().$promise;
        };
        
        me.submitBatch = function (submitInfo) {
            var submitBatch = gatewaySvc.createResourceWithParams("/EM/api/reports/batch/:batchReportId/submit", { batchReportId: submitInfo.batchReportId }, false);
            return submitBatch.set(submitInfo).$promise;
        };
        // ---------------------

        //download - delete files
        me.downloadFile = function(jobId, type) {
            var downloadFile = gatewaySvc
                .createResourceWithParams("/EM/api/reports/batch/file/:jobId/:type",
                    { type: type, jobId: jobId },
                    false, false, true);
            return downloadFile.query().$promise;
        };

        me.deleteFile = function(jobId, type) {
            var downloadFile = gatewaySvc
                .createResourceWithParams("/EM/api/reports/batch/file/:jobId/:type",
                    { type: type, jobId: jobId },
                    false);
            return downloadFile.delete().$promise;
        };
    }
    
})();
