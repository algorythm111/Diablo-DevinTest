(function () {

    angular.module('reports.batch').service('batchReportSvc', svcFn);

    svcFn.$inject = ["batchReportGatewaySvc", "$q", "$uibModal", "$location", "gatewaySvc", "uiGridConstants", "profileState"];
    
    function svcFn(batchReportGatewaySvc, $q, $uibModal, $location, gatewaySvc, uiGridConstants, profileState) {
        var me = this;
        me.gateway = batchReportGatewaySvc;
        me.profileState = profileState;
        //
        me.isInitialized = { initialized: false };
        me.batchReport = {};
        me.batchReports = [];
        me.batchJobs = [];

        me.validationContext = {};
        me.validationContext.persistTabErrors = false;
        me.validationContext.activeForm = "Admin";
        me.validationContext.adminForm = true;

        me.validationContext.isValid = function () {
            return me.validationContext.adminForm;
        }        

        // get all batch Reports
        me.getBatchReportsList = function () {
            var promise = me.gateway.getBatchReportsList();
            promise.then(function (response) {
                if(response.data !== null)
                    me.batchReports = response.data;
                
                me.isInitialized.initialized = true;
            });
            return promise;
        }

        me.getBatchQueue = function () {
            var promise = me.gateway.getBatchQueue();
            promise.then(function (response) {
                if (response.data !== null)
                    me.batchJobs = response.data;

                me.isInitialized.initialized = true;
            });
            return promise;
        }

        me.getBatchQueue = function (pageSize = null, pageNum = null) {
            if (!pageSize) {
                pageSize = 100;
            }

            if (!pageNum) {
                pageNum = 1;
            }

            var promise = me.gateway.getBatchQueue(pageSize, pageNum);
            promise.then(function (response) {
                if (response.data !== null)
                    me.batchJobs = response.data;

                me.isInitialized.initialized = true;
            });
            return promise;
        }


        me.getBatchReportDetails = function(id) {

            var getBatchReportPromise = me.gateway.getBatchReportDetails(id);
            return getBatchReportPromise;
        }


        // when creating a new batch report
        me.initializeNewBatchReport = function () {
            me.profileState.reload()
                .then(function (data) {
                    var destinationFolder = `~\\${me.profileState.clientCompanyId}`;
                    me.batchReport = {
                        id: 0,
                        companyId: me.profileState.companyId,
                        companyName: me.profileState.companyName,
                        batchName: "",
                        destinationFolder: destinationFolder,
                        appendJobNumberInName: false,
                        prefixClientCompanyIdInName: false,
                        includeFiscalPeriodInName: false,
                        includePlanFasParameterReport: false,
                        includeDateInName: false,
                        ftpReport: false,
                        suppressReportParametersOnCSV: false,
                        ftpUserName: "",
                        ftpDomain: "",
                        ftpPassword: "",
                        reports: []
                    };
                    me.isInitialized.initialized = true;
                });
        }
        

        me.loadReportDetails = function (batchReportEntryId) {
            return me.gateway.loadReportDetails(batchReportEntryId);
        }
        
        me.getAllReports = function () {
            return me.gateway.getAllReports();
        };

        me.addReportToBatch = function(batchReportId, reportCode) {
            return me.gateway.addReportToBatch(batchReportId, reportCode);
        };

        me.deleteReportFromBatch = function(batchReportId, reportCode) {
            return me.gateway.deleteReportFromBatch(batchReportId, reportCode);
        };

        me.saveSelectedReportEntry = function(selectedReport) {
            var promise = me.gateway.saveReportEntry(selectedReport);
            promise.then(function() {
                //update me.batchReport.reports with new updated??
            });
            return promise;
        };

        me.persistBatchReport = function () {
            return me.gateway.persistBatchReport(me.batchReport);
            //promise.then(function () {
            //     //need to update anything??? don't think so.
            //});
        }

        me.deleteBatchReport = function (batchReportId) {
            return me.gateway.deleteBatchReport(batchReportId);
        }

        me.copyBatchReport = function (batchReportId) {
            return me.gateway.copyBatchReport(batchReportId);
        }

        me.saveBatchReportTypes = function(batchId, batchReportTypes) {
            return me.gateway.saveBatchReportTypes(batchId, batchReportTypes);
        };
        
        me.deleteBatchReportJob = function (batchReportJobId) {
            return me.gateway.deleteBatchReportJob(batchReportJobId);
        }
        
        // Batch Report Schedules
        me.getScheduleOptionsForBatch = function (batchReportId) {
            return me.gateway.getScheduleOptionsForBatch(batchReportId);
        };

        me.getScheduleForBatch = function (batchReportId) {
            return me.gateway.getScheduleForBatch(batchReportId);
        };

        me.persistSchedule = function (schedule) {
            return me.gateway.persistSchedule(schedule);
        };
        
        // action 1 => suspend
        me.suspendBatchSchedule = function (schedule) {
            return me.gateway.actionSchedule(schedule.reportBatchId, schedule.id, 1);
        };

        // action 2 => resume
        me.resumeBatchSchedule = function (schedule) {
            return me.gateway.actionSchedule(schedule.reportBatchId, schedule.id, 2);
        };

        // ------

        // SUBMIT

        me.loadSubmitOptions = function (batchReportId) {
            return me.gateway.loadSubmitOptions(batchReportId);
        };

        me.submitBatch = function (submitInfo) {
            return me.gateway.submitBatch(submitInfo);
        };
        // -----



        // DOWNLOAD - DELETE FILES
        me.downloadFile = function(jobId, type) {
            return me.gateway.downloadFile(jobId, type);
        };

        me.deleteFile = function(jobId, type) {
            return me.gateway.deleteFile(jobId, type);
        };

    }
})();
