(() => {
    angular.module('admin.grants').controller('adminGrantListController', ctrlFn);

    ctrlFn.$inject = [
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
    function ctrlFn(
        grantGateway: GrantGateway,
        $q: ng.IQService,
        $scope: ng.IScope & any,
        grantService: GrantService,
        uiAlertsService: uic.UiAlertsService,
        $confirm: IConfirmFactory,
        $sessionStorage,
        $timeout: ng.ITimeoutService,
        uiGridConstants: uiGrid.IUiGridConstants,
        $localStorage/*: LocalStorageService*/,
        uiMessageProvider: util.interfaces.IUiMessageProvider
    ) {
        const me = this;
        currentContext.set("ADMINISTRATION.GRANTS");

        me.gateway = grantGateway;
        // data to be passed into the list page directive
        me.datasource = { data: [] };
        // name of the page to be passed into the list page directive
        me.pageName = "Grants";
        me.spinnerStatus = { active: true };
        me.refreshAfterDelDirFn = null;
        me.callingDataPagerDirFn = null;
        me.grantService = grantService;
        me.storage = $sessionStorage;
        
        if ($localStorage["userProfileLocal"] == null) {
            $localStorage["userProfileLocal"] = {};
        }
        me.localStorage = $localStorage["userProfileLocal"];
        var readonlyMenus = me.localStorage["readOnlyMenusPerRole"];
        me.showPIU = me.localStorage.showPIU;
        me.readonlyMenu = false;
        
        if (angular.isDefined(readonlyMenus) &&
            readonlyMenus.length > 0 &&
            readonlyMenus.indexOf("ADMINISTRATION.TRANSACTIONS.TRANSACTIONLIST") > -1 ||
            readonlyMenus.indexOf("ADMINISTRATION.TRANSACTIONS.RSEVENTDETAILS") > -1 ||
            readonlyMenus.indexOf("ADMINISTRATION.TRANSACTIONS.TRANSACTIONDETAILS.EXERCISEDETAILS") > -1) {
            me.readonlyMenu = true;
        }
        
        me.awardTypes = [
            "ISO", "NQSO", "PNQ", "CSAR", "SSAR", "RSA", "RSU", "RSP", "CRSU", "PSSM", "PSSB", "PSUM", "PSUB",
            "CPSUB", "CPSUM"
        ];
        
        if (me.grantService.showPIU) {
            me.awardTypes.push("PIU");
        }
        if (me.grantService.isHybridModelEnabled) {
            me.awardTypes.push("PSSH", "PSUH", "CPSUH");
        }
        me.justAddedGrantIdsToStorage = false;
        me.justAddedEquityHolderIdsToStorage = false;
        // selected grants
        $scope.selectedGrants = [];

        me.createGrant = function () {
            window.location.href = '/em/Administration/Grants/Detail#/Grantees';
        }
        me.transferGrant = function () {
            const equityHolder = $scope.selectedGrants.map(g => g.equityHolder);
            const equityHolderCodes = new Set($scope.selectedGrants.map(g => g.equityHolder.equityHolderCode));
            if (equityHolderCodes.size > 1) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert('Please select grants of same participant for transfer');
                return;
            }
            if ($scope.selectedGrants.length > 5) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert('Please select less then 6 grants for one transfer transaction');
                return;
            }
            for (let grant of $scope.selectedGrants) {
                if (grant.grantStatus !== 'Active') {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert('One or more selected grants are not active. Please activate the grant(s) to proceed with Transfer.');
                    return;
                }
            }
            const transferor = equityHolder[0];
            const transferorDetails = {
                participantId: transferor.equityHolderCode,
                firstName: transferor.firstName,
                lastName: transferor.lastName,
                middleName: transferor.middleName
            };
            const grantDetails = $scope.selectedGrants.map(g => ({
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

            me.storage["transferor_details"] = transferorDetails;
            me.storage["transferor_grants_detail"] = grantDetails;
            window.location.href = '/em/Administration/Grants/TransferDetail#/Transferees';
        }

        me.grantsLoaded = 0;
        me.awardsLoaded = 0;
        // transforms the list page data after it has been received by the list page directive
        me.dataTransformer = function (origData) {
            var newData = [];
            origData.forEach(function (item) {
                // modify data here
                if (!item.vestingTemplateName || item.vestingTemplateName === "") {
                    item.vestingTemplateName = "--Custom--";
                }
                //item.systemEntryDate = new Date(item.systemEntryDate);
                newData.push(item);
            });
            return newData;
        }

        //delete grant 
        me.deleteGrant = function () {
            const selectedGrants = $scope.selectedGrants;
            const grantsWithLongSharesLots = selectedGrants.filter((grant: any) =>
                grant.hasOwnProperty("hasLongSharesLots") && !!grant.hasLongSharesLots
            );

            if (grantsWithLongSharesLots.length > 0) {
                uiAlertsService.warning(uiMessageProvider.AwardsWithActiveLotsWarning);
                return;
            }
            let confirmationText = 'Selected grant(s) and associated Transfer grant(s) will be deleted. This cannot be reversed.';

            if ($scope.selectedGrants.find(x => x.awardType === 'NQSO' && !!x.isO422ID)) {
                confirmationText = 'Some NQSO grant(s) relate to an ISO grant by way of an ISO 422 Adjustment. Deleting these NQSOs will also delete the underlying ISO grant. This also cannot be reversed.';
            }

            $confirm({ text: confirmationText }, { size: 'sm' }).then(function () {
                me.spinnerStatus.active = true;

                uiAlertsService.info('Deleting ' + $scope.selectedGrants.length + ' grant(s)...');

                const promises = [];
                var originalSelectedGrantsCount = $scope.selectedGrants.length;
                var selectedNQSO = $scope.selectedGrants.filter(x => x.awardType === 'NQSO');
                selectedNQSO.forEach(function (grant) {
                    if (!!grant.isO422ID) {
                        $scope.selectedGrants = $scope.selectedGrants.filter(x => x.awardType !== 'ISO' || x.id !== grant.isO422ID)
                    }
                });

                const transferValidationPromises = [];
                $scope.selectedGrants.forEach(function (grant) {
                    transferValidationPromises.push(grantService.getTransactionIdsForChild(grant.id));
                })
                $q.all(transferValidationPromises).then(function (transferValidationResults) {
                    const transactionIds = [];
                    transferValidationResults.forEach(function (result) {
                        if (result.value != 0 && !transactionIds.includes(result.value))
                            transactionIds.push(result.value);
                    });
                    if (transactionIds.length > 0) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createErrorAlert(`The selected grant(s) cannot be deleted due to Transfer Transaction(s) associated. Please delete the Transfer Transaction before deleting the grant. The Transaction Id(s): ${transactionIds}.`);
                        me.spinnerStatus.active = false;
                        return;
                    }

                    $scope.selectedGrants.forEach(function (grant) {

                        promises.push(grantService.deleteMethodCaller(grant));
                    });

                    $q.all(promises).then(function (results) {
                        let successfulCount = 0;
                        const warningArray = [];
                        const originalGrantIds = []; // id in this array should not be deleted and should be removed from the selectedGrants list so it won't disappear in the list
                        results.forEach(function (result) {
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
                            uiAlertsService.warning('Unable to delete ' + originalGrantIds.length + ' grant(s).');
                        } else if (successfulCount === $scope.selectedGrants.length) {
                            uiAlertsService.success('Deleted ' + originalSelectedGrantsCount + ' grant(s).');
                        } else {
                            uiAlertsService.danger('Error deleting grant(s).');
                        }

                        if (warningArray.length > 0) {
                            uiAlertsService.createWarningAlerts(warningArray);
                        }

                        me.callingDataPagerDirFn();

                        me.spinnerStatus.active = false;

                    }, function (err) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createErrorAlert(err);
                        me.spinnerStatus.active = false;

                    });
                }, function (err) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(err);
                    me.spinnerStatus.active = false;

                });
            });
        }

        me.setRefreshAfterDelFn = function (directiveFn) {
            me.refreshAfterDelDirFn = directiveFn;
        };

        me.setCallingDataPagerFn = function (directiveFn) {
            me.callingDataPagerDirFn = directiveFn;
        }

        // activation function
        me.activateSelectedPendings = function () {

            $confirm({ text: 'Activate all the selected pending grant(s)?' }, { size: 'sm' }).then(function () {

                uiAlertsService.clearAlerts();
                me.spinnerStatus.active = true;
                var pendingselectedGrants = [];
                var alert = {
                    type: 'info',
                    message: 'Activating all selected pending grants...'
                }

                $scope.selectedGrants.forEach(function (grant) {
                    if (grant.grantStatus === 'Pending') {
                        pendingselectedGrants.push(grant);
                    }
                });

                if (pendingselectedGrants.length === 0) {
                    uiAlertsService.success("0 grant activated.");
                    me.spinnerStatus.active = false;
                    return;
                }

                var rsAwardIds = [];
                var activatePromises = [];
                pendingselectedGrants.forEach(function (grant) {

                    if (grant.awardType === 'ISO' || grant.awardType === 'NQSO' || grant.awardType === 'SSAR' || grant.awardType === 'CSAR' || grant.awardType === 'PNQ') {
                        activatePromises.push(grantService.activateOption(grant.id));
                    }
                    else {
                        rsAwardIds.push(grant.id);
                    }
                });

                if (rsAwardIds.length) activatePromises.push(grantService.activateRsAwards(rsAwardIds));

                $q.all(activatePromises).then(function (results: any[]) {
                    var successfulCount = 0;
                    results = _.flatten(results, true);
                    results.forEach(function (result) {
                        if (result.successful) successfulCount++;
                    });

                    if (successfulCount === pendingselectedGrants.length) {
                        uiAlertsService.success('Activated ' + successfulCount + ' grant(s).');
                    }
                    else {
                        uiAlertsService.warning('Unable to activate all the selected grant(s).');
                    }

                    me.spinnerStatus.active = false;

                    me.callingDataPagerDirFn();


                }, function (err) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(err);
                    me.spinnerStatus.active = false;
                });
            });
        }

        me.executeActivateAllPendings = function () {

            $confirm({ text: 'Activate all the pending grant(s)?' }, { size: 'sm' }).then(function () {

                uiAlertsService.clearAlerts();
                me.spinnerStatus.active = true;

                var alert = {
                    type: 'info',
                    message: 'Activating all pending grants...'
                }
                var activateRsPromise = grantService.activateAllRS();
                var activateOptionPromise = grantService.activateAllOptions();
                var activationPromises = [];
                activationPromises.push(activateRsPromise);
                activationPromises.push(activateOptionPromise);

                $q.all(activationPromises).then(function (result) {
                    if (result[0].successful && result[1].successful) {
                        uiAlertsService.success('All pending grants have been activated.');
                        me.callingDataPagerDirFn();
                        me.spinnerStatus.active = false;
                    }
                }, function (err) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(err);
                    me.spinnerStatus.active = false;
                });

            });

        }

        // view process events
        me.processPerformanceEvents = function () {
            window.location.href = '/em/Administration/Grants/ViewProcessEvents#/Performance';
        }

        me.viewProcessRSEvents = function () {
            window.location.href = '/em/Administration/Grants/ViewProcessEvents#/RS';
        }

        me.viewRelatedParticipant = function () {
            window.location.href = '/em/Administration/Participants/Detail/' + $scope.selectedGrants[0].equityHolder.id;
        }

        me.viewProcessPiuEvents = function () {
            window.location.href = '/em/Administration/Grants/ViewProcessEvents#/ProfitInterest';
        }

        me.newExercise = function () {
            window.location.href = "/em/Administration/Transactions/Index#/Transactions/EquityTransactions/NewTransaction";
        }


        me.viewTransactions = function () {
            if ($scope.selectedGrants.length > 0) {
                me.storage["grant_ids"] = _.pluck($scope.selectedGrants, "id");
                me.justAddedGrantIdsToStorage = true;
            }
            window.location.href = "/em/Administration/Transactions/Index";
        }

        // action list to be passed into the list page directive
        me.actionList = [
            {
                displayName: 'NEW GRANT',
                action: me.createGrant,
                safeForReadOnly: false,
                hide: me.grantService.isGroupMasked(AccessRestrictionGroupComponents.GrantActionNewGrant)
            },
            {
                displayName: 'DELETE SELECTED',
                action: me.deleteGrant,
                safeForReadOnly: false,
                hide: me.grantService.isGroupMasked(AccessRestrictionGroupComponents.GrantActionDeleteSelected)
            },
            {
                displayName: 'ACTIVATE ALL PENDING',
                action: me.executeActivateAllPendings,
                safeForReadOnly: false,
                hide: me.grantService.isGroupMasked(AccessRestrictionGroupComponents.GrantActionActivateGrant)
            },
            {
                displayName: 'ACTIVATE SELECTED PENDING',
                action: me.activateSelectedPendings,
                safeForReadOnly: false,
                hide: me.grantService.isGroupMasked(AccessRestrictionGroupComponents.GrantActionActivateGrant)
            },
            {
                displayName: "NEW OPTION EXERCISE",
                action: me.newExercise,
                safeForReadOnly: false,
                hide: me.readonlyMenu
            },
            {
                displayName: 'PROCESS RS EVENTS',
                action: me.viewProcessRSEvents,
                safeForReadOnly: false,
                hide: me.readonlyMenu || me.grantService.isGroupMasked(AccessRestrictionGroupComponents.GrantActionProcessRSEvent)
            },
            {
                displayName: 'PROCESS PERFORMANCE EVENTS',
                action: me.processPerformanceEvents,
                safeForReadOnly: false,
                hide: me.readonlyMenu || me.grantService.isGroupMasked(AccessRestrictionGroupComponents.GrantActionPerformPerformanceEvent)
            },
            {
                displayName: 'NEW PIU EVENT',
                action: me.viewProcessPiuEvents,
                safeForReadOnly: false,
                hide: me.readonlyMenu || !me.showPIU || me.grantService.isGroupMasked(AccessRestrictionGroupComponents.GrantActionNewPIUEvent)
            },
            {
                displayName: "VIEW PARTICIPANT RECORD",
                action: me.viewRelatedParticipant,
                disabled: true
            },
            {
                displayName: "VIEW TRANSACTIONS",
                action: me.viewTransactions
            },
            {
                displayName: "TRANSFER",
                action: me.transferGrant,
                disabled: true,
                hide: !grantService.isGrantTransferEnabled || me.grantService.isGroupMasked(AccessRestrictionGroupComponents.GrantTransfer)
            }


        ];

        // the grid will use this url and tack on the "id" property of the row entity on the end to get to a detail page
        // the MVC controller will serve the appropriate view based on grant or award
        me.detailRelativeUrl = '/em/Administration/Grants/Detail/';
        me.pageSource = 'award';

        me.dataPager = getDataPager();
        me.dataAsOfDate = new Date();
        function getDataPager() {
            return function (pageSize, pageNum, asOfDate, filters, sort, loadAll) {
                var deferredValue = $q.defer();

                if (angular.isUndefined(asOfDate)) {
                    if (angular.isUndefined(me.dataAsOfDate)) {
                        asOfDate = new Date();
                    } else {
                        asOfDate = me.dataAsOfDate;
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
                var equityHolderIds = me.storage["participant_ids"];
                if (equityHolderIds && equityHolderIds.length > 0) {
                    filters["equityHolderId"] = equityHolderIds;
                }
                if (me.storage["grant_ids"] && me.storage["grant_ids"].length > 0) {
                    filters["id"] = me.storage["grant_ids"];
                }

                // reset the loaded grants and awards count if we're on the first page... we can go back to first page if the sort changes.
                if (pageNum == 1) {
                    me.grantsLoaded = me.awardsLoaded = 0;
                }
                var grantDataPromise = me.gateway.getAllGrantsList(pageSize, me.grantsLoaded, me.awardsLoaded, asOfDate, filters, sort, loadAll);
                grantDataPromise.then(function (result) {
                    result.data.forEach(function (row) {
                        if (["ISO", "NQSO", "PNQ", "CSAR", "SSAR"].indexOf(row.awardType) >= 0) {
                            me.grantsLoaded += 1;
                        } else {
                            me.awardsLoaded += 1;
                        }

                        // can't use the friendlyBoolFilter here because sometimes the columns are blank (which the filter equivalates to 'NO" but we need to show up blank)
                        if (typeof row.releaseAtTermination === "boolean" && row.releaseAtTermination) {
                            row.releaseAtTermination = "Yes";
                        } else if (typeof row.releaseAtTermination === "boolean" && !row.releaseAtTermination) {
                            row.releaseAtTermination = "No";
                        }
                    });
                    result.data.forEach(function (row) {
                        if(row.isHybridModel === true && me.grantService.isHybridModelEnabled) {
                            switch(row.awardType) {
                                case "CPSUB":
                                    row.awardType = "CPSUH";
                                    break;
                                case "PSSB":
                                    row.awardType = "PSSH";
                                    break;
                                case "PSUB":
                                    row.awardType = "PSUH";
                                    break;
                                default:
                                    return row.awardType;
                            }
                        }
                    });
                    deferredValue.resolve(result);
                });

                return deferredValue.promise;
            }
        }

        var defer = $q.defer();
        var filterOptionsObj = [];
        filterOptionsObj.push({ id: 'opted83bElection', value: ['Yes', 'No'] });
        filterOptionsObj.push({ id: 'planProvisionOverride.allowEarlyExercise', value: ['Yes', 'No'] });
        filterOptionsObj.push({ id: 'planProvisionOverride.requireExerciseApproval', value: ['Yes', 'No'] });
        filterOptionsObj.push({
            id: "awardType",
            value: me.awardTypes
        });

        filterOptionsObj.push({ id: "grantStatus", value: ["Active", "Inactive", "Pending", "Repriced"] });
        filterOptionsObj.push({ id: "doNotExpense", value: ['Yes', 'No'] });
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
        me.serverFilters = defer.promise;
        // column definitions to be passed into the list page directive
        me.columnDefs = [
            // visible
            { field: 'equityHolder.displayName', displayName: 'NAME', visible: true },
            { field: 'equityHolder.equityHolderCode', displayName: 'PARTICIPANT ID', visible: true },
            { field: 'prefix', displayName: 'PREFIX', visible: false },
            { field: 'awardNumber', displayName: 'GRANT NUMBER', visible: true },
            { field: 'suffix', displayName: 'SUFFIX', visible: false },
            { field: 'awardType', displayName: 'GRANT TYPE', visible: true, filter: { type: 'select' } },
            { field: 'grantDate', displayName: 'GRANT DATE', visible: true, cellFilter: "companyDate", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', sort: { direction: uiGridConstants.DESC } },
            { field: 'grantPriceInput.value', displayName: 'GRANT PRICE INPUT', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency | suffix:(row.entity.grantPriceInput.currency || entity.grantPriceInput.currency)', filterCellFiltered: true },
            { field: 'grantPriceInput.currency', displayName: 'GRANT PRICE INPUT CURRENCY', visible: false, }, // for export
            { field: 'grantPrice', displayName: 'GRANT PRICE', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency | suffix:(row.entity.stockExchangeCurrency || entity.stockExchangeCurrency)', filterCellFiltered: true },
            { field: 'stockExchangeCurrency', displayName: 'GRANT PRICE CURRENCY', visible: false, }, // for export
            { field: 'grantStatus', displayName: 'GRANT STATUS', visible: true, filter: { type: 'select' } },
            { field: 'sharesGranted', displayName: 'SHARES GRANTED', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: me.grantService.formatShareNumber() },
            { field: 'transferIn', displayName: 'TRANSFER IN', visible: false, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: me.grantService.formatShareNumber() },
            { field: 'transferOut', displayName: 'TRANSFER OUT', visible: false, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: me.grantService.formatShareNumber() },
            { field: 'planName', displayName: 'PLAN', visible: true, type: 'text' },
            { field: 'tickerSymbol', displayName: 'TICKER SYMBOL', visible: true, type: 'text' },
            { field: 'sharesVested', displayName: 'SHARES VESTED', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: me.grantService.formatShareNumber() },
            { field: 'exercisedShares', displayName: 'OPTIONS EXERCISED', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: me.grantService.formatShareNumber() },
            { field: 'sharesReleased', displayName: 'SHARES RELEASED', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: me.grantService.formatShareNumber() },
            { field: 'cancelledShares', displayName: 'OPTIONS / SHARES CANCELLED', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: me.grantService.formatShareNumber() },
            { field: 'unvestedShares', displayName: 'UNVESTED BALANCE', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: me.grantService.formatShareNumber() }, // number of shares granted - sharebalance, 
            { field: 'shareBalance', displayName: 'OUTSTANDING', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: me.grantService.formatShareNumber() },
            { field: 'exercisableShares', displayName: 'EXERCISABLE SHARES', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: me.grantService.formatShareNumber() }, //Exercisable Shares Vested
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
            { field: 'cancelledShares', displayName: 'CANCELLED SHARES', visible: false, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: me.grantService.formatShareNumber() },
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
            { field: 'targetSharesGranted', displayName: 'TARGET SHARES GRANTED', visible: false, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: me.grantService.formatShareNumber() },
            { field: 'incrementalShares', displayName: 'INCREMENTAL SHARES', visible: false, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: me.grantService.formatShareNumber() },
            { field: 'actualSharesEarned', displayName: 'ACTUAL SHARES EARNED', visible: false, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: me.grantService.formatShareNumber() },
            { field: 'piuVestingType', displayName: 'PIU VESTING TYPE', visible: false },
            { field: 'piuDistributionMethod', displayName: 'PIU DISTRIBUTION METHOD', visible: false, type: 'number' },
            { field: 'piuSharesRepurchased', displayName: 'PIU SHARES REPURCHASED', visible: false, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: me.grantService.formatShareNumber() },
            { field: 'vestingTemplateName', displayName: 'VESTING SCHEDULE NAME', visible: false },
            { field: 'exerciseExpirationDate', displayName: 'EXERCISE EXPIRATION DATE', visible: false, cellFilter: "companyDate", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' }
        ] as uiGrid.IColumnDef[];

        if (me.localStorage.grantTransfersEnabled) {
            me.columnDefs.push({ 
                cellClass: 'grid-align-number-right',
                cellFilter: me.grantService.formatShareNumber(),
                displayName: 'VESTED UNRELEASED',
                enableSorting: false,
                field: 'vestedUnreleased',
                headerCellClass: 'grid-align-number-right-header',
                name: 'vestedUnreleased',
                type: 'number'
            });
        }
        
        if (me.localStorage.enablePeriodEndClose) {
            me.columnDefs.push({ field: 'doNotExpense', displayName: 'DO NOT EXPENSE', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true });
        }
        // When multi-currency is off, take out related columns.
        if (!grantService.isMultiCurrencyEnabled) {
            const columnDefs = me.columnDefs as uiGrid.IColumnDef[];
            ['grantPriceInput.value', 'grantPriceInput.currency', 'stockExchangeCurrency'].forEach(c => {
                const idx = columnDefs.findIndex(x => x.field === c);
                if (idx >= 0) columnDefs.splice(idx, 1);
            });
        }

        // Check for Masked Columns and remove them.
        if (grantService.isComponentMasked('f_OWNER NAME') || grantService.isComponentMasked('f_FIRST NAME') || grantService.isComponentMasked('f_MIDDLE NAME') || grantService.isComponentMasked('f_LAST NAME')) {
            const columnDefs = me.columnDefs as uiGrid.IColumnDef[];
            const idx = columnDefs.findIndex(x => x.field === 'equityHolder.displayName');
            if (idx >= 0) columnDefs.splice(idx, 1);
        }

        if (grantService.isComponentMasked('f_PARTICIPANT ID')) {
            const columnDefs = me.columnDefs as uiGrid.IColumnDef[];
            const idx = columnDefs.findIndex(x => x.field === 'equityHolder.equityHolderCode');
            if (idx >= 0) columnDefs.splice(idx, 1);
        }

        if (!grantService.isGrantTransferEnabled) {
            const columnDefs = me.columnDefs as uiGrid.IColumnDef[];
            const idxIn = columnDefs.findIndex(x => x.field === 'transferIn');
            if (idxIn >= 0) columnDefs.splice(idxIn, 1);

            const idxOut = columnDefs.findIndex(x => x.field === 'transferOut');
            if (idxOut >= 0) columnDefs.splice(idxOut, 1);
        }

        $scope.$watch('selectedGrants', function () {
            me.actionList.forEach(function (item) {
                if (item.displayName === 'DELETE SELECTED') {
                    item.disabled = $scope.selectedGrants.length === 0 || $scope.selectedGrants.some(function (element) {
                        return element.awardType === "ISO" && element.relatedISOSplitGrantPresent && !$scope.selectedGrants.find(x => x.id === element.isO422ID);
                    });
                }
                if (item.displayName === 'ACTIVATE SELECTED PENDING' || item.displayName === 'TRANSFER') {
                    item.disabled = $scope.selectedGrants.length === 0;
                }
                if (item.displayName === "VIEW PARTICIPANT RECORD") {
                    item.disabled = $scope.selectedGrants.length !== 1;
                }
            });
        });

        window.onbeforeunload = clearStorage;
        function clearStorage() {
            if (!me.justAddedEquityHolderIdsToStorage) {
                $sessionStorage["participant_ids"] = null;
            }
            if (!me.justAddedGrantIdsToStorage) {
                $sessionStorage["grant_ids"] = null;
            }
            $sessionStorage.$apply();
        }
        $scope.$on("filtersChanged",
            function () {
                me.isLoaded = false;
                me.dataPager = getDataPager();
                $timeout(function () {
                    me.isLoaded = true;
                });
            });
    }

})();
