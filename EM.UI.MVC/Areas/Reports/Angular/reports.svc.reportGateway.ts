(function () {

    angular.module("reports").service("reportGatewaySvc", gwFn);

    gwFn.$inject = ["$resource", "gatewaySvc", "$q"];
    function gwFn($resource, gatewaySvc, $q) {
        var me = this;
        const logiReportApiUrl = "/EM/api/reports/logi";
        const logiAccountApiUrl = "/EM/api/Logi/account";

        me.getAllAvailableReports = function () {
            var getAllAvailableReportsResource = gatewaySvc.createResource("/EM/api/reports");
            return getAllAvailableReportsResource.query().$promise;
        };

        me.getReport = function (reportCode) {
            var getReportResource = gatewaySvc
                .createResourceWithParams("/EM/api/reports/:code/", { code: reportCode }, null, false);
            return getReportResource.query().$promise;
        };

        me.getPurchasePeriodsForEsppReports = function (offeringPeriodId) {
            var resource = gatewaySvc.createResourceWithParams('/em/api/espp/offeringperiods/:offeringPeriodId/purchaseperiods', { offeringPeriodId: offeringPeriodId });
            return resource.query().$promise;
        }

        me.getQuickLookUrl = function (reportCode) {
            var getQLResource = gatewaySvc
                .createResourceWithParams("/EM/api/reports/quicklook/:code/", { code: reportCode }, null, false);
            return getQLResource.query().$promise;
        };

        me.getFavoriteReports = function () {
            var getFavoriteReportsResource = gatewaySvc.createResource("/EM/api/reports/favorite");
            return getFavoriteReportsResource.query().$promise;
        };

        me.getRecentReports = function () {
            var getRecentReportsResource = gatewaySvc.createResource("/EM/api/reports/recent");
            return getRecentReportsResource.query().$promise;
        };

        me.updateFavorite = function (report) {
            var updateFavoriteReportsResource = gatewaySvc
                .createResourceWithParams("/EM/api/reports/favorite", null, false);
            return updateFavoriteReportsResource.update(report).$promise;
        };
        me.updateHideFormulasInExcel = function (report) {
            var updateHideFormulasInExcelResource = gatewaySvc
                .createResourceWithParams("/EM/api/reports/formulasinexcel", null, false);
            return updateHideFormulasInExcelResource.update(report).$promise;
        };

        me.getFilters = function (reportCode) {
            var getFiltersResource = gatewaySvc
                .createResourceWithParams("/EM/api/reports/filters/:code/", { code: reportCode }, null, false);
            return getFiltersResource.query().$promise;
        };

        me.getFormReportFilters = function (reportCode) {
            var getPromise = gatewaySvc
                .createResourceWithParams("/EM/api/reports/formreportfilters/:reportcode/", { reportcode: reportCode });
            return getPromise.query().$promise;
        }

        me.getOptions = function () {
            var getOptionsResource = gatewaySvc.createResource("/EM/api/reports/options");
            return getOptionsResource.query().$promise;
        };

        me.updateOptions = function (reportCode, options) {
            var updateFavoriteReportsResource = gatewaySvc
                .createResourceWithParams("/EM/api/reports/options/:code/", { code: reportCode }, null, false);
            return updateFavoriteReportsResource.update(options).$promise;
        };

        me.getAllCriteria = function (reportCode) {
            var getAllCriteriaResource = gatewaySvc
                .createResourceWithParams("/EM/api/reports/criteria/:code/", { code: reportCode }, null, false);
            return getAllCriteriaResource.query().$promise;
        };

        me.getCriteria = function (reportCode, criteriaName) {
            var getCriteriaResource = gatewaySvc
                .createResourceWithParams("/EM/api/reports/criteria/:code/:criteria",
                    { code: reportCode, criteria: criteriaName },
                    null,
                    false);
            return getCriteriaResource.query().$promise;
        };

        me.saveCriteria = function (reportCode, criteriaName, filterGraph) {
            var saveCriteriaResource = gatewaySvc
                .createResourceWithParams("/EM/api/reports/criteria/:code/:criteria",
                    { code: reportCode, criteria: criteriaName },
                    null,
                    false);
            return saveCriteriaResource.update(filterGraph).$promise;
        };

        me.runReport = function (reportType, filterGraph, responseAsByteArray) {
            var runReport = gatewaySvc
                .createResourceWithParams("/EM/api/reports/:type",
                    { type: reportType },
                    null,
                    false,
                    responseAsByteArray);
            return runReport.set(filterGraph).$promise;
        };

        me.searchFilterItems = function (filterName, searchText) {
            var searchFilterItemsPromise = gatewaySvc
                .createResourceWithParams("/EM/api/reports/search/:filter/:value",
                    { filter: filterName, value: searchText },
                    null,
                    false);
            return searchFilterItemsPromise.query().$promise;
        };

        me.saveCustomReport = function (customInteractiveReport) {
            var saveCustomReport = gatewaySvc.createResourceWithParams("/EM/api/reports/interactive", null, false);
            return saveCustomReport.update(customInteractiveReport).$promise;
        };

        me.keepAlive = function () {
            var getRecentReportsResource = gatewaySvc.createResource("/EM/api/reports/KeepAlive");
            return getRecentReportsResource.query().$promise;
        };

        me.deleteReport = function (reportCode) {
            var deleteReport = gatewaySvc.createResourceWithParams("/EM/api/reports/DeleteReport/:code", { code: reportCode }, null, false);
            return deleteReport.query().$promise;
        };

        me.getInfoForLogiReport = function (logiReportId: string = null) {
            let urlForInfoForLogiReport = logiReportId != null ? `${logiReportApiUrl}/infoForLogiReport/${logiReportId}` : `${logiReportApiUrl}/infoForLogiReport`;
            const getInfoForLogiReport = gatewaySvc.createResource(urlForInfoForLogiReport);
            return getInfoForLogiReport.query().$promise;
        };

        me.getAllLogiReports = function () {
            const getAllLogiReportsResource = gatewaySvc.createResource(logiReportApiUrl + "/allLogiReports");
            return getAllLogiReportsResource.query().$promise;
        };
        me.getAllCatagoryList = function () {
            var getCategoryNamePromise = gatewaySvc.createResource('/EM/api/EquityHolderAttribute/names');
            return getCategoryNamePromise.query().$promise;
        };
        me.updateLogiFavorite = function (report) {
            const updateLogiFavoriteReportsResource = gatewaySvc.createResourceWithParams(logiReportApiUrl + "/favorite", null, false);
            return updateLogiFavoriteReportsResource.update(report).$promise;
        };


        me.getLogiLogonSession = function () {
            const getLogiLogonSessionResource = gatewaySvc.createResource(logiAccountApiUrl + "/sessionToken");
            return getLogiLogonSessionResource.set().$promise;
        };

        me.getLogiDataDiscoveryToken = function () {
            const getLogiDataDiscoveryToken = gatewaySvc.createResource(logiAccountApiUrl + "/DataDiscoveryToken", null, false);
            return getLogiDataDiscoveryToken.set().$promise;
        };

        me.getLogiReportCatSubCat = function (categoryId: number) {
            const getLogiReportCatSubCatResource = gatewaySvc.createResourceWithParams(logiReportApiUrl + "/logiReportCategoySubCategory/:categoryId", { categoryId: categoryId }); 
            return getLogiReportCatSubCatResource.set().$promise;
        };

        me.getAllReportsFromManaged = function () {
            const getAllReportsFromManagedResource = gatewaySvc.createResource(logiReportApiUrl + "/allReportsFromManaged");
            return getAllReportsFromManagedResource.query().$promise;
        };

        me.createOrUpdateLogiReport = function (logiReport: LogiReport): ng.IPromise<util.interfaces.ISaveResult> {
            const createOrUpdateLogiReportResource = gatewaySvc.createResource(logiReportApiUrl + "/createOrUpdateCustomReport");
            return createOrUpdateLogiReportResource.set(logiReport).$promise;
        };

        me.deleteLogiReport = function (reportId) {
            const deleteLogiReportResource = gatewaySvc.createResourceWithParams(logiReportApiUrl + "/deleteCustomReport/:logiReportId", { logiReportId: reportId });
            return deleteLogiReportResource.delete().$promise;
        };

        me.updateCustomReportCatSubcat = function (logiReport: LogiReport): ng.IPromise<util.interfaces.ISaveResult> {
            const createOrUpdateLogiReportResource = gatewaySvc.createResource(logiReportApiUrl + "/updateCustomReportCatSubcat");
            return createOrUpdateLogiReportResource.set(logiReport).$promise;
        };

        me.keepAliveLogiSession = function () {
            var getRecentReportsResource = gatewaySvc.createResource(logiAccountApiUrl + "/KeepAliveLogiSession");
            return getRecentReportsResource.set().$promise;
        };
    }
})();