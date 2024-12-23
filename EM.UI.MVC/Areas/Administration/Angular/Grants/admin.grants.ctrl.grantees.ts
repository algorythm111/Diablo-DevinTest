(() => {
    class AdminGrantsGranteesController implements ng.IController {
        static readonly $inject = ["grantService", "$scope", "grantValidationService", "uiAlertsService", "$q", "gatewaySvc", "grantGateway", "$sessionStorage", "$timeout", "$state"];
        
        public grantService: GrantService;
        public gatewaySvc: any;
        public grantGateway: GrantGateway;
        public valService: any;
        public pageName: string;
        public spinner: { active: boolean };
        public storage: any;
        public isLoaded: boolean;
        public columnDefs: any[];
        public dataPager: any;
        public serverFilters: any;
        public asOfDate: any;
    
        constructor(
            grantService: GrantService, 
            gatewaySvc, 
            grantGateway: GrantGateway, 
            private readonly $scope, 
            private readonly grantValidationService, 
            private readonly uiAlertsService, 
            private readonly $q, 
            private readonly $sessionStorage, 
            private readonly $timeout, 
            private readonly $state
        ) {
            this.grantService = grantService;
            this.gatewaySvc = gatewaySvc;
            this.grantGateway = grantGateway;
            this.valService = grantValidationService;
    
            this.pageName = "Participants Selection";
            this.spinner = { active: false };
            this.storage = $sessionStorage;
            this.isLoaded = true;
    
            // column definitions to be passed into the list page directive
            this.columnDefs = [
                 // visible columns
                { field: 'displayName', displayName: 'NAME', visible: true, minWidth: 200, name: 'NAME', maskColumns: 'f_FIRST NAME|f_LAST NAME' },
                { field: 'equityHolderCode', displayName: 'PARTICIPANT ID', visible: true, name: 'equityHolderCode', maskColumns: 'f_PARTICIPANT ID' },
                { field: 'equityHolderCompanyInfo.relationship', displayName: 'RELATIONSHIP', visible: true, filter: { type: 'select' }, name: 'equityHolderCompanyInfo.relationship', maskColumns: 'f_RELATIONSHIP' },
                { field: 'equityHolderCompanyInfo.status', displayName: 'STATUS', visible: true, filter: { type: 'select' }, name: 'equityHolderCompanyInfo.status', maskColumns: 'f_STATUS' },
                { field: 'equityHolderCompanyInfo.department', displayName: 'DEPARTMENT', visible: true, filter: { type: 'select' }, name: 'equityHolderCompanyInfo.department', maskColumns: 'g_Employment' },
                { field: 'equityHolderCompanyInfo.hireDate', displayName: 'HIRE DATE', cellFilter: 'date:"MM/dd/yyyy"', type: 'date', filterCellFiltered: true, visible: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', name: 'equityHolderCompanyInfo.hireDate' },
                { field: 'equityHolderCompanyInfo.branch', displayName: 'BRANCH', visible: true, filter: { type: 'select' }, name: 'equityHolderCompanyInfo.branch', maskColumns: 'g_Employment' },
                { field: 'equityHolderCompanyInfo.section', displayName: 'SECTION', visible: true, filter: { type: 'select' }, name: 'equityHolderCompanyInfo.section', maskColumns: 'g_Employment' },
                { field: 'equityHolderCompanyInfo.experienceGroup', displayName: 'EXPERIENCE GROUP', visible: true, filter: { type: 'select' }, name: 'equityHolderCompanyInfo.experienceGroup', maskColumns: 'g_Employment' },
                // hidden first columns
                { field: 'firstName', displayName: 'FIRST NAME', visible: false, name: 'firstName', maskColumns: 'f_FIRST NAME' },
                { field: 'middleName', displayName: 'MIDDLE NAME', visible: false, name: 'middleName', maskColumns: 'f_MIDDLE NAME' },
                { field: 'lastName', displayName: 'LAST NAME', visible: false, name: 'lastName', maskColumns: 'f_LAST NAME' },
                { field: 'ownerName', displayName: 'OWNER NAME', visible: false, name: 'ownerName', maskColumns: 'f_OWNER NAME' },
                { field: 'nickName', displayName: 'NICK NAME', visible: false, name: 'nickName', maskColumns: 'f_NICKNAME' },
                { field: 'emailAddress', displayName: 'EMAIL ADDRESS', visible: false, name: 'emailAddress', maskColumns: 'g_Contact' },
                { field: 'referenceField', displayName: 'REFERENCE FIELD', visible: false, name: 'referenceField', maskColumns: 'f_REFERENCE FIELD' },
                { field: 'dateOfBirth', displayName: 'DATE OF BIRTH', cellFilter: 'date:"MM/dd/yyyy"', type: 'date', filterCellFiltered: true, visible: false, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', name: 'dateOfBirth', maskColumns: 'f_BIRTH DATE' },
                { field: 'retirementEligibilityDate', displayName: 'RETIREMENT ELIGIBILITY DATE', cellFilter: 'date:"MM/dd/yyyy"', type: 'date', filterCellFiltered: true, visible: false, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', name: 'retirementEligibilityDate', maskColumns: 'f_RETIREMENT ELIGIBILITY DATE' },
                { field: 'transferAgentAccountNumber', displayName: 'TRANSFER AGENT ACCOUNT NUMBER', visible: false, name: 'transferAgentAccountNumber', maskColumns: 'f_TRANSFER AGENT ACCOUNT #' },
                { field: 'comments', displayName: 'COMMENTS', visible: false, name: 'comments', maskColumns: 'f_COMMENTS' },
                { field: 'equityHolderInfo.securityHolderGroup', displayName: 'SECURITY HOLDER GROUP', visible: false, name: 'equityHolderInfo.securityHolderGroup', maskColumns: 'f_SECURITY OWNER GROUP' },
                { field: 'equityHolderInfo.securityHolderCategory', displayName: 'SECURITY HOLDER CATEGORY', visible: false, name: 'equityHolderInfo.securityHolderCategory', maskColumns: 'f_SECURITY OWNER CATEGORY' },
                { field: 'equityHolderInfo.annualSalary', displayName: 'ANNUAL SALARY', type: 'number', visible: false, name: 'equityHolderInfo.annualSalary', maskColumns: 'f_ANNUAL SALARY' },
                { field: 'equityHolderInfo.compensationSource', displayName: 'COMPENSATION SOURCE', visible: false, name: 'equityHolderInfo.compensationSource', maskColumns: 'f_COMPENSATION SOURCE' },
                { field: 'equityHolderInfo.citizenship', displayName: 'CITIZENSHIP', visible: false, name: 'equityHolderInfo.citizenship', maskColumns: 'f_CITIZENSHIP' },
                { field: 'equityHolderInfo.exerciseTaxTreatment', displayName: 'EXERCISE TAX TREATMENT', visible: false, name: 'equityHolderInfo.exerciseTaxTreatment', maskColumns: 'f_EXERCISE TAX TREATMENT' },
                { field: 'equityHolderInfo.expatriateTaxStatus', displayName: 'EXPATRIATE TAX STATUS', visible: false, name: 'equityHolderInfo.expatriateTaxStatus', maskColumns: 'f_EXPATRIATE TAX STATUS' },
                { field: 'equityHolderInfo.homeCountry', displayName: 'HOME COUNTRY', visible: false, name: 'equityHolderInfo.homeCountry', maskColumns: 'f_HOME COUNTRY' },
                { field: 'equityHolderInfo.hostCountry', displayName: 'HOST COUNTRY', visible: false, name: 'equityHolderInfo.hostCountry', maskColumns: 'f_HOST COUNTRY' },
                { field: 'equityHolderCompanyInfo.title', displayName: 'TITLE', visible: false, name: 'equityHolderCompanyInfo.title', maskColumns: 'g_Employment' },
                { field: 'equityHolderCompanyInfo.subsidiary', displayName: 'SUBSIDIARY', visible: false, filter: { type: 'select' }, name: 'equityHolderCompanyInfo.subsidiary', maskColumns: 'g_Employment' },
                { field: 'equityHolderCompanyInfo.taxEntityCode', displayName: 'TAX ENTITY CODE', visible: false, name: 'equityHolderCompanyInfo.taxEntityCode', maskColumns: 'g_Employment' },
                { field: 'equityHolderCompanyInfo.terminationDate', displayName: 'TERMINATION DATE', cellFilter: 'date:"MM/dd/yyyy"', type: 'date', filterCellFiltered: true, visible: false, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', name: 'equityHolderCompanyInfo.terminationDate' },
                { field: 'equityHolderCompanyInfo.terminationType', displayName: 'TERMINATION TYPE', visible: false, filter: { type: 'select' }, name: 'equityHolderCompanyInfo.terminationType', maskColumns: 'g_Employment' },
                { field: 'equityHolderCompanyInfo.isBlackoutInsider', displayName: 'BLACKOUT INSIDER', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true, name: 'equityHolderCompanyInfo.isBlackoutInsider', maskColumns: 'g_Employment' },
                { field: 'equityHolderCompanyInfo.isSection16Insider', displayName: 'SECTION 16 INSIDER', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true, name: 'equityHolderCompanyInfo.isSection16Insider', maskColumns: 'g_Employment' },
                { field: 'equityHolderCompanyInfo.isOfficer', displayName: 'OFFICER', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true, name: 'equityHolderCompanyInfo.isOfficer', maskColumns: 'g_Employment' },
                { field: 'equityHolderCompanyInfo.isNamedExecutive', displayName: 'NAMED EXECUTIVE', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true, name: 'equityHolderCompanyInfo.isNamedExecutive', maskColumns: 'g_Employment' },
                { field: 'equityHolderCompanyInfo.isOver10PercentOwner', displayName: 'OVER 10% OWNER', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true, name: 'equityHolderCompanyInfo.isOver10PercentOwner', maskColumns: 'g_Employment' },
                { field: 'equityHolderCompanyInfo.isDirector', displayName: 'DIRECTOR', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true, name: 'equityHolderCompanyInfo.isDirector', maskColumns: 'g_Employment' },
                { field: 'equityHolderCompanyInfo.suspendAwardVestUponTerm', displayName: 'SUSPEND VESTING ON TERM', visible: false, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true, filter: { type: 'select' }, name: 'equityHolderCompanyInfo.suspendAwardVestUponTerm', maskColumns: 'g_Employment' },
                { field: 'equityHolderCompanyInfo.ownershipPercent', displayName: 'OWNERSHIP PERCENT', type: 'number', visible: false, name: 'equityHolderCompanyInfo.ownershipPercent', maskColumns: 'g_Employment' }
            ];
    
            this.dataPager = this.getDataPager();
            this.serverFilters = this.initializeServerFilters();
    
            $scope.$watch(() => this.grantService.preselectedGrantees.rows, (newSelected) => {
                if (newSelected.length > 0) {
                    this.valService.validationContext.isValidGranteesTab = true;
                    this.grantService.isGranteeListTouched = true;
                } else if (this.grantService.isGranteeListTouched) {
                    this.valService.validationContext.isValidGranteesTab = false;
                }
            });
    
            window.onbeforeunload = this.clearStorage.bind(this);
            $scope.$on("filtersChanged", () => {
                this.isLoaded = false;
                this.dataPager = this.getDataPager();
                $timeout(() => {
                    this.isLoaded = true;
                });
            });
        }
    
        nextStep() {
            this.$state.go("Details");
        }
    
        getDataPager() {
            return (pageSize, pageNum, theDate, filters, sort) => {
                if (angular.isUndefined(theDate)) {
                    theDate = angular.isUndefined(this.asOfDate) ? new Date() : this.asOfDate;
                }
                if (!filters) {
                    filters = {};
                }
                filters['status'] = ['A'];
    
                const equityHolderIds = this.storage["participant_ids"];
                if (equityHolderIds && equityHolderIds.length > 0) {
                    filters["id"] = equityHolderIds;
                }
                return this.grantService.getParticipantList(pageSize, pageNum, theDate, filters, sort);
            };
        }
    
         // transforms the list page data after it has been received by the list page directive
        dataTransformer(origData) {
            const newData = [];
            const equityHolderIds = this.storage["participant_ids"];
            origData.forEach((item) => {
                // modify data here
                newData.push(item);
                if (equityHolderIds) {
                    this.$timeout(() => {
                        equityHolderIds.forEach((equityHolderId) => {
                            if (item.id === equityHolderId) {
                                this.grantService.preselectedGrantees.rows.push(item);
                            }
                        });
                    });
                }
            });
            return newData;
        }
    
        initializeServerFilters() {
            const defer = this.$q.defer();
            const pptOptionsPromise = this.grantGateway.getPPTOptions();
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
            return defer.promise;
        }
    
        mashValues(pptOption) {
            const retItems = [];
            const items = this.gatewaySvc.propToArray(pptOption);
            items.forEach((item) => {
                retItems.push(item.value);
            });
            return retItems;
        }
    
        clearStorage() {
            this.$sessionStorage["participant_ids"] = null;
            this.$sessionStorage.$apply();
        }
    }
    
    angular.module('admin.grants').controller('adminGrantsGranteesController', AdminGrantsGranteesController);
})();