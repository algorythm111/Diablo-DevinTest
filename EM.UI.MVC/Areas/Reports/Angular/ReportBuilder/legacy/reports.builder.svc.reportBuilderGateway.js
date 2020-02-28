(function() {

    angular.module("reports.reportbuilder").service("reportBuilderGatewaySvc", gwFn);

    gwFn.$inject = ["$resource", "gatewaySvc", "$q"];
    function gwFn($resource, gatewaySvc, $q) {
        var me = this;

        me.getAllAvailableReports = function() {
            var getAllAvailableReportsResource = gatewaySvc.createResource("/EM/api/reports");
            return getAllAvailableReportsResource.query().$promise;
        };

        me.getReport = function(reportCode) {
            var getReportResource = gatewaySvc
                .createResourceWithParams("/EM/api/reports/:code/", { code: reportCode }, null, false);
            return getReportResource.query().$promise;
        };

        me.getReportSourceCategory = function (sourceTypeId) {
            var resource = gatewaySvc.createResourceWithParams('/em/api/reports/sourceCategory/:sourceType', { sourceType: sourceTypeId },true);
            return resource.query().$promise;
        }
        me.getReportSourceSubCategory = function (sourceTypeId,categoryId) {
            var resource = gatewaySvc.createResourceWithParams('/em/api/reports/sourceSubCategory/:sourceType/:categoryId', { sourceType: sourceTypeId, categoryId: categoryId }, true);
            return resource.query().$promise;
        }
        me.getSourceReports = function (sourceTypeId, categoryId,subCategoryId) {
            var resource = gatewaySvc.createResourceWithParams('/em/api/reports/sourceReports/:sourceType/:categoryId/:subCategoryId', { sourceType: sourceTypeId, categoryId: categoryId, subCategoryId: subCategoryId },true);
            return resource.query().$promise;
        }
        me.getReportDetails = function (sourceTypeId, orgReportCode) {
            var resource = gatewaySvc.createResourceWithParams('/em/api/reports/reportDetails/:sourceType/:origReportCode', { sourceType: sourceTypeId, origReportCode: orgReportCode });
            return resource.query().$promise;
        }
        me.getColumnSpecification = function (columnId) {
            var resource = gatewaySvc.createResourceWithParams('/em/api/reports/columnSpecification/:columnId', { columnId: columnId});
            return resource.query().$promise;
        }
        me.saveReport = function (report) {
            var saveRpt = gatewaySvc.createResourceWithParams("/em/api/reports/reportBuilder/submitReport", false);
            return saveRpt.set(report).$promise;
        }
        me.getQuickLookUrl = function(reportCode) {
            var getQLResource = gatewaySvc
                .createResourceWithParams("/EM/api/reports/quicklook/:code/", { code: reportCode }, null, false);
            return getQLResource.query().$promise;
        };

        me.getFavoriteReports = function() {
            var getFavoriteReportsResource = gatewaySvc.createResource("/EM/api/reports/favorite");
            return getFavoriteReportsResource.query().$promise;
        };

        me.getRecentReports = function() {
            var getRecentReportsResource = gatewaySvc.createResource("/EM/api/reports/recent");
            return getRecentReportsResource.query().$promise;
        };

        me.updateFavorite = function(report) {
            var updateFavoriteReportsResource = gatewaySvc
                .createResourceWithParams("/EM/api/reports/favorite", null, false);
            return updateFavoriteReportsResource.update(report).$promise;
        };

        me.getFilters = function(reportCode) {
            var getFiltersResource = gatewaySvc
                .createResourceWithParams("/EM/api/reports/filters/:code/", { code: reportCode }, null, false);
            return getFiltersResource.query().$promise;
        };

        me.getFormReportFilters = function(reportCode) {
            var getPromise = gatewaySvc
                .createResourceWithParams("/EM/api/reports/formreportfilters/:reportcode/", { reportcode: reportCode });
            return getPromise.query().$promise;
        }

        me.getOptions = function() {
            var getOptionsResource = gatewaySvc.createResource("/EM/api/reports/options");
            return getOptionsResource.query().$promise;
        };

        me.updateOptions = function(reportCode, options) {
            var updateFavoriteReportsResource = gatewaySvc
                .createResourceWithParams("/EM/api/reports/options/:code/", { code: reportCode }, null, false);
            return updateFavoriteReportsResource.update(options).$promise;
        };

        me.getAllCriteria = function(reportCode) {
            var getAllCriteriaResource = gatewaySvc
                .createResourceWithParams("/EM/api/reports/criteria/:code/", { code: reportCode }, null, false);
            return getAllCriteriaResource.query().$promise;
        };

        me.getCriteria = function(reportCode, criteriaName) {
            var getCriteriaResource = gatewaySvc
                .createResourceWithParams("/EM/api/reports/criteria/:code/:criteria",
                    { code: reportCode, criteria: criteriaName },
                    null,
                    false);
            return getCriteriaResource.query().$promise;
        };

        me.saveCriteria = function(reportCode, criteriaName, filterGraph) {
            var saveCriteriaResource = gatewaySvc
                .createResourceWithParams("/EM/api/reports/criteria/:code/:criteria",
                    { code: reportCode, criteria: criteriaName },
                    null,
                    false);
            return saveCriteriaResource.update(filterGraph).$promise;
        };

        me.runReport = function(reportType, filterGraph, responseAsByteArray) {
            var runReport = gatewaySvc
                .createResourceWithParams("/EM/api/reports/:type",
                    { type: reportType },
                    null,
                    false,
                    responseAsByteArray);
            return runReport.set(filterGraph).$promise;
        };

        me.searchFilterItems = function(filterName, searchText) {
            var searchFilterItemsPromise = gatewaySvc
                .createResourceWithParams("/EM/api/reports/search/:filter/:value",
                    { filter: filterName, value: searchText },
                    null,
                    false);
            return searchFilterItemsPromise.query().$promise;
        };

        me.saveCustomReport = function(customInteractiveReport) {
            var saveCustomReport = gatewaySvc.createResourceWithParams("/EM/api/reports/interactive", null, false);
            return saveCustomReport.update(customInteractiveReport).$promise;
        };

    }

})();