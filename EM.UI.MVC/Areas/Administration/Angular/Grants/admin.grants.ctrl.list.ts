(() => {
    class AdminGrantListController  implements ng.IController {
        public gateway: GrantGateway;
        public datasource: { data: any[] };
        public pageName: string;
        public spinnerStatus: { active: boolean };
        public refreshAfterDelDirFn: any;
        public callingDataPagerDirFn: any;
        public grantService: GrantService;
        public storage: any;
        public localStorage: any;
        public showPIU: boolean;
        public readonlyMenu: boolean;
        public awardTypes: string[];
        public justAddedGrantIdsToStorage: boolean;
        public justAddedEquityHolderIdsToStorage: boolean;
        public grantsLoaded: number;
        public awardsLoaded: number;
        public dataAsOfDate: Date;
        public serverFilters: any;
        public columnDefs: uiGrid.IColumnDef[];
        public actionList: any[];
        public detailRelativeUrl: string;
        public pageSource: string;
        public dataPager: any;
        public isLoaded: boolean;
        
        static readonly $inject = [
            "grantGateway",
            "$q",
            "$scope",
            "grantService",
            "uiAlertsService",
            "$confirm",
            "$sessionStorage",
            "$timeout",
            "uiGridConstants",
            "$localStorage",
            "uiMessageProvider"
        ];

        constructor(
            grantGateway: GrantGateway,
            grantService: GrantService,
            private readonly $q: ng.IQService,
            private readonly $scope,    
            private readonly uiAlertsService: uic.UiAlertsService,
            private readonly $confirm: IConfirmFactory,
            private readonly $sessionStorage,
            private readonly $timeout: ng.ITimeoutService,
            private readonly uiGridConstants: uiGrid.IUiGridConstants,
            private readonly $localStorage,
            private readonly uiMessageProvider: util.interfaces.IUiMessageProvider
        ) {
            this.gateway = grantGateway;
            // data to be passed into the list page directive
            this.datasource = { data: [] };
            // name of the page to be passed into the list page directive
            this.pageName = "Grants";
            this.spinnerStatus = { active: true };
            this.refreshAfterDelDirFn = null;
            this.callingDataPagerDirFn = null;
            this.grantService = grantService;
            this.storage = $sessionStorage;

            if ($localStorage["createdchildIdsPostTransfer"]) {
                var getChildgrantnumbersPromise = this.grantService.getGrantNumbersPostTransfer($localStorage["createdchildIdsPostTransfer"]);
                getChildgrantnumbersPromise.then((response) => {
                    if (response.data) {
                        const grantNumbers = response.data.map(grant => {
                            return `Transaction ID : ${grant.transactionId} ; New transferee grant created : ${grant.grantnumber.join(', ')}`
                        }).join('\n');
                        uiAlertsService.success(`Transfer Process Completed Successfully ; \n${grantNumbers}`);
                    }
                }).catch(error => {
                    uiAlertsService.createErrorAlert(error)
                });

                $localStorage["createdchildIdsPostTransfer"] = null;
            }

            if ($localStorage["userProfileLocal"] == null) {
                $localStorage["userProfileLocal"] = {};
            }
            this.localStorage = $localStorage["userProfileLocal"];
            var readonlyMenus = this.localStorage["readOnlyMenusPerRole"];
            this.showPIU = this.localStorage.showPIU;
            this.readonlyMenu = false;
            if (angular.isDefined(readonlyMenus) &&
                readonlyMenus.length > 0 &&
                readonlyMenus.indexOf("ADMINISTRATION.TRANSACTIONS.TRANSACTIONLIST") > -1 ||
                readonlyMenus.indexOf("ADMINISTRATION.TRANSACTIONS.RSEVENTDETAILS") > -1 ||
                readonlyMenus.indexOf("ADMINISTRATION.TRANSACTIONS.TRANSACTIONDETAILS.EXERCISEDETAILS") > -1) {
                this.readonlyMenu = true;
            }
            this.awardTypes = [
                "ISO", "NQSO", "PNQ", "CSAR", "SSAR", "RSA", "RSU", "RSP", "CRSU", "PSSM", "PSSB", "PSUM", "PSUB",
                "CPSUB", "CPSUM"
            ];
            if (this.grantService.showPIU) {
                this.awardTypes.push("PIU");
            }
            this.justAddedGrantIdsToStorage = false;
            this.justAddedEquityHolderIdsToStorage = false;
            // selected grants
            $scope.selectedGrants = [];

            this.grantsLoaded = 0;
            this.awardsLoaded = 0;
            this.dataAsOfDate = new Date();
            this.serverFilters = this.getServerFilters();
            this.columnDefs = this.getColumnDefs();
            this.actionList = this.getActionList();
            
            // the grid will use this url and tack on the "id" property of the row entity on the end to get to a detail page
            // the MVC controller will serve the appropriate view based on grant or award
            this.detailRelativeUrl = '/em/Administration/Grants/Detail/';
            this.pageSource = 'award';
            this.dataPager = this.getDataPager();
            this.isLoaded = true;

            $scope.$watch('selectedGrants', () => {
                this.updateActionList();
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

        createGrant() {
            window.location.href = '/em/Administration/Grants/Detail#/Grantees';
        }

        transferGrant() {
            const equityHolder = this.$scope.selectedGrants.map(g => g.equityHolder);
            const equityHolderCodes = new Set(this.$scope.selectedGrants.map(g => g.equityHolder.equityHolderCode));
            if (equityHolderCodes.size > 1) {
                this.uiAlertsService.clearAlerts();
                this.uiAlertsService.createErrorAlert('Please select grants of same participant for transfer');
                return;
            }
            const transferor = equityHolder[0];
            const transferorDetails = {
                participantId: transferor.equityHolderCode,
                firstName: transferor.firstName,
                lastName: transferor.lastName,
                middleName: transferor.middleName
            };
            const grantDetails = this.$scope.selectedGrants.map(g => ({
                grantNumber: g.awardNumber,
                grantType: g.awardType,
                grantDate: g.grantDate,
                shareBalance: g.shareBalance,
                vestingScheduleId: g.vestingScheduleId,
                sharesGranted: g.sharesGranted,
                vestingSchedules: [],
                deuVestingSchedules: [],
                ...g
            }));

            this.storage["transferor_details"] = transferorDetails;
            this.storage["transferor_grants_detail"] = grantDetails;
            window.location.href = '/em/Administration/Grants/TransferDetail#/Transferees';
        }

        deleteGrant() {
            const selectedGrants = this.$scope.selectedGrants;
            const grantsWithLongSharesLots = selectedGrants.filter((grant: any) =>
                grant.hasOwnProperty("hasLongSharesLots") && !!grant.hasLongSharesLots
            );

            if (grantsWithLongSharesLots.length > 0) {
                this.uiAlertsService.warning(this.uiMessageProvider.AwardsWithActiveLotsWarning);
                return;
            }
            let confirmationText = 'Selected grant(s) will be deleted. This cannot be reversed.';

            if (this.$scope.selectedGrants.find(x => x.awardType === 'NQSO' && !!x.isO422ID)) {
                confirmationText = 'Some NQSO grant(s) relate to an ISO grant by way of an ISO 422 Adjustment. Deleting these NQSOs will also delete the underlying ISO grant. This also cannot be reversed.';
            }

            this.$confirm({ text: confirmationText }, { size: 'sm' }).then(() => {
                this.spinnerStatus.active = true;

                this.uiAlertsService.info('Deleting ' + this.$scope.selectedGrants.length + ' grant(s)...');

                const promises = [];
                var originalSelectedGrantsCount = this.$scope.selectedGrants.length;
                var selectedNQSO = this.$scope.selectedGrants.filter(x => x.awardType === 'NQSO');
                selectedNQSO.forEach((grant) => {
                    if (!!grant.isO422ID) {
                        this.$scope.selectedGrants = this.$scope.selectedGrants.filter(x => x.awardType !== 'ISO' || x.id !== grant.isO422ID)
                    }
                });

                this.$scope.selectedGrants.forEach((grant) => {
                    promises.push(this.grantService.deleteMethodCaller(grant));
                });

                this.$q.all(promises).then((results) => {
                    let successfulCount = 0;
                    const warningArray = [];
                    const originalGrantIds = []; // id in this array should not be deleted and should be removed from the selectedGrants list so it won't disappear in the list
                    results.forEach((result) => {
                        if (result.successful) successfulCount++;

                        if (result.successfulWithWarnings) {
                            if (result.warnings.length === 1 && warningArray.indexOf(result.warnings[0]) === -1) {
                                warningArray.push(result.warnings[0]);
                            }
                            if (result.createdIds && result.createdIds[0] !== 0) {
                                originalGrantIds.push(result.createdIds[0]);
                            }
                        }
                    });

                    if (originalGrantIds.length > 0) {
                        this.uiAlertsService.warning('Unable to delete ' + originalGrantIds.length + ' grant(s).');
                    } else if (successfulCount === this.$scope.selectedGrants.length) {
                        this.uiAlertsService.success('Deleted ' + originalSelectedGrantsCount + ' grant(s).');
                    } else {
                        this.uiAlertsService.danger('Error deleting grant(s).');
                    }

                    if (warningArray.length > 0) {
                        this.uiAlertsService.createWarningAlerts(warningArray);
                    }

                    this.callingDataPagerDirFn();

                    this.spinnerStatus.active = false;

                }, (err) => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(err);
                    this.spinnerStatus.active = false;

                });
            });
        }

        setRefreshAfterDelFn(directiveFn) {
            this.refreshAfterDelDirFn = directiveFn;
        }

        setCallingDataPagerFn(directiveFn) {
            this.callingDataPagerDirFn = directiveFn;
        }

        activateSelectedPendings() {
            this.$confirm({ text: 'Activate all the selected pending grant(s)?' }, { size: 'sm' }).then(() => {
                this.uiAlertsService.clearAlerts();
                this.spinnerStatus.active = true;
                var pendingselectedGrants = [];
                var alert = {
                    type: 'info',
                    message: 'Activating all selected pending grants...'
                }

                this.$scope.selectedGrants.forEach((grant) => {
                    if (grant.grantStatus === 'Pending') {
                        pendingselectedGrants.push(grant);
                    }
                });

                if (pendingselectedGrants.length === 0) {
                    this.uiAlertsService.success("0 grant activated.");
                    this.spinnerStatus.active = false;
                    return;
                }

                var rsAwardIds = [];
                var activatePromises = [];
                pendingselectedGrants.forEach((grant) => {
                    if (grant.awardType === 'ISO' || grant.awardType === 'NQSO' || grant.awardType === 'SSAR' || grant.awardType === 'CSAR' || grant.awardType === 'PNQ') {
                        activatePromises.push(this.grantService.activateOption(grant.id));
                    }
                    else {
                        rsAwardIds.push(grant.id);
                    }
                });

                if (rsAwardIds.length) activatePromises.push(this.grantService.activateRsAwards(rsAwardIds));

                this.$q.all(activatePromises).then((results: any[]) => {
                    var successfulCount = 0;
                    results = _.flatten(results, true);
                    results.forEach((result) => {
                        if (result.successful) successfulCount++;
                    });

                    if (successfulCount === pendingselectedGrants.length) {
                        this.uiAlertsService.success('Activated ' + successfulCount + ' grant(s).');
                    }
                    else {
                        this.uiAlertsService.warning('Unable to activate all the selected grant(s).');
                    }

                    this.spinnerStatus.active = false;

                    this.callingDataPagerDirFn();

                }, (err) => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(err);
                    this.spinnerStatus.active = false;
                });
            });
        }

        executeActivateAllPendings() {
            this.$confirm({ text: 'Activate all the pending grant(s)?' }, { size: 'sm' }).then(() => {
                this.uiAlertsService.clearAlerts();
                this.spinnerStatus.active = true;

                var alert = {
                    type: 'info',
                    message: 'Activating all pending grants...'
                }
                var activateRsPromise = this.grantService.activateAllRS();
                var activateOptionPromise = this.grantService.activateAllOptions();
                var activationPromises = [];
                activationPromises.push(activateRsPromise);
                activationPromises.push(activateOptionPromise);

                this.$q.all(activationPromises).then((result) => {
                    if (result[0].successful && result[1].successful) {
                        this.uiAlertsService.success('All pending grants have been activated.');
                        this.callingDataPagerDirFn();
                        this.spinnerStatus.active = false;
                    }
                }, (err) => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(err);
                    this.spinnerStatus.active = false;
                });

            });
        }

        processPerformanceEvents() {
            window.location.href = '/em/Administration/Grants/ViewProcessEvents#/Performance';
        }

        viewProcessRSEvents() {
            window.location.href = '/em/Administration/Grants/ViewProcessEvents#/RS';
        }

        viewRelatedParticipant() {
            window.location.href = '/em/Administration/Participants/Detail/' + this.$scope.selectedGrants[0].equityHolder.id;
        }

        viewProcessPiuEvents() {
            window.location.href = '/em/Administration/Grants/ViewProcessEvents#/ProfitInterest';
        }

        newExercise() {
            window.location.href = "/em/Administration/Transactions/Index#/Transactions/NewTransaction";
        }

        viewTransactions() {
            if (this.$scope.selectedGrants.length > 0) {
                this.storage["grant_ids"] = _.pluck(this.$scope.selectedGrants, "id");
                this.justAddedGrantIdsToStorage = true;
            }
            window.location.href = "/em/Administration/Transactions/Index";
        }

        getDataPager() {
            return (pageSize, pageNum, asOfDate, filters, sort, loadAll) => {
                var deferredValue = this.$q.defer();

                if (angular.isUndefined(asOfDate)) {
                    if (angular.isUndefined(this.dataAsOfDate)) {
                        asOfDate = new Date();
                    } else {
                        asOfDate = this.dataAsOfDate;
                    }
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
                var equityHolderIds = this.storage["participant_ids"];
                if (equityHolderIds && equityHolderIds.length > 0) {
                    filters["equityHolderId"] = equityHolderIds;
                }
                if (this.storage["grant_ids"] && this.storage["grant_ids"].length > 0) {
                    filters["id"] = this.storage["grant_ids"];
                }

                // reset the loaded grants and awards count if we're on the first page... we can go back to first page if the sort changes.
                if (pageNum == 1) {
                    this.grantsLoaded = this.awardsLoaded = 0;
                }
                var grantDataPromise = this.gateway.getAllGrantsList(pageSize, this.grantsLoaded, this.awardsLoaded, asOfDate, filters, sort, loadAll);
                grantDataPromise.then((result: any) => {
                    result.data.forEach((row) => {
                        if (["ISO", "NQSO", "PNQ", "CSAR", "SSAR"].indexOf(row.awardType) >= 0) {
                            this.grantsLoaded += 1;
                        } else {
                            this.awardsLoaded += 1;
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

        getServerFilters() {
            var defer = this.$q.defer();
            var filterOptionsObj = [];
            filterOptionsObj.push({ id: 'opted83bElection', value: ['Yes', 'No'] });
            filterOptionsObj.push({ id: 'planProvisionOverride.allowEarlyExercise', value: ['Yes', 'No'] });
            filterOptionsObj.push({ id: 'planProvisionOverride.requireExerciseApproval', value: ['Yes', 'No'] });
            filterOptionsObj.push({
                id: "awardType",
                value: this.awardTypes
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
            //var awardOptionsPromise = me.pptGateway.getOptions();
            //awardOptionsPromise.then(function (result) {
            //});
            return defer.promise;
        }

        getColumnDefs() {
            // column definitions to be passed into the list page directive
            return [
                // visible
                { field: 'equityHolder.displayName', displayName: 'NAME', visible: true },
                { field: 'equityHolder.equityHolderCode', displayName: 'PARTICIPANT ID', visible: true },
                { field: 'prefix', displayName: 'PREFIX', visible: false },
                { field: 'awardNumber', displayName: 'GRANT NUMBER', visible: true },
                { field: 'suffix', displayName: 'SUFFIX', visible: false },
                { field: 'awardType', displayName: 'GRANT TYPE', visible: true, filter: { type: 'select' } },
                { field: 'grantDate', displayName: 'GRANT DATE', visible: true, cellFilter: "companyDate", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', sort: { direction: this.uiGridConstants.DESC } },
                { field: 'grantPriceInput.value', displayName: 'GRANT PRICE INPUT', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency | suffix:(row.entity.grantPriceInput.currency || entity.grantPriceInput.currency)', filterCellFiltered: true },
                { field: 'grantPriceInput.currency', displayName: 'GRANT PRICE INPUT CURRENCY', visible: false, }, // for export
                { field: 'grantPrice', displayName: 'GRANT PRICE', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency | suffix:(row.entity.stockExchangeCurrency || entity.stockExchangeCurrency)', filterCellFiltered: true },
                { field: 'stockExchangeCurrency', displayName: 'GRANT PRICE CURRENCY', visible: false, }, // for export
                { field: 'grantStatus', displayName: 'GRANT STATUS', visible: true, filter: { type: 'select' } },
                { field: 'sharesGranted', displayName: 'SHARES GRANTED', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.grantService.formatShareNumber() },
                { field: 'transferIn', displayName: 'TRANSFER IN', visible: false, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.grantService.formatShareNumber() },
                { field: 'transferOut', displayName: 'TRANSFER OUT', visible: false, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.grantService.formatShareNumber() },
                { field: 'planName', displayName: 'PLAN', visible: true, type: 'text' },
                { field: 'sharesVested', displayName: 'SHARES VESTED', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.grantService.formatShareNumber() },
                { field: 'exercisedShares', displayName: 'OPTIONS EXERCISED', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.grantService.formatShareNumber() },
                { field: 'sharesReleased', displayName: 'SHARES RELEASED', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.grantService.formatShareNumber() },
                { field: 'cancelledShares', displayName: 'OPTIONS / SHARES CANCELLED', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.grantService.formatShareNumber() },
                { field: 'unvestedShares', displayName: 'UNVESTED BALANCE', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.grantService.formatShareNumber() }, // number of shares granted - sharebalance, 
                { field: 'shareBalance', displayName: 'OUTSTANDING', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.grantService.formatShareNumber() },
                { field: 'exercisableShares', displayName: 'EXERCISABLE SHARES', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.grantService.formatShareNumber() }, //Exercisable Shares Vested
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
                { field: 'cancelledShares', displayName: 'CANCELLED SHARES', visible: false, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.grantService.formatShareNumber() },
                //{ field: 'fmvAtGrant', displayName: 'FMV AT GRANT', visible: false, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: "number" },
                //{ field: 'marketPrice', displayName: 'MARKET PRICE', visible: false, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: "number" },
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
                { field: 'targetSharesGranted', displayName: 'TARGET SHARES GRANTED', visible: false, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.grantService.formatShareNumber() },
                { field: 'incrementalShares', displayName: 'INCREMENTAL SHARES', visible: false, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.grantService.formatShareNumber() },
                { field: 'actualSharesEarned', displayName: 'ACTUAL SHARES EARNED', visible: false, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.grantService.formatShareNumber() },
                { field: 'piuVestingType', displayName: 'PIU VESTING TYPE', visible: false },
                { field: 'piuDistributionMethod', displayName: 'PIU DISTRIBUTION METHOD', visible: false, type: 'number' },
                { field: 'piuSharesRepurchased', displayName: 'PIU SHARES REPURCHASED', visible: false, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.grantService.formatShareNumber() },
                { field: 'vestingTemplateName', displayName: 'VESTING SCHEDULE NAME', visible: false },
                { field: 'exerciseExpirationDate', displayName: 'EXERCISE EXPIRATION DATE', visible: false, cellFilter: "companyDate", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            ] as uiGrid.IColumnDef[];

            // When multi-currency is off, take out related columns.
            if (!this.grantService.isMultiCurrencyEnabled) {
                const columnDefs = this.columnDefs as uiGrid.IColumnDef[];
                ['grantPriceInput.value', 'grantPriceInput.currency', 'stockExchangeCurrency'].forEach(c => {
                    const idx = columnDefs.findIndex(x => x.field === c);
                    if (idx >= 0) columnDefs.splice(idx, 1);
                });
            }

            // Check for Masked Columns and remove them.
            if (this.grantService.isComponentMasked('f_OWNER NAME') || this.grantService.isComponentMasked('f_FIRST NAME') || this.grantService.isComponentMasked('f_MIDDLE NAME') || this.grantService.isComponentMasked('f_LAST NAME')) {
                const columnDefs = this.columnDefs as uiGrid.IColumnDef[];
                const idx = columnDefs.findIndex(x => x.field === 'equityHolder.displayName');
                if (idx >= 0) columnDefs.splice(idx, 1);
            }

            if (this.grantService.isComponentMasked('f_PARTICIPANT ID')) {
                const columnDefs = this.columnDefs as uiGrid.IColumnDef[];
                const idx = columnDefs.findIndex(x => x.field === 'equityHolder.equityHolderCode');
                if (idx >= 0) columnDefs.splice(idx, 1);
            }
        }

        getActionList() {
            // action list to be passed into the list page directive
            return [
                {
                    displayName: 'NEW GRANT',
                    action: this.createGrant.bind(this),
                    safeForReadOnly: false
                },
                {
                    displayName: 'DELETE SELECTED',
                    action: this.deleteGrant.bind(this),
                    safeForReadOnly: false
                },
                {
                    displayName: 'ACTIVATE ALL PENDING',
                    action: this.executeActivateAllPendings.bind(this),
                    safeForReadOnly: false
                },
                {
                    displayName: 'ACTIVATE SELECTED PENDING',
                    action: this.activateSelectedPendings.bind(this),
                    safeForReadOnly: false
                },
                {
                    displayName: "NEW OPTION EXERCISE",
                    action: this.newExercise.bind(this),
                    safeForReadOnly: false,
                    hide: this.readonlyMenu
                },
                {
                    displayName: 'PROCESS RS EVENTS',
                    action: this.viewProcessRSEvents.bind(this),
                    safeForReadOnly: false,
                    hide: this.readonlyMenu
                },
                {
                    displayName: 'PROCESS PERFORMANCE EVENTS',
                    action: this.processPerformanceEvents.bind(this),
                    safeForReadOnly: false,
                    hide: this.readonlyMenu
                },
                {
                    displayName: 'NEW PIU EVENT',
                    action: this.viewProcessPiuEvents.bind(this),
                    safeForReadOnly: false,
                    hide: this.readonlyMenu || !this.showPIU
                },
                {
                    displayName: "VIEW PARTICIPANT RECORD",
                    action: this.viewRelatedParticipant.bind(this),
                    disabled: true
                },
                {
                    displayName: "VIEW TRANSACTIONS",
                    action: this.viewTransactions.bind(this)
                },
                {
                    displayName: "TRANSFER",
                    action: this.transferGrant.bind(this),
                    disabled: true,
                    hide: !this.grantService.isGrantTransferEnabled
                }
            ];
        }

        updateActionList() {
            this.actionList.forEach((item) => {
                if (item.displayName === 'DELETE SELECTED') {
                    item.disabled = this.$scope.selectedGrants.length === 0 || this.$scope.selectedGrants.some((element) => {
                        return element.awardType === "ISO" && element.relatedISOSplitGrantPresent && !this.$scope.selectedGrants.find(x => x.id === element.isO422ID);
                    });
                }
                if (item.displayName === 'ACTIVATE SELECTED PENDING' || item.displayName === 'TRANSFER') {
                    item.disabled = this.$scope.selectedGrants.length === 0;
                }
                if (item.displayName === "VIEW PARTICIPANT RECORD") {
                    item.disabled = this.$scope.selectedGrants.length !== 1;
                }
            });
        }

        clearStorage() {
            if (!this.justAddedEquityHolderIdsToStorage) {
                this.$sessionStorage["participant_ids"] = null;
            }
            if (!this.justAddedGrantIdsToStorage) {
                this.$sessionStorage["grant_ids"] = null;
            }
            this.$sessionStorage.$apply();
        }
    }

    angular.module('admin.grants').controller('adminGrantListController', AdminGrantListController);
})();
