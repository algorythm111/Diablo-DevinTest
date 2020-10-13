namespace admin.analytics {

  class AdminAnalyticsParticipantSelectionController {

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

    get storage() {
      return this.$sessionStorage;
    }

    get dataPager() {
      return this.getDataPager();
    }

    get dataTransformer() {
      return data => this.transformData(data)
    }

    get analyticsService() {
      return this.analyticsSvc;
    }

    // Injection notation needed for proper minification
    public static $inject: string[] = [
      '$localStorage',
      '$sessionStorage',
      '$scope',
      '$state',
      '$stateParams',
      '$uibModal',
      '$window',
      'analyticsSvc',
      'uiAlertsService',
      'validationService',
      '$timeout',
    ];

    constructor(
      private $localStorage: LocalStorageService,
      private $sessionStorage: WindowSessionStorage,
      private $scope: ng.IScope,
      private $state: ng.ui.IState,
      private $stateParams: ng.ui.IStateService,
      private $uibModal: ng.ui.bootstrap.IModalService,
      private $window: ng.IWindowService,
      private analyticsSvc: AdminAnalyticsService,
      private uiAlertsService: IUiAlertsService,
      private validationService: ValidationService,
      private $timeout: ng.ITimeoutService,
    ) {
      analyticsSvc.isInitialized.initialized = true;
      uiAlertsService.clearAlerts();
      window.onbeforeprint = () => this.clearStorage();

    }

    getDataPager() {
      return (pageSize, pageNum, theDate, filters, sort) => {
        if (angular.isUndefined(theDate)) {
          if (angular.isUndefined(this.asOfDate)) {
            theDate = new Date();
          } else {
            theDate = this.asOfDate;
          }
        }
        if (!filters) {
          filters = {};
        }
        filters['status'] = ['A'];

        var equityHolderIds = this.storage['participant_ids'];
        if (equityHolderIds && equityHolderIds.length > 0) {
          filters['id'] = equityHolderIds;
        }
        var promise = this.analyticsSvc.getParticipants(pageSize, pageNum, theDate, filters);

        return promise;
      };
    }

    transformData(origData) {
      const newData = [];
      const equityHolderIds = this.storage['participant_ids'];
      origData.forEach((item) => {
        // modify data here
        newData.push(item);
        if (equityHolderIds) {
          this.$timeout(() => {
            equityHolderIds.forEach((equityHolderId) => {
              if (item.id === equityHolderId) {
                this.analyticsSvc.preselectedParticipants.rows.push(item);
              }
            });

          });
        }
      });

      return newData;
    }

    clearStorage() {
      this.$sessionStorage['participant_ids'] = null;
      // this.$sessionStorage.$apply();
    }
  }

  (function () {
    angular.module('admin.analytics')
      .controller('AdminAnalyticsParticipantSelectionController', AdminAnalyticsParticipantSelectionController);
  })();
}
