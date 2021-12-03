namespace admin.analytics {
 
  class AdminAnalyticsParticipantSelectionController {

    //#region Fields: Public
    pageName = 'Participant Selection';
    isLoaded = true;
    serverFilters: any;
    asOfDate: Date;
    columnDefs: uiGrid.IColumnDef[] = [

      // visible columns
      { field: 'displayName', displayName: 'NAME', visible: true, minWidth: 200, name: 'NAME' },
      { field: 'equityHolderCode', displayName: 'PARTICIPANT ID', visible: true, name: 'equityHolderCode' },
      { field: 'equityHolderCompanyInfo.relationship', displayName: 'RELATIONSHIP', visible: true, filter: { type: 'select' }, name: 'equityHolderCompanyInfo.relationship' },
      { field: 'equityHolderCompanyInfo.status', displayName: 'STATUS', visible: true, filter: { type: 'select' }, name: 'equityHolderCompanyInfo.status' },
      { field: 'equityHolderCompanyInfo.department', displayName: 'DEPARTMENT', visible: true, filter: { type: 'select' }, name: 'equityHolderCompanyInfo.department' },
      { field: 'equityHolderCompanyInfo.hireDate', displayName: 'HIRE DATE', cellFilter: 'date:"MM/dd/yyyy"', type: 'date', filterCellFiltered: true, visible: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', name: 'equityHolderCompanyInfo.hireDate' },
      { field: 'equityHolderCompanyInfo.branch', displayName: 'BRANCH', visible: true, filter: { type: 'select' }, name: 'equityHolderCompanyInfo.branch' },
      { field: 'equityHolderCompanyInfo.section', displayName: 'SECTION', visible: true, filter: { type: 'select' }, name: 'equityHolderCompanyInfo.section' },
      { field: 'equityHolderCompanyInfo.experienceGroup', displayName: 'EXPERIENCE GROUP', visible: true, filter: { type: 'select' }, name: 'equityHolderCompanyInfo.experienceGroup' },

      // hidden first columns
      { field: 'firstName', displayName: 'FIRST NAME', visible: false, name: 'firstName' },
      { field: 'middleName', displayName: 'MIDDLE NAME', visible: false, name: 'middleName' },
      { field: 'lastName', displayName: 'LAST NAME', visible: false, name: 'lastName' },
      { field: 'ownerName', displayName: 'OWNER NAME', visible: false, name: 'ownerName' },
      { field: 'nickName', displayName: 'NICK NAME', visible: false, name: 'nickName' },
      { field: 'emailAddress', displayName: 'EMAIL ADDRESS', visible: false, name: 'emailAddress' },
      { field: 'referenceField', displayName: 'REFERENCE FIELD', visible: false, name: 'referenceField' },
      { field: 'dateOfBirth', displayName: 'DATE OF BIRTH', cellFilter: 'date:"MM/dd/yyyy"', type: 'date', filterCellFiltered: true, visible: false, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', name: 'dateOfBirth' },
      { field: 'retirementEligibilityDate', displayName: 'RETIREMENT ELIGIBILITY DATE', cellFilter: 'date:"MM/dd/yyyy"', type: 'date', filterCellFiltered: true, visible: false, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', name: 'retirementEligibilityDate' },
      { field: 'transferAgentAccountNumber', displayName: 'TRANSFER AGENT ACCOUNT NUMBER', visible: false, name: 'transferAgentAccountNumber' },
      { field: 'comments', displayName: 'COMMENTS', visible: false, name: 'comments' },
      { field: 'equityHolderInfo.securityHolderGroup', displayName: 'SECURITY HOLDER GROUP', visible: false, name: 'equityHolderInfo.securityHolderGroup' },
      { field: 'equityHolderInfo.securityHolderCategory', displayName: 'SECURITY HOLDER CATEGORY', visible: false, name: 'equityHolderInfo.securityHolderCategory' },
      { field: 'equityHolderInfo.annualSalary', displayName: 'ANNUAL SALARY', type: 'number', visible: false, name: 'equityHolderInfo.annualSalary' },
      { field: 'equityHolderInfo.compensationSource', displayName: 'COMPENSATION SOURCE', visible: false, name: 'equityHolderInfo.compensationSource' },
      { field: 'equityHolderInfo.citizenship', displayName: 'CITIZENSHIP', visible: false, name: 'equityHolderInfo.citizenship' },
      { field: 'equityHolderInfo.exerciseTaxTreatment', displayName: 'EXERCISE TAX TREATMENT', visible: false, name: 'equityHolderInfo.exerciseTaxTreatment' },
      { field: 'equityHolderInfo.expatriateTaxStatus', displayName: 'EXPATRIATE TAX STATUS', visible: false, name: 'equityHolderInfo.expatriateTaxStatus' },
      { field: 'equityHolderInfo.homeCountry', displayName: 'HOME COUNTRY', visible: false, name: 'equityHolderInfo.homeCountry' },
      { field: 'equityHolderInfo.hostCountry', displayName: 'HOST COUNTRY', visible: false, name: 'equityHolderInfo.hostCountry' },
      { field: 'equityHolderCompanyInfo.title', displayName: 'TITLE', visible: false, name: 'equityHolderCompanyInfo.title' },
      { field: 'equityHolderCompanyInfo.subsidiary', displayName: 'SUBSIDIARY', visible: false, filter: { type: 'select' }, name: 'equityHolderCompanyInfo.subsidiary' },
      { field: 'equityHolderCompanyInfo.taxEntityCode', displayName: 'TAX ENTITY CODE', visible: false, name: 'equityHolderCompanyInfo.taxEntityCode' },
      { field: 'equityHolderCompanyInfo.terminationDate', displayName: 'TERMINATION DATE', cellFilter: 'date:"MM/dd/yyyy"', type: 'date', filterCellFiltered: true, visible: false, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', name: 'equityHolderCompanyInfo.terminationDate' },
      { field: 'equityHolderCompanyInfo.terminationType', displayName: 'TERMINATION TYPE', visible: false, filter: { type: 'select' }, name: 'equityHolderCompanyInfo.terminationType' },
      { field: 'equityHolderCompanyInfo.isBlackoutInsider', displayName: 'BLACKOUT INSIDER', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true, name: 'equityHolderCompanyInfo.isBlackoutInsider' },
      { field: 'equityHolderCompanyInfo.isSection16Insider', displayName: 'SECTION 16 INSIDER', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true, name: 'equityHolderCompanyInfo.isSection16Insider' },
      { field: 'equityHolderCompanyInfo.isOfficer', displayName: 'OFFICER', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true, name: 'equityHolderCompanyInfo.isOfficer' },
      { field: 'equityHolderCompanyInfo.isNamedExecutive', displayName: 'NAMED EXECUTIVE', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true, name: 'equityHolderCompanyInfo.isNamedExecutive' },
      { field: 'equityHolderCompanyInfo.isOver10PercentOwner', displayName: 'OVER 10% OWNER', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true, name: 'equityHolderCompanyInfo.isOver10PercentOwner' },
      { field: 'equityHolderCompanyInfo.isDirector', displayName: 'DIRECTOR', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true, name: 'equityHolderCompanyInfo.isDirector' },
      { field: 'equityHolderCompanyInfo.suspendAwardVestUponTerm', displayName: 'SUSPEND VESTING ON TERM', visible: false, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true, filter: { type: 'select' }, name: 'equityHolderCompanyInfo.suspendAwardVestUponTerm' },
      { field: 'equityHolderCompanyInfo.ownershipPercent', displayName: 'OWNERSHIP PERCENT', type: 'number', visible: false, name: 'equityHolderCompanyInfo.ownershipPercent' }
    ];
    //#endregion

    //#region Properties: Public

    get dataPager() {
      return this.getDataPager();
    }

    get dataTransformer() {
      return data => this.transformData(data);
    }

    get analyticsService() {
      return this.analyticsSvc;
    }
    //#endregion

    // Injection notation needed for proper minification
    public static $inject: string[] = [
      '$scope',
      '$state',
      '$stateParams',
      '$uibModal',
      '$window',
      'analyticsSvc',
      'analyticsValidationService',
      'analyticsGatewaySvc',
      'gatewaySvc',
      'uiAlertsService',
      'validationService',
      '$timeout',
      '$q',
    ];

    constructor(
      private $scope: ng.IScope,
      private $state: ng.ui.IState,
      private $stateParams: ng.ui.IStateService,
      private $uibModal: ng.ui.bootstrap.IModalService,
      private $window: ng.IWindowService,
      private analyticsSvc: AdminAnalyticsService,
      private analyticsValidationSvc: AdminAnalyticsValidationService,
      private analyticsGatewaySvc: AnalyticsGatewayService,
      private gatewaySvc: GatewayService,
      private uiAlertsService: uic.UiAlertsService,
      private validationService: ValidationService,
      private $timeout: ng.ITimeoutService,
      private $q: IQService,
    ) {
      analyticsSvc.isInitialized.initialized = true;
      uiAlertsService.clearAlerts();
      this.setScopeWatcher();
      this.initPPTOptions();
    }

    //#region Methods: Public
    getDataPager() {
      return (pageSize, pageNum, asOfDate, filters) => {
        if (angular.isUndefined(asOfDate)) {
          asOfDate = new Date();
        }
        if (!filters) {
          filters = {};
        }
        filters['status'] = ['A'];

        var promise = this.analyticsSvc.getParticipants(pageSize, pageNum, asOfDate, filters);

        return promise;
      };
    }

    transformData(data) {
      const preselectedPpts = this.analyticsSvc.preselectedParticipants.rows.splice(0, this.analyticsSvc.preselectedParticipants.rows.length);
      data.forEach(a => {
        preselectedPpts.forEach(b => {
          if (a.id === b.id) {
            this.analyticsSvc.preselectedParticipants.rows.push(a);
          }
        })
      });
      return data;
    }

    //#endregion

    //#region Methods: Private
    private initPPTOptions() {
      const defer = this.$q.defer();
      const pptOptionsPromise = this.analyticsGatewaySvc.getPPTOptions();
      pptOptionsPromise.then((result) => {
        const filterOptionsObj = [];
        filterOptionsObj.push({ id: 'equityHolderInfo.securityHolderCategory', value: this.mashValues(result.securityHolderCategories) });
        filterOptionsObj.push({ id: 'equityHolderInfo.compensationSource', value: this.mashValues(result.compensationSources) });
        filterOptionsObj.push({ id: 'equityHolderInfo.exerciseTaxTreatment', value: this.mashValues(result.exerciseTaxTreatments) });
        filterOptionsObj.push({ id: 'equityHolderInfo.expatriateTaxStatus', value: this.mashValues(result.expatriateTaxStatuses) });
        filterOptionsObj.push({ id: 'equityHolderInfo.homeCountry', value: this.mashValues(result.homeCountries) });
        filterOptionsObj.push({ id: 'equityHolderInfo.hostCountry', value: this.mashValues(result.hostCountries) });
        filterOptionsObj.push({ id: 'equityHolderCompanyInfo.relationship', value: ['Employee', 'Non-Employee'] });
        filterOptionsObj.push({ id: 'equityHolderCompanyInfo.status', value: ['Active', 'Terminated'] });
        filterOptionsObj.push({ id: 'equityHolderCompanyInfo.title', value: this.mashValues(result.titles) });
        filterOptionsObj.push({ id: 'equityHolderCompanyInfo.department', value: this.mashValues(result.departments) });
        filterOptionsObj.push({ id: 'equityHolderCompanyInfo.branch', value: this.mashValues(result.branches) });
        filterOptionsObj.push({ id: 'equityHolderCompanyInfo.section', value: this.mashValues(result.sections) });
        filterOptionsObj.push({ id: 'equityHolderCompanyInfo.subsidiary', value: this.mashValues(result.subsidiaries) });
        filterOptionsObj.push({ id: 'equityHolderCompanyInfo.taxEntityCode', value: this.mashValues(result.taxEntities) });
        filterOptionsObj.push({ id: 'equityHolderCompanyInfo.experienceGroup', value: this.mashValues(result.experienceGroups) });
        filterOptionsObj.push({ id: 'equityHolderCompanyInfo.terminationType', value: this.mashValues(result.terminationTypes) });
        filterOptionsObj.push({ id: 'equityHolderCompanyInfo.isBlackoutInsider', value: ['Yes', 'No'] });
        filterOptionsObj.push({ id: 'equityHolderCompanyInfo.isSection16Insider', value: ['Yes', 'No'] });
        filterOptionsObj.push({ id: 'equityHolderCompanyInfo.isOfficer', value: ['Yes', 'No'] });
        filterOptionsObj.push({ id: 'equityHolderCompanyInfo.isNamedExecutive', value: ['Yes', 'No'] });
        filterOptionsObj.push({ id: 'equityHolderCompanyInfo.isOver10PercentOwner', value: ['Yes', 'No'] });
        filterOptionsObj.push({ id: 'equityHolderCompanyInfo.isDirector', value: ['Yes', 'No'] });
        defer.resolve(filterOptionsObj);
      });
      this.serverFilters = defer.promise;
    }

    mashValues(pptOption) {
      var retItems = [];
      var items = this.gatewaySvc.propToArray(pptOption as any);
      items.forEach((item) => {
        retItems.push(item.value);
      });
      return retItems;
    }
  
    private setScopeWatcher() {
      this.$scope.$watch(
        () => this.analyticsService.preselectedParticipants.rows,
        () => this.analyticsValidationSvc.updateIsValidPptsTab()
      )
    }
    //#endregion
  }

  (function () {
    angular.module('admin.analytics')
      .controller('AdminAnalyticsParticipantSelectionController', AdminAnalyticsParticipantSelectionController);
  })();
}
