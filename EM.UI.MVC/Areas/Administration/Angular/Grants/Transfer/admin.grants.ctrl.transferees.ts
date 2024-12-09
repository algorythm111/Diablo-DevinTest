namespace admin.grants {
    class AdminGrantTransfereeController {
        static readonly $inject = [
            "transferService", "$scope", "grantValidationService", "uiAlertsService", "$q", "gatewaySvc", "grantGateway", "$sessionStorage", "$timeout", "$state"
        ];

        public pageName: string = "Participants Selection";
        public spinner: { active: boolean } = { active: false };
        public isLoaded: boolean = true;
        public dataPager: (pageSize: number, pageNum: number, theDate?: Date, filters?: any, sort?: any) => Promise<any>;
        public serverFilters: Promise<any>;
        public asOfDate?: Date;
        private dataTransformer: (origData: any[]) => any;

        constructor(
            private transferService: TransferService,
            private $scope: angular.IScope,
            private grantValidationService: any,
            private uiAlertsService: any,
            private $q: angular.IQService,
            private gatewaySvc: any,
            private grantGateway: GrantGateway,
            private $sessionStorage: Storage,
            private $timeout: angular.ITimeoutService,
            private $state: angular.ui.IStateService
        ) {
            this.dataPager = this.createDataPager();
            this.dataTransformer = this.createDataTransformer();

            this.initializeServerFilters();
            this.setupWatchers();
            this.setupWindowEvents();
            this.setupScopeEvents();
        }

        columnDefs = [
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

        createDataPager() {
            return (pageSize: number, pageNum: number, theDate?: Date, filters?: any, sort?: any): Promise<any> => {
                if (theDate === undefined) {
                    theDate = this.asOfDate === undefined ? new Date() : this.asOfDate;
                }
                filters = filters || {};
                filters['status'] = ['A'];

                const equityHolderIds = this.$sessionStorage["participant_ids"];
                if (equityHolderIds && equityHolderIds.length > 0) {
                    filters["id"] = equityHolderIds;
                }

                // Ensure that transferService.getParticipantList returns a native Promise
                return this.transferService.getParticipantList(pageSize, pageNum, theDate, filters, sort) as Promise<any>;
            };
        }

        createDataTransformer() {
            return (origData: any[]): any[] => {
                const transferorDetails = this.$sessionStorage["transferor_details"];
                const transfereeCode = transferorDetails.participantId;
                const equityHolderIds = this.$sessionStorage["participant_ids"];

                const newData = origData.filter(item => item.equityHolderCode !== transfereeCode);

                newData.forEach(item => {
                    this.processItem(item, equityHolderIds);
                });

                return newData;
            };
        }

        processItem(item: any, equityHolderIds: any[]) {
            if (!equityHolderIds) return;

            this.$timeout(() => {
                equityHolderIds.forEach(equityHolderId => {
                    if (item.id === equityHolderId) {
                        this.transferService.preselectedTransferees.rows.push(item);
                    }
                });
            });
        }

        initializeServerFilters() {
            const defer = this.$q.defer();
            const pptOptionsPromise = this.grantGateway.getPPTOptions();

            pptOptionsPromise.then((result) => {
                const filterOptionsObj = [
                    { id: 'equityHolderInfo.securityHolderCategory', value: this.mashValues(result.securityHolderCategories) },
                    { id: 'equityHolderInfo.compensationSource', value: this.mashValues(result.compensationSources) },
                    { id: 'equityHolderInfo.exerciseTaxTreatment', value: this.mashValues(result.exerciseTaxTreatments) },
                    { id: 'equityHolderInfo.expatriateTaxStatus', value: this.mashValues(result.expatriateTaxStatuses) },
                    { id: 'equityHolderInfo.homeCountry', value: this.mashValues(result.homeCountries) },
                    { id: 'equityHolderInfo.hostCountry', value: this.mashValues(result.hostCountries) },
                    { id: 'equityHolderCompanyInfo.relationship', value: ['Employee', 'Non-Employee'] },
                    { id: 'equityHolderCompanyInfo.status', value: ['Active', 'Terminated'] },
                    { id: 'equityHolderCompanyInfo.title', value: this.mashValues(result.titles) },
                    { id: 'equityHolderCompanyInfo.department', value: this.mashValues(result.departments) },
                    { id: 'equityHolderCompanyInfo.branch', value: this.mashValues(result.branches) },
                    { id: 'equityHolderCompanyInfo.section', value: this.mashValues(result.sections) },
                    { id: 'equityHolderCompanyInfo.subsidiary', value: this.mashValues(result.subsidiaries) },
                    { id: 'equityHolderCompanyInfo.taxEntityCode', value: this.mashValues(result.taxEntities) },
                    { id: 'equityHolderCompanyInfo.experienceGroup', value: this.mashValues(result.experienceGroups) },
                    { id: 'equityHolderCompanyInfo.terminationType', value: this.mashValues(result.terminationTypes) },
                    { id: 'equityHolderCompanyInfo.isBlackoutInsider', value: ['Yes', 'No'] },
                    { id: 'equityHolderCompanyInfo.isSection16Insider', value: ['Yes', 'No'] },
                    { id: 'equityHolderCompanyInfo.isOfficer', value: ['Yes', 'No'] },
                    { id: 'equityHolderCompanyInfo.isNamedExecutive', value: ['Yes', 'No'] },
                    { id: 'equityHolderCompanyInfo.isOver10PercentOwner', value: ['Yes', 'No'] },
                    { id: 'equityHolderCompanyInfo.isDirector', value: ['Yes', 'No'] },
                    { id: 'equityHolderCompanyInfo.suspendAwardVestUponTerm', value: ['Yes', 'No'] },
                    { id: 'equityHolderCompanyInfo.ownershipPercent', value: this.mashValues(result.ownershipPercents) }
                ];

                defer.resolve(filterOptionsObj);
            });

            // Convert to native Promise
            this.serverFilters = defer.promise as Promise<any>;
        }

        mashValues(pptOption: any) {
            return this.gatewaySvc.propToArray(pptOption).map(item => item.value);
        }

        setupWatchers() {
            this.$scope.$watch(() => this.transferService.preselectedTransferees.rows, (newSelected) => {
                if (newSelected.length > 0) {
                    this.grantValidationService.validationContext.isValidGranteesTab = true;
                    this.transferService.isGranteeListTouched = true;
                } else if (this.transferService.isGranteeListTouched) {
                    this.grantValidationService.validationContext.isValidGranteesTab = false;
                }
            });
        }

        setupWindowEvents() {
            window.onbeforeunload = () => this.clearStorage();
        }

        clearStorage() {
            this.$sessionStorage["participant_ids"] = null;
            this.$sessionStorage.$apply();
        }

        setupScopeEvents() {
            this.$scope.$on("filtersChanged", () => {
                this.isLoaded = false;
                this.dataPager = this.createDataPager();
                this.$timeout(() => this.isLoaded = true);
            });
        }
    }

    angular.module('admin.grants')
        .controller('adminGrantTransfereeController', AdminGrantTransfereeController);
}
