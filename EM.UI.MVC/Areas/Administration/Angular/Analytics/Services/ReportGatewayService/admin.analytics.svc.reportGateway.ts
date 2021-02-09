namespace admin.analytics {

  export class ReportGatewayService {

    //#region Constructor
    public static readonly $inject = ['$resource', 'gatewaySvc', '$q'];

    constructor(
      private $resource: ng.resource.IResourceService,
      private gatewaySvc: GatewayService,
      private $q: IQService,
    ) { }
    //#endregion

    //#region  Methods: Public
    getAllAvailableReports() {
      var getAllAvailableReportsResource = this.gatewaySvc.createResource('/EM/api/reports');
      return getAllAvailableReportsResource.query().$promise;
      };

      getAllAvailableReportsForCapAnalytics() {
          var getAllAvailableReportsForCapAnalyticsResource = this.gatewaySvc.createResource('/EM/api/reports/capanalyticsrelative');
          return getAllAvailableReportsForCapAnalyticsResource.query().$promise;
      };

    getReport(reportCode) {
      var getReportResource = this.gatewaySvc
        .createResourceWithParams('/EM/api/reports/:code/', { code: reportCode }, null, false);
      return getReportResource.query().$promise;
    };

    getPurchasePeriodsForEsppReports(offeringPeriodId) {
      var resource = this.gatewaySvc.createResourceWithParams('/em/api/espp/offeringperiods/:offeringPeriodId/purchaseperiods', { offeringPeriodId: offeringPeriodId });
      return resource.query().$promise;
    }

    getQuickLookUrl(reportCode) {
      var getQLResource = this.gatewaySvc
        .createResourceWithParams('/EM/api/reports/quicklook/:code/', { code: reportCode }, null, false);
      return getQLResource.query().$promise;
    };

    getFavoriteReports() {
      var getFavoriteReportsResource = this.gatewaySvc.createResource('/EM/api/reports/favorite');
      return getFavoriteReportsResource.query().$promise;
    };

    getRecentReports() {
      var getRecentReportsResource = this.gatewaySvc.createResource('/EM/api/reports/recent');
      return getRecentReportsResource.query().$promise;
    };

    updateFavorite(report) {
      var updateFavoriteReportsResource = this.gatewaySvc
        .createResourceWithParams('/EM/api/reports/favorite', null, false);
      return updateFavoriteReportsResource.update(report).$promise;
    };
    updateHideFormulasInExcel(report) {
      var updateHideFormulasInExcelResource = this.gatewaySvc
        .createResourceWithParams('/EM/api/reports/formulasinexcel', null, false);
      return updateHideFormulasInExcelResource.update(report).$promise;
    };

    getFilters(reportCode) {
      var getFiltersResource = this.gatewaySvc
        .createResourceWithParams('/EM/api/reports/filters/:code/', { code: reportCode }, null, false);
      return getFiltersResource.query().$promise;
    };

    getFormReportFilters(reportCode) {
      var getPromise = this.gatewaySvc
        .createResourceWithParams('/EM/api/reports/formreportfilters/:reportcode/', { reportcode: reportCode });
      return getPromise.query().$promise;
    }

    getOptions() {
      var getOptionsResource = this.gatewaySvc.createResource('/EM/api/reports/options');
      return getOptionsResource.query().$promise;
    };

    updateOptions(reportCode, options) {
      var updateFavoriteReportsResource = this.gatewaySvc
        .createResourceWithParams('/EM/api/reports/options/:code/', { code: reportCode }, null, false);
      return updateFavoriteReportsResource.update(options).$promise;
    };

    getAllCriteria(reportCode) {
      var getAllCriteriaResource = this.gatewaySvc
        .createResourceWithParams('/EM/api/reports/criteria/:code/', { code: reportCode }, null, false);
      return getAllCriteriaResource.query().$promise;
    };

    getCriteria(reportCode, criteriaName) {
      var getCriteriaResource = this.gatewaySvc
        .createResourceWithParams('/EM/api/reports/criteria/:code/:criteria',
          { code: reportCode, criteria: criteriaName },
          null,
          false);
      return getCriteriaResource.query().$promise;
    };

    saveCriteria(reportCode, criteriaName, filterGraph) {
      var saveCriteriaResource = this.gatewaySvc
        .createResourceWithParams('/EM/api/reports/criteria/:code/:criteria',
          { code: reportCode, criteria: criteriaName },
          null,
          false);
      return saveCriteriaResource.update(filterGraph).$promise;
    };

    runReport(reportType, filterGraph, responseAsByteArray) {
      var runReport = this.gatewaySvc
        .createResourceWithParams('/EM/api/reports/:type',
          { type: reportType },
          null,
          false,
          responseAsByteArray);
      return runReport.set(filterGraph).$promise;
    };

    searchFilterItems(filterName, searchText) {
      var searchFilterItemsPromise = this.gatewaySvc
        .createResourceWithParams('/EM/api/reports/search/:filter/:value',
          { filter: filterName, value: searchText },
          null,
          false);
      return searchFilterItemsPromise.query().$promise;
    };

    saveCustomReport(customInteractiveReport) {
      var saveCustomReport = this.gatewaySvc.createResourceWithParams('/EM/api/reports/interactive', null, false);
      return saveCustomReport.update(customInteractiveReport).$promise;
    };

    keepAlive() {
      var getRecentReportsResource = this.gatewaySvc.createResource('/EM/api/reports/KeepAlive');
      return getRecentReportsResource.query().$promise;
    };

    deleteReport(reportCode) {
      var deleteReport = this.gatewaySvc.createResourceWithParams('/EM/api/reports/DeleteReport/:code', { code: reportCode }, null, false);
      return deleteReport.query().$promise;
    };
    //#endregion

    //#region Methods: Private
    //#endregion
  }

  (function () {
    angular.module('admin.analytics')
      .service('reportGatewaySvc', ReportGatewayService);

  })();
}
