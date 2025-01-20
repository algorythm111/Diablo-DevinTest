namespace settings.bulkAccountingUpdate {
    class BulkAccountingUpdateListController {

        public static readonly $inject = [
            "$q",
            "bulkAccountingService",
            "$sessionStorage",
            "$localStorage",
            "$scope",
            "$timeout",
            "uiGridConstants"
        ];

        private pageSource: string;
        private dataPager: Function;
        private dataAsOfDate: Date;
        private pageName: string;
        private spinnerStatus: { active: boolean };
        private refreshAfterDelDirFn: Function | null;
        private callingDataPagerDirFn: Function | null;
        private storage: any;
        private justAddedGrantIdsToStorage: boolean;
        private justAddedEquityHolderIdsToStorage: boolean;
        private grantsLoaded: number;
        private awardsLoaded: number;
        private showPIU: boolean;
        private readonlyMenu: boolean;
        private awardTypes: string[];
        private serverFilters: ng.IPromise<any>;
        private isLoaded : boolean;
        // column definitions to be passed into the list page directive
        columnDefs: uiGrid.IColumnDef[];
        private detailRelativeUrl = null;
        private experienceGroup;

        constructor(
            private $q: ng.IQService,
            private readonly bulkAccountingService: BulkAccountingService,
            private $sessionStorage: any,
            private $localStorage: LocalStorageService,
            private $scope: ng.IScope,  // Ensure $scope is injected properly
            private $timeout: ng.ITimeoutService,
            private uiGridConstants: uiGrid.IUiGridConstants
        ) {
            this.pageSource = 'award';
            this.dataAsOfDate = new Date();
            this.pageName = "Grant";
            this.spinnerStatus = { active: true };
            this.refreshAfterDelDirFn = null;
            this.callingDataPagerDirFn = null;
            this.storage = $sessionStorage;
            this.dataPager = this.getDataPager();
            this.justAddedGrantIdsToStorage = false;
            this.justAddedEquityHolderIdsToStorage = false;
            this.grantsLoaded = 0;
            this.awardsLoaded = 0;
            this.showPIU = this.$localStorage.showPIU;
            this.readonlyMenu = false;
            this.detailRelativeUrl = '/em/Administration/Grants/Detail/';
            this.awardTypes = [
                "ISO", "NQSO", "PNQ", "CSAR", "SSAR", "RSA", "RSU", "RSP", "CRSU", "PSSM", "PSSB", "PSUM", "PSUB",
                "CPSUB", "CPSUM"
            ];

            //if (this.bulkAccountingService.showPIU) {
            //    this.awardTypes.push("PIU");
            //};
           
            this.isLoaded = true;
            this.columnDefs = this.getColumnDefs();
            this.updateColumnsBasedOnConditions();
            // Initialize window unload event
            this.initializeWindowUnload();

            // Initialize event listeners
            this.setupEventListeners();
            this.getFilters();
        }

        actionList: Readonly<uic.types.ICallbackAction[]> = [
            {
                displayName: 'Bulk Update',
                action: () => null,
                safeForReadOnly: true
            }
        ];

       

        public setRefreshAfterDelFn(directiveFn: Function) {
            this.refreshAfterDelDirFn = directiveFn;
        }

        public setCallingDataPagerFn = (directiveFn: Function) => {
            this.callingDataPagerDirFn = directiveFn;
        };

        // Method to mash values
        mashValues(result: any): any[] {
            const retItems = [];
            const items = this.bulkAccountingService.propToArray(result);
            items.forEach((item) => {
                retItems.push(item.value);
            });
            return retItems;
        }

        // Get data pager function
        getDataPager() {
            return (pageSize: number, pageNum: number, asOfDate: Date, filters: any, sort: any, loadAll: boolean) => {
                const deferredValue = this.$q.defer();
                if (angular.isUndefined(asOfDate)) {
                    asOfDate = angular.isUndefined(this.dataAsOfDate) ? new Date() : this.dataAsOfDate;
                }

                if (angular.isUndefined(filters)) {
                    filters = {};
                }

                if (angular.isUndefined(sort)) {
                    sort = {
                        sortColumn: "grantDate",
                        sortDescending: true
                    };
                }

                const equityHolderIds = this.storage["participant_ids"];
                if (equityHolderIds && equityHolderIds.length > 0) {
                    filters["equityHolderId"] = equityHolderIds;
                }

                if (this.storage["grant_ids"] && this.storage["grant_ids"].length > 0) {
                    filters["id"] = this.storage["grant_ids"];
                }

                // Reset the loaded grants and awards count if we're on the first page
                if (pageNum === 1) {
                    this.grantsLoaded = this.awardsLoaded = 0;
                }

                const grantDataPromise = this.bulkAccountingService.getAllGrantsList(
                    pageSize,
                    this.grantsLoaded,
                    this.awardsLoaded,
                    asOfDate,
                    filters,
                    sort,
                    loadAll
                );

                grantDataPromise.then((result) => {
                    result.data.forEach((row) => {
                        if (["ISO", "NQSO", "PNQ", "CSAR", "SSAR"].indexOf(row.awardType) >= 0) {
                            this.grantsLoaded += 1;
                        } else {
                            this.awardsLoaded += 1;
                        }

                        // Can't use the friendlyBoolFilter here because sometimes the columns are blank
                        if (typeof row.releaseAtTermination === "boolean" && row.releaseAtTermination) {
                            row.releaseAtTermination = "Yes";
                        } else if (typeof row.releaseAtTermination === "boolean" && !row.releaseAtTermination) {
                            row.releaseAtTermination = "No";
                        }
                    });

                    deferredValue.resolve(result);
                });

                return deferredValue.promise;
            };
        }

        // Method to get filters
        private getFilters() {
            const defer = this.$q.defer();
            const experienceGroup = this.bulkAccountingService.getExperienceGroup();
            experienceGroup.then((result) => {
            const filterOptionsObj = [
                { id: 'opted83bElection', value: ['Yes', 'No'] },
                { id: 'planProvisionOverride.allowEarlyExercise', value: ['Yes', 'No'] },
                { id: 'planProvisionOverride.requireExerciseApproval', value: ['Yes', 'No'] },
                { id: "awardType", value: this.awardTypes },
                { id: "grantStatus", value: ["Active", "Inactive", "Pending", "Repriced"] },
                { id: "awardSuspensionType", value: ["None", "Termination", "Other"] },
                { id: "specialInstructions", value: ["None", "Bypass", "No Reporting", "Special Process"] },
                { id: "grantActionSetup", value: ["None", "Acknowledgement", "Acceptance Requested", "Acceptance Required"] },
                { id: "grantActionStatus", value: ["None", "Pending", "Acknowledged", "Accepted", "Declined"] },
                { id: "expenseStartType", value: ["Grant Date", "Vesting Start Date"] },
                { id: "releaseAtTermination", value: ["No", "Yes"] },
                { id: "performanceTreatmentType", value: ["Market", "Performance"] }
                ];
                filterOptionsObj.push({ id: 'equityHolder.equityHolderCompanyInfo.experienceGroup', value: this.mashValues(result.experienceGroups) });
                defer.resolve(filterOptionsObj);
            });
            this.serverFilters = defer.promise;
        }

        getColumnDefs(): uiGrid.IColumnDef[] {
            return [
                // visible
                { field: 'equityHolder.displayName', displayName: 'NAME', visible: true },
                { field: 'equityHolder.equityHolderCode', displayName: 'PARTICIPANT ID', visible: true },
                { field: 'prefix', displayName: 'PREFIX', visible: false },
                { field: 'awardNumber', displayName: 'GRANT NUMBER', visible: true },
                { field: 'suffix', displayName: 'SUFFIX', visible: false },
                { field: 'awardType', displayName: 'GRANT TYPE', visible: true, filter: { type: 'select' }  },
                { field: 'grantDate', displayName: 'GRANT DATE', visible: true, cellFilter: "companyDate", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', sort: { direction: this.uiGridConstants.DESC } },
                { field: 'grantPriceInput.value', displayName: 'GRANT PRICE INPUT', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency | suffix:(row.entity.grantPriceInput.currency || entity.grantPriceInput.currency)', filterCellFiltered: true },
                { field: 'grantPriceInput.currency', displayName: 'GRANT PRICE INPUT CURRENCY', visible: false, }, // for export
                { field: 'grantPrice', displayName: 'GRANT PRICE', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency | suffix:(row.entity.stockExchangeCurrency || entity.stockExchangeCurrency)', filterCellFiltered: true },
                { field: 'stockExchangeCurrency', displayName: 'GRANT PRICE CURRENCY', visible: false, }, // for export
                { field: 'grantStatus', displayName: 'GRANT STATUS', visible: true, filter: { type: 'select' } },
                { field: 'sharesGranted', displayName: 'SHARES GRANTED', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.bulkAccountingService.formatShareNumber() },
                { field: 'transferIn', displayName: 'TRANSFER IN', visible: false, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.bulkAccountingService.formatShareNumber() },
                { field: 'transferOut', displayName: 'TRANSFER OUT', visible: false, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.bulkAccountingService.formatShareNumber() },
                { field: 'planName', displayName: 'PLAN', visible: true, type: 'text' },
                { field: 'sharesVested', displayName: 'SHARES VESTED', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.bulkAccountingService.formatShareNumber() },
                { field: 'exercisedShares', displayName: 'OPTIONS EXERCISED', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.bulkAccountingService.formatShareNumber() },
                { field: 'sharesReleased', displayName: 'SHARES RELEASED', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.bulkAccountingService.formatShareNumber() },
                { field: 'cancelledShares', displayName: 'OPTIONS / SHARES CANCELLED', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.bulkAccountingService.formatShareNumber() },
                { field: 'unvestedShares', displayName: 'UNVESTED BALANCE', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.bulkAccountingService.formatShareNumber() }, // number of shares granted - sharebalance, 
                { field: 'shareBalance', displayName: 'OUTSTANDING', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.bulkAccountingService.formatShareNumber() },
                { field: 'exercisableShares', displayName: 'EXERCISABLE SHARES', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.bulkAccountingService.formatShareNumber() }, //Exercisable Shares Vested
                // not visible at first
                { field: 'employeeAwardAccountingMethod', displayName: 'ACCOUNTING METHOD', visible: false },
                { field: 'accountingCreateDate', displayName: 'ACCOUNTING CREATE DATE', visible: false, cellFilter: "companyDate", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                { field: 'retirementEligibilityDate', displayName: 'RETIREMENT ELIGIBILITY DATE', visible: false, cellFilter: "companyDate", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                { field: 'systemEntryDate', displayName: 'SYSTEM ENTRY DATE', visible: false, cellFilter: "companyDate", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                { field: 'grantActionSetup', displayName: 'GRANT ACTION SETUP', visible: false, filter: { type: 'select' } },
                { field: 'grantActionStatus', displayName: 'GRANT ACTION STATUS', visible: false, filter: { type: 'select' } },
                { field: 'grantPackageCode', displayName: 'GRANT PACKAGE CODE', visible: false, filter: { type: 'select' } },
                { field: 'specialInstructions', displayName: 'SPECIAL INSTRUCTIONS', visible: false, filter: { type: 'select' } },
                { field: 'expenseStartType', displayName: 'EXPENSE START TYPE', visible: false, filter: { type: 'select' } },
                { field: 'vestingStartDate', displayName: 'VESTING START DATE', visible: false, cellFilter: "companyDate", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                { field: 'awardSuspensionType', displayName: 'AWARD SUSPENSION TYPE', visible: false, filter: { type: 'select' } },
                { field: 'suspenseEffectiveDate', displayName: 'SUSPENSE EFFECTIVE DATE', visible: false, cellFilter: "companyDate", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                { field: 'suspenseReleaseDate', displayName: 'SUSPENSE RELEASE DATE', visible: false, cellFilter: "companyDate", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                { field: 'expirationDate', displayName: 'EXPIRATION DATE', visible: false, cellFilter: "companyDate", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                { field: 'cancelledShares', displayName: 'CANCELLED SHARES', visible: false, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.bulkAccountingService.formatShareNumber() },
                { field: 'planProvisionOverride.allowEarlyExercise', displayName: 'ALLOW EARLY EXERCISE', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true },
                { field: 'planProvisionOverride.requireExerciseApproval', displayName: 'REQUIRE EXERCISE APPROVAL', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true },
                { field: 'marketPriceAtAward', displayName: 'MARKET PRICE AT GRANT', visible: false, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency' },
                { field: 'releaseDateAfterDeferral', displayName: 'RELEASE DATE AFTER DEFERRAL', visible: false, cellFilter: "companyDate", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                { field: 'releaseAtTermination', displayName: 'RELEASE AT TERMINATION', visible: false, filter: { type: 'select' } },
                { field: 'opted83bElection', displayName: 'OPTED 83B ELECTION', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true },
                { field: 'filingDate83b', displayName: '83B FILING DATE', visible: false, cellFilter: "companyDate", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                { field: 'performanceTreatmentType', displayName: 'PERFORMANCE TYPE', visible: false, filter: { type: 'select' } },
                { field: 'minimumPerformanceFactor', displayName: 'MIN PERF FACTOR', visible: false, type: 'number' },
                { field: 'maximumPerformanceFactor', displayName: 'MAX PERF FACTOR', visible: false, type: 'number' },
                { field: 'performanceSchedule', displayName: 'PERFORMANCE SCHEDULE', visible: false },
                { field: 'targetSharesGranted', displayName: 'TARGET SHARES GRANTED', visible: false, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.bulkAccountingService.formatShareNumber() },
                { field: 'incrementalShares', displayName: 'INCREMENTAL SHARES', visible: false, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.bulkAccountingService.formatShareNumber() },
                { field: 'actualSharesEarned', displayName: 'ACTUAL SHARES EARNED', visible: false, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.bulkAccountingService.formatShareNumber() },
                { field: 'piuVestingType', displayName: 'PIU VESTING TYPE', visible: false },
                { field: 'piuDistributionMethod', displayName: 'PIU DISTRIBUTION METHOD', visible: false, type: 'number' },
                { field: 'piuSharesRepurchased', displayName: 'PIU SHARES REPURCHASED', visible: false, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.bulkAccountingService.formatShareNumber() },
                { field: 'vestingTemplateName', displayName: 'VESTING SCHEDULE NAME', visible: false },
                { field: 'exerciseExpirationDate', displayName: 'EXERCISE EXPIRATION DATE', visible: false, cellFilter: "companyDate", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                { field: 'equityHolder.equityHolderCompanyInfo.experienceGroup', displayName: 'EXPERIENCE GROUP', visible: true, filter: { type: 'select' }, name: 'equityHolder.equityHolderCompanyInfo.experienceGroup', filterCellFiltered: false }
            ];
        }
        // Function to conditionally update columns
        private updateColumnsBasedOnConditions(): void {
            // Handle multi-currency related column removal
            if (!this.bulkAccountingService.isMultiCurrencyEnabled) {
                this.removeMultiCurrencyColumns();
            }

            // Handle masked columns related to specific fields
            this.removeMaskedColumns();
        }

        // Function to remove columns related to multi-currency
        private removeMultiCurrencyColumns(): void {
            const columnDefs = this.columnDefs as uiGrid.IColumnDef[];
            ['grantPriceInput.value', 'grantPriceInput.currency', 'stockExchangeCurrency'].forEach(c => {
                const idx = columnDefs.findIndex(x => x.field === c);
                if (idx >= 0) columnDefs.splice(idx, 1);
            });
        }

        // Function to remove masked columns based on specific component checks
        private removeMaskedColumns(): void {
            const columnDefs = this.columnDefs as uiGrid.IColumnDef[];

            // Check for masked fields and remove the corresponding columns
            if (this.bulkAccountingService.isComponentMasked('f_OWNER NAME') ||
                this.bulkAccountingService.isComponentMasked('f_FIRST NAME') ||
                this.bulkAccountingService.isComponentMasked('f_MIDDLE NAME') ||
                this.bulkAccountingService.isComponentMasked('f_LAST NAME')) {
                const idx = columnDefs.findIndex(x => x.field === 'equityHolder.displayName');
                if (idx >= 0) columnDefs.splice(idx, 1);
            }

            if (this.bulkAccountingService.isComponentMasked('f_PARTICIPANT ID')) {
                const idx = columnDefs.findIndex(x => x.field === 'equityHolder.equityHolderCode');
                if (idx >= 0) columnDefs.splice(idx, 1);
            }
        }

        private initializeWindowUnload(): void {
            window.onbeforeunload = () => this.clearStorage();
        }

        private clearStorage(): void {
            // Clear participant_ids if not recently added
            if (!this.justAddedEquityHolderIdsToStorage) {
                this.clearSessionStorageKey('participant_ids');
            }

            // Clear grant_ids if not recently added
            if (!this.justAddedGrantIdsToStorage) {
                this.clearSessionStorageKey('grant_ids');
            }
        }

        private clearSessionStorageKey(key: string): void {
            // Safely clear the session storage key
            if (this.$sessionStorage.hasOwnProperty(key)) {
                this.$sessionStorage[key] = null;
            }
        }

        private setupEventListeners(): void {
            // Watch for 'filtersChanged' event and reset the loading state accordingly
            this.$scope.$on("filtersChanged", this.handleFiltersChanged.bind(this));
        }

        private handleFiltersChanged(): void {
            // Reset the loading state and reinitialize the data pager
            this.isLoaded = false;
            this.dataPager = this.getDataPager();

            // After a short delay, set the loading state to true
            this.$timeout(() => {
                this.isLoaded = true;
            });
        }
    }
    angular.module("settings.bulkAccountingUpdate")
        .controller("BulkAccountingUpdateListController", BulkAccountingUpdateListController);

}