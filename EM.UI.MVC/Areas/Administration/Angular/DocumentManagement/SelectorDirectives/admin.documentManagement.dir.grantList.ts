namespace admin.documentManagement.selectorDirectives {
    (function () {
        angular.module('admin.documentManagement.selectorDirectives').directive('grantSelectorList', () => {
            return {
                restrict: "E",
                scope: {
                    selectedRows: "=",
                    onAddSelected: "&"
                },
                templateUrl: "/em/Areas/Administration/Angular/DocumentManagement/SelectorDirectives/admin.documentManagement.dir.grantList.html",
                controller: [
                    "uiGridConstants",
                    "$q",
                    "gatewaySvc",
                    "$sessionStorage",
                    "$localStorage",
                    "$scope",
                    "admin.documentManagement.selectorDirectives.directiveGateway",
                    (uiGridConstants, $q, gatewaySvc, $sessionStorage, $localStorage, $scope, directiveGateway) =>
                    new GrantSelectorListDirective(uiGridConstants, $q, gatewaySvc, $sessionStorage, $localStorage, $scope, directiveGateway)],
                controllerAs: 'ctrl',
                bindToController: true
            };
        });

        interface IGrantSelectorListDirectiveScope extends ng.IScope {
            onAddSelected: () => void,
            selectedRows: [],
        }

        class GrantSelectorListDirective implements ng.IController {

            vm: {
                columnDefs: any[],
                awardTypes: string[],
                serverFilters: any,
                grantsLoaded: number,
                awardsLoaded: number,
                actionList: any,
                dataPager: any
            }

            actions: {
                getDataPager: () => void,
                dataTransformer: () => void,
                addSelectedGrants: () => void
                formatShareNumber: () => void
            }

            constructor(private uiGridConstants: any,
                private $q: ng.IQService,
                private gatewaySvc: any,
                private $sessionStorage: any,
                private $localStorage: any,
                private $scope: IGrantSelectorListDirectiveScope,
                private directiveGateway: IDirectiveGateway) {

                this.actions = {
                    getDataPager : this.getDataPager.bind(this),
                    dataTransformer : this.dataTransformer.bind(this),
                    addSelectedGrants: this.addSelectedGrants.bind(this),
                    formatShareNumber: this.formatShareNumber.bind(this)
                }

                this.vm = {
                    columnDefs: 
                        [
                            // visible
                            { field: 'equityHolder.displayName', displayName: 'NAME', visible: true },
                            { field: 'equityHolder.equityHolderCode', displayName: 'PARTICIPANT ID', visible: true },
                            { field: 'prefix', displayName: 'PREFIX', visible: false },
                            { field: 'awardNumber', displayName: 'GRANT NUMBER', visible: true },
                            { field: 'suffix', displayName: 'SUFFIX', visible: false },
                            { field: 'awardType', displayName: 'GRANT TYPE', visible: true, filter: { type: 'select' } },
                            { field: 'grantDate', displayName: 'GRANT DATE', visible: true, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', sort: { direction: uiGridConstants.DESC } },
                            { field: 'grantPrice', displayName: 'GRANT PRICE', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency' },
                            { field: 'grantStatus', displayName: 'GRANT STATUS', visible: true, filter: { type: 'select' } },
                            { field: 'sharesGranted', displayName: 'SHARES GRANTED', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.actions.formatShareNumber() },
                            { field: 'planName', displayName: 'PLAN', visible: true, type: 'text' },
                            { field: 'sharesVested', displayName: 'SHARES VESTED', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.actions.formatShareNumber() },
                            { field: 'exercisedShares', displayName: 'OPTIONS EXERCISED', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.actions.formatShareNumber() },
                            { field: 'sharesReleased', displayName: 'SHARES RELEASED', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.actions.formatShareNumber() },
                            { field: 'cancelledShares', displayName: 'OPTIONS / SHARES CANCELLED', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.actions.formatShareNumber() },
                            { field: 'unvestedShares', displayName: 'UNVESTED BALANCE', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.actions.formatShareNumber() }, // number of shares granted - sharebalance, 
                            { field: 'shareBalance', displayName: 'OUTSTANDING', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.actions.formatShareNumber() },
                            { field: 'exercisableShares', displayName: 'EXERCISABLE SHARES', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.actions.formatShareNumber() }, //Exercisable Shares Vested
                            // not visible at first
                            { field: 'employeeAwardAccountingMethod', displayName: 'ACCOUNTING METHOD', visible: false },
                            { field: 'accountingCreateDate', displayName: 'ACCOUNTING CREATE DATE', visible: false, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                            { field: 'retirementEligibilityDate', displayName: 'RETIREMENT ELIGIBILITY DATE', visible: false, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                            { field: 'systemEntryDate', displayName: 'SYSTEM ENTRY DATE', visible: false, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                            { field: 'grantActionSetup', displayName: 'GRANT ACTION SETUP', visible: false, filter: { type: 'select' } },
                            { field: 'grantActionStatus', displayName: 'GRANT ACTION STATUS', visible: false, filter: { type: 'select' } },
                            { field: 'grantPackageCode', displayName: 'GRANT PACKAGE CODE', visible: false, filter: { type: 'select' } },
                            { field: 'specialInstructions', displayName: 'SPECIAL INSTRUCTIONS', visible: false, filter: { type: 'select' } },
                            { field: 'expenseStartType', displayName: 'EXPENSE START TYPE', visible: false, filter: { type: 'select' } },
                            { field: 'vestingStartDate', displayName: 'VESTING START DATE', visible: false, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                            { field: 'awardSuspensionType', displayName: 'AWARD SUSPENSION TYPE', visible: false, filter: { type: 'select' } },
                            { field: 'suspenseEffectiveDate', displayName: 'SUSPENSE EFFECTIVE DATE', visible: false, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                            { field: 'suspenseReleaseDate', displayName: 'SUSPENSE RELEASE DATE', visible: false, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                            { field: 'expirationDate', displayName: 'EXPIRATION DATE', visible: false, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                            { field: 'cancelledShares', displayName: 'CANCELLED SHARES', visible: false, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.actions.formatShareNumber() },
                            { field: 'planProvisionOverride.allowEarlyExercise', displayName: 'ALLOW EARLY EXERCISE', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true },
                            { field: 'planProvisionOverride.requireExerciseApproval', displayName: 'REQUIRE EXERCISE APPROVAL', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true },
                            { field: 'marketPriceAtAward', displayName: 'MARKET PRICE AT GRANT', visible: false, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency' },
                            { field: 'releaseDateAfterDeferral', displayName: 'RELEASE DATE AFTER DEFERRAL', visible: false, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                            { field: 'releaseAtTermination', displayName: 'RELEASE AT TERMINATION', visible: false, filter: { type: 'select' } },
                            { field: 'opted83bElection', displayName: 'OPTED 83B ELECTION', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true },
                            { field: 'filingDate83b', displayName: '83B FILING DATE', visible: false, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                            { field: 'performanceTreatmentType', displayName: 'PERFORMANCE TYPE', visible: false, filter: { type: 'select' } },
                            { field: 'minimumPerformanceFactor', displayName: 'MIN PERF FACTOR', visible: false, type: 'number' },
                            { field: 'maximumPerformanceFactor', displayName: 'MAX PERF FACTOR', visible: false, type: 'number' },
                            { field: 'performanceSchedule', displayName: 'PERFORMANCE SCHEDULE', visible: false },
                            { field: 'targetSharesGranted', displayName: 'TARGET SHARES GRANTED', visible: false, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.actions.formatShareNumber() },
                            { field: 'incrementalShares', displayName: 'INCREMENTAL SHARES', visible: false, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.actions.formatShareNumber() },
                            { field: 'actualSharesEarned', displayName: 'ACTUAL SHARES EARNED', visible: false, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.actions.formatShareNumber() },
                            { field: 'sharesWithheldForTaxes', displayName: 'SHARES WITHHELD FOR TAXES', visible: false, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.actions.formatShareNumber() },
                            { field: 'finalPerformanceFactor', displayName: 'FINAL PERFORMANCE FACTOR', visible: false, type: 'number' }
                        ],
                     awardTypes : [
                        "ISO", "NQSO", "PNQ", "CSAR", "SSAR", "RSA", "RSU", "RSP", "CRSU", "PSSM", "PSSB", "PSUM", "PSUB",
                        "CPSUB", "CPSUM"
                    ],
                    serverFilters: null,
                    grantsLoaded: 0,
                    awardsLoaded: 0,
                    actionList: [
                        {
                            displayName: "Add Selected",
                            action: this.actions.addSelectedGrants,
                            disabled: false,
                            safeForReadOnly: false
                        }
                    ],
                    dataPager: null
                };

                var defer = $q.defer();
                var filterOptionsObj = [];
                filterOptionsObj.push({ id: 'opted83bElection', value: ['Yes', 'No'] });
                filterOptionsObj.push({ id: 'planProvisionOverride.allowEarlyExercise', value: ['Yes', 'No'] });
                filterOptionsObj.push({ id: 'planProvisionOverride.requireExerciseApproval', value: ['Yes', 'No'] });
                filterOptionsObj.push({
                    id: "awardType",
                    value: this.vm.awardTypes
                });

                filterOptionsObj.push({ id: "grantStatus", value: ["Active", "Inactive", "Pending", "Repriced"] });
                filterOptionsObj.push({ id: "awardSuspensionType", value: ["None", "Termination", "Other"] });
                filterOptionsObj.push({ id: "specialInstructions", value: ["None", "Bypass", "No Reporting", "Special Process"] });
                filterOptionsObj.push({
                    id: "grantActionSetup",
                    value: ["None", "Acknowledgement", "Acceptance Requested", "Acceptance Required"]
                });
                filterOptionsObj.push({
                    id: "grantActionStatus",
                    value: ["None", "Pending", "Acknowledged", "Accepted", "Declined"]
                });
                filterOptionsObj.push({
                    id: "expenseStartType",
                    value: ["Grant Date", "Vesting Start Date"]
                });
                filterOptionsObj.push({
                    id: "releaseAtTermination",
                    value: ["No", "Yes"]
                });
                filterOptionsObj.push({
                    id: "performanceTreatmentType",
                    value: ["Market", "Performance"]
                });
                defer.resolve(filterOptionsObj);
                this.vm.serverFilters = defer.promise;

                this.vm.dataPager = this.actions.getDataPager();
            }

            private addSelectedGrants() {
                //console.log("directive scope selected rows: ", this.$scope.selectedRows);
                this.$scope.onAddSelected();
            };

            private getDataPager() {
            return (pageSize, pageNum, asOfDate, filters, sort, loadAll) => {
                var deferredValue = this.$q.defer();

                if (angular.isUndefined(asOfDate)) {
                        asOfDate = new Date();
                }
                if (angular.isUndefined(filters)) {
                    filters = {}
                }
                if (angular.isUndefined(sort)) {
                    sort = {
                        sortColumn: "grantDate",
                        sortDescending: true
                    }
                }
                var equityHolderIds = this.$sessionStorage["participant_ids"];
                if (equityHolderIds && equityHolderIds.length > 0) {
                    filters["equityHolderId"] = equityHolderIds;
                }
                if (this.$sessionStorage["grant_ids"] && this.$sessionStorage["grant_ids"].length > 0) {
                    filters["id"] = this.$sessionStorage["grant_ids"];
                }

                // reset the loaded grants and awards count if we're on the first page... we can go back to first page if the sort changes.
                if (pageNum == 1) {
                    this.vm.grantsLoaded = this.vm.awardsLoaded = 0;
                }
                var grantDataPromise = this.directiveGateway.getAllGrantsList(pageSize, this.vm.grantsLoaded, this.vm.awardsLoaded, asOfDate, filters, sort, loadAll);
                grantDataPromise.then((result) => {
                    result.data.forEach((row) => {
                        if (["ISO", "NQSO", "PNQ", "CSAR", "SSAR"].indexOf(row.awardType) >= 0) {
                            this.vm.grantsLoaded += 1;
                        } else {
                            this.vm.awardsLoaded += 1;
                        }

                        // can't use the friendlyBoolFilter here because sometimes the columns are blank (which the filter equivalates to 'NO" but we need to show up blank)
                        if (typeof row.releaseAtTermination === "boolean" && row.releaseAtTermination) {
                            row.releaseAtTermination = "Yes";
                        } else if (typeof row.releaseAtTermination === "boolean" && !row.releaseAtTermination) {
                            row.releaseAtTermination = "No";
                        }
                    });
                    deferredValue.resolve(result);
                });

                return deferredValue.promise;
            }
            }

            private dataTransformer(origData) {
                var newData = [];
                origData.forEach(function (item) {
                    // modify data here
                    if (!item.grantPrice) {
                        item.grantPrice = item.marketPriceAtAward;
                    }
                    item.systemEntryDate = new Date(item.systemEntryDate);
                    newData.push(item);
                });
                return newData;
            }

            private formatShareNumber () {
                return 'formatNumberLocale:' + this.$localStorage.userProfileLocal.sharePrecision;
            }

        }
    })();
}