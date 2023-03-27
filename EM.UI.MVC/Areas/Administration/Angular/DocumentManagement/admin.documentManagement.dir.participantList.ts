namespace admin.documentManagement {
    (function () {
        angular.module('admin.documentManagement').directive('particpantSelectorList', [() => {
            var ddo: ng.IDirective = {
                restrict: "E",
                scope: {
                    selectedRows: "=",
                    onAddSelected: "&",
                    rowselectionlimit: "=?",
                    excludedIds: "=?"
                },
                templateUrl: "/em/Areas/Administration/Angular/DocumentManagement/admin.documentManagement.dir.participantList.html",
                controller: [
                    "$scope",
                    "$state",
                    "docMgmtSvc",
                    "uiGridConstants",
                    "$q",
                    "gatewaySvc",
                    ParticipantSelectorListDirective
                ]
            };
            return ddo;
        }]);

        interface IParticipantSelectorListDirectiveScope extends ng.IScope {
            getParticipantsDataPager: () => void,
            participantDataPager: any;
            participantActionList: any;
            participantColumnDefs: any;
            dataTransformer: any;
            addSelectedEquityholders: () => void,
            onAddSelected: () => void,
            selectedRows: [],
            mashValues: (pptOption) => void,
            serverFilters: any,
            rowselectionlimit: number,
            excludedIds: Array<number>,
        }

        class ParticipantSelectorListDirective implements ng.IController {

            constructor(
                private $scope: IParticipantSelectorListDirectiveScope,
                $state: any,
                private docMgmtSvc: DocumentManagementService,
                private uiGridConstants: any,
                private $q: ng.IQService,
                private gatewaySvc: any
            ) {

                this.$scope.participantColumnDefs = [
                    { field: 'displayName', displayName: 'NAME', visible: true, minWidth: 200, sort: { direction: uiGridConstants.ASC } },
                    { field: 'equityHolderCode', displayName: 'PARTICIPANT ID', visible: true },
                    { field: 'dateOfBirth', displayName: 'DATE OF BIRTH', cellFilter: 'datetimeformat', type: 'date', filterCellFiltered: true, visible: false, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                    { field: 'retirementEligibilityDate', displayName: 'RETIREMENT ELIGIBILITY DATE', cellFilter: 'datetimeformat', type: 'date', filterCellFiltered: true, visible: false, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                    { field: 'equityHolderCompanyInfo.relationship', displayName: 'RELATIONSHIP', visible: true, filter: { type: 'select' } },
                    { field: 'equityHolderCompanyInfo.status', displayName: 'STATUS', visible: true, filter: { type: 'select' } },
                    { field: 'equityHolderCompanyInfo.department', displayName: 'DEPARTMENT', visible: false, filter: { type: 'select' } },
                    { field: 'equityHolderCompanyInfo.hireDate', displayName: 'HIRE DATE', cellFilter: 'datetimeformat', type: 'date', filterCellFiltered: true, visible: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                    { field: 'equityHolderCompanyInfo.terminationDate', displayName: 'TERMINATION DATE', cellFilter: 'datetimeformat', type: 'date', filterCellFiltered: true, visible: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                    { field: 'equityHolderCompanyInfo.isSection16Insider', displayName: 'SECTION 16 INSIDER', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true },
                    { field: 'firstName', displayName: 'FIRST NAME', visible: false },
                    { field: 'middleName', displayName: 'MIDDLE NAME', visible: false },
                    { field: 'lastName', displayName: 'LAST NAME', visible: false },
                    { field: 'ownerName', displayName: 'OWNER NAME', visible: false },
                    { field: 'nickName', displayName: 'NICK NAME', visible: false },
                    { field: 'emailAddress', displayName: 'EMAIL ADDRESS', visible: false },
                    { field: 'referenceField', displayName: 'REFERENCE FIELD', visible: false },
                    { field: 'transferAgentAccountNumber', displayName: 'TRANSFER AGENT ACCOUNT NUMBER', visible: false },
                    { field: 'comments', displayName: 'COMMENTS', visible: false },
                    { field: 'equityHolderInfo.securityHolderGroup', displayName: 'SECURITY HOLDER GROUP', visible: false },
                    { field: 'equityHolderInfo.securityHolderCategory', displayName: 'SECURITY HOLDER CATEGORY', visible: false, filter: { type: 'select' } },
                    { field: 'equityHolderInfo.annualSalary', displayName: 'ANNUAL SALARY', type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency', visible: false },
                    { field: 'equityHolderInfo.compensationSource', displayName: 'COMPENSATION SOURCE', visible: false, filter: { type: 'select' } },
                    { field: 'equityHolderInfo.citizenship', displayName: 'CITIZENSHIP', visible: false, filter: { type: 'select' } },
                    { field: 'equityHolderInfo.exerciseTaxTreatment', displayName: 'EXERCISE TAX TREATMENT', visible: false, filter: { type: 'select' } },
                    { field: 'equityHolderInfo.expatriateTaxStatus', displayName: 'EXPATRIATE TAX STATUS', visible: false, filter: { type: 'select' } },
                    { field: 'equityHolderInfo.homeCountry', displayName: 'HOME COUNTRY', visible: false, filter: { type: 'select' } },
                    { field: 'equityHolderInfo.hostCountry', displayName: 'HOST COUNTRY', visible: false, filter: { type: 'select' } },
                    { field: 'equityHolderCompanyInfo.title', displayName: 'TITLE', visible: false, filter: { type: 'select' } },
                    { field: 'equityHolderCompanyInfo.branch', displayName: 'BRANCH', visible: false, filter: { type: 'select' } },
                    { field: 'equityHolderCompanyInfo.section', displayName: 'SECTION', visible: false, filter: { type: 'select' } },
                    { field: 'equityHolderCompanyInfo.subsidiary', displayName: 'SUBSIDIARY', visible: false, filter: { type: 'select' } },
                    { field: 'equityHolderCompanyInfo.taxEntityID', displayName: 'TAX ENTITY CODE', visible: false },
                    { field: 'equityHolderCompanyInfo.experienceGroup', displayName: 'EXPERIENCE GROUP', visible: false, filter: { type: 'select' } },
                    { field: 'equityHolderCompanyInfo.terminationType', displayName: 'TERMINATION TYPE', visible: false, filter: { type: 'select' } },
                    { field: 'equityHolderCompanyInfo.isBlackoutInsider', displayName: 'BLACKOUT INSIDER', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true },
                    { field: 'equityHolderCompanyInfo.isOfficer', displayName: 'OFFICER', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true },
                    { field: 'equityHolderCompanyInfo.isNamedExecutive', displayName: 'NAMED EXECUTIVE', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true },
                    { field: 'equityHolderCompanyInfo.isOver10PercentOwner', displayName: 'OVER 10% OWNER', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true },
                    { field: 'equityHolderCompanyInfo.isDirector', displayName: 'DIRECTOR', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true },
                    { field: 'equityHolderCompanyInfo.suspendAwardVestUponTerm', displayName: 'SUSPEND VESTING ON TERM', visible: false, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true, filter: { type: 'select' } },
                    { field: 'equityHolderCompanyInfo.ownershipPercent', displayName: 'OWNERSHIP PERCENT', type: 'number', visible: false },
                    { field: "payrollSiteId", displayName: "PAYROLL SITE ID", visible: false }
                ];


                var defer = $q.defer();
                var pptOptionsPromise = this.docMgmtSvc.getPptOptions();
                pptOptionsPromise.then((result) => {
                    var filterOptionsObj = [];
                    filterOptionsObj.push({ id: 'equityHolderInfo.securityHolderCategory', value: $scope.mashValues(result.securityHolderCategories) });
                    filterOptionsObj.push({ id: 'equityHolderInfo.compensationSource', value: $scope.mashValues(result.compensationSources) });
                    filterOptionsObj.push({ id: 'equityHolderInfo.exerciseTaxTreatment', value: $scope.mashValues(result.exerciseTaxTreatments) });
                    filterOptionsObj.push({ id: 'equityHolderInfo.expatriateTaxStatus', value: $scope.mashValues(result.expatriateTaxStatuses) });
                    filterOptionsObj.push({ id: 'equityHolderInfo.homeCountry', value: $scope.mashValues(result.homeCountries) });
                    filterOptionsObj.push({ id: 'equityHolderInfo.hostCountry', value: $scope.mashValues(result.hostCountries) });
                    filterOptionsObj.push({ id: 'equityHolderCompanyInfo.relationship', value: ['Employee', 'Non-Employee'] });
                    filterOptionsObj.push({ id: 'equityHolderCompanyInfo.status', value: ['Active', 'Terminated'] });
                    filterOptionsObj.push({ id: 'equityHolderCompanyInfo.title', value: $scope.mashValues(result.titles) });
                    filterOptionsObj.push({ id: 'equityHolderCompanyInfo.department', value: $scope.mashValues(result.departments) });
                    filterOptionsObj.push({ id: 'equityHolderCompanyInfo.branch', value: $scope.mashValues(result.branches) });
                    filterOptionsObj.push({ id: 'equityHolderCompanyInfo.section', value: $scope.mashValues(result.sections) });
                    filterOptionsObj.push({ id: 'equityHolderCompanyInfo.subsidiary', value: $scope.mashValues(result.subsidiaries) });
                    filterOptionsObj.push({ id: 'equityHolderCompanyInfo.taxEntityCode', value: $scope.mashValues(result.taxEntities) });
                    filterOptionsObj.push({ id: 'equityHolderCompanyInfo.experienceGroup', value: $scope.mashValues(result.experienceGroups) });
                    filterOptionsObj.push({ id: 'equityHolderCompanyInfo.terminationType', value: $scope.mashValues(result.terminationTypes) });
                    filterOptionsObj.push({ id: 'equityHolderCompanyInfo.isBlackoutInsider', value: ['Yes', 'No'] });
                    filterOptionsObj.push({ id: 'equityHolderCompanyInfo.isSection16Insider', value: ['Yes', 'No'] });
                    filterOptionsObj.push({ id: 'equityHolderCompanyInfo.isOfficer', value: ['Yes', 'No'] });
                    filterOptionsObj.push({ id: 'equityHolderCompanyInfo.isNamedExecutive', value: ['Yes', 'No'] });
                    filterOptionsObj.push({ id: 'equityHolderCompanyInfo.isOver10PercentOwner', value: ['Yes', 'No'] });
                    filterOptionsObj.push({ id: 'equityHolderCompanyInfo.isDirector', value: ['Yes', 'No'] });
                    filterOptionsObj.push({ id: 'equityHolderInfo.citizenship', value: $scope.mashValues(result.citizenship) });

                    defer.resolve(filterOptionsObj);
                });
                $scope.serverFilters = defer.promise;


                this.$scope.getParticipantsDataPager = this.getParticipantsDataPager.bind(this);
                this.$scope.dataTransformer = this.dataTransformer.bind(this);
                this.$scope.addSelectedEquityholders = this.addSelectedEquityholders.bind(this);
                this.$scope.mashValues = this.mashValues.bind(this);

                this.$scope.participantDataPager = this.$scope.getParticipantsDataPager();

                this.$scope.participantActionList = [
                    {
                        displayName: "Add Selected",
                        action: this.$scope.addSelectedEquityholders,
                        disabled: () => !this.$scope.selectedRows?.length || this.$scope.rowselectionlimit == null ? false : this.$scope.selectedRows?.length > this.$scope.rowselectionlimit,
                        safeForReadOnly: false
                    }
                ];
            }

            private mashValues(pptOption) {
                var retItems = [];
                var items = this.gatewaySvc.propToArray(pptOption);
                items.forEach((item) => {
                    retItems.push(item.value);
                });
                return retItems;
            }

            private getParticipantsDataPager() {
                return (pageSize, pageNum, theDate, filters) => {
                    if (angular.isUndefined(theDate)) {
                        theDate = new Date();
                    }
                    var promise = this.docMgmtSvc.searchParticipants(pageSize, pageNum, theDate, filters);

                    return promise;
                }
            }

            private addSelectedEquityholders() {
                this.$scope.onAddSelected();
            };

            // transforms the list page data after it has been received by the list page directive
            private dataTransformer(origData) {
                var newData = [];
                origData.forEach(item => {
                    // modify data here
                    if (this.$scope.excludedIds?.indexOf(item.id) >= 0) {
                        item.isCheckboxRemoved = true;
                    }
                    newData.push(item);
                });
                return newData;
            }

            private setCallingDataPagerFn(directiveFn) {
                let callingDataPagerDirFn = null;
                callingDataPagerDirFn = directiveFn;
            }
        }
    })();
}