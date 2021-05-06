(function () {
    "use strict";

    angular.module("admin.transactions").controller("adminTransactionsLongSharesController", ctrlFn);
    ctrlFn.$inject = ["$state", "transactionSvc", "uiAlertsService", "$confirm", "$q", "$scope", "$uibModal", "downloadFileSvc", "$localStorage", "roleEnum", "customModalTemplateProvider"];

    function ctrlFn($state, transactionSvc, uiAlertsService, $confirm, $q, $scope, $uibModal: ng.ui.bootstrap.IModalService, downloadFileSvc, $localStorage: LocalStorageService, roleEnum, customModalTemplateProvider: util.interfaces.ICustomModalTemplateProvider) {
        type createDepositType = 'all' | 'selected';
        const localStorage = $localStorage.userProfileLocal as UserProfileLocalStorage;
        const _isNewAdvisorRole = localStorage.roleId === roleEnum.NewAdvisor;
        this.pageName = "Long Shares";
        this.transactionSvc = transactionSvc;
        this.downloadFileSvc = downloadFileSvc;
        this.selectedLongShares = [];
        this.allLotIdsWithCreatedStatus = [];
        this.countSTcSellAll = 0;
        this.spinnerStatus = { active: false };
        this.transactionSvc.isInitialized.initialized = false;
        this.$uibModal = $uibModal;

        this.columnDefs = [
            { field: "id", displayName: "LOT ID", visible: false },
            { field: "equityholdercode", displayName: "PARTICIPANT ID", visible: true },
            { field: "name", displayName: "NAME", visible: true },
            { field: "numberofshares", displayName: "SHARES HELD", visible: true, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.transactionSvc.formatShareNumber() },
            { field: "sharessold", displayName: "SHARES SOLD", visible: true, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.transactionSvc.formatShareNumber() },
            { field: "availableshares", displayName: "SHARES OUTSTANDING", visible: true, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.transactionSvc.formatShareNumber() },
            { field: "costbasis", displayName: "COST BASIS", visible: true, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency' },
            { field: "lotdate", displayName: "ISSUE DATE", visible: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date' },
            { field: "status", displayName: "STATUS", visible: true, filter: { type: 'select' } },
            { field: "sourceevent", displayName: "SOURCE TYPE", visible: true, filter: { type: 'select' } },
            { field: "sourceid", displayName: "SOURCE ID", visible: true },
            { field: "granttype", displayName: "GRANT TYPE", visible: true, filter: { type: 'select' } },
            { field: "taxpaymentmethod", displayName: "TAX PAYMENT METHOD", visible: true, filter: { type: 'select' } },
            { field: "grantpricepaymentmethod", displayName: "GRANT PAYMENT METHOD", visible: true, filter: { type: 'select' } },
            { field: "securityname", displayName: "UNDERLYING SECURITY", visible: false }
        ];

        this.deleteSelected = () => {

            $confirm(
                { text: 'Deleting the selected lot(s) cannot be reversed. Continue?' },
                { size: 'sm' })
                .then(() => {
                    this.spinnerStatus.active = true;
                    uiAlertsService.clearAlerts();
                    uiAlertsService.addNewAlert({
                        type: "info",
                        message: "Deleting " + this.selectedLongShares.length + " lot(s)..."
                    });

                    const deletePromises = [];
                    this.selectedLongShares.forEach(ls => {
                        deletePromises.push(transactionSvc.deleteLots(ls.id));
                    });

                    $q.all(deletePromises).then(results =>  {

                        uiAlertsService.clearAlerts();
                        let deletedCount = 0;
                        results.forEach(result => {
                            if (result.successful) {
                                deletedCount += 1;
                            }
                        });
                        const alert = deletedCount === results.length
                            ? {
                                type: "success",
                                message: "Successfully deleted the selected lot(s)."
                            }
                            : {
                                type: "warning",
                                message: "Unable to delete all selected lot(s)."
                            };
                        uiAlertsService.addNewAlert(alert);
                        this.spinnerStatus.active = false;
                        this.callingDataPagerDirFn();
                    });
                });
        };

        this.isNewAdvisorRole = () => {
            return _isNewAdvisorRole;
        };

        this.pushSelectedToBroker = () => {

            const lotids = [] as number[];
            this.selectedLongShares.forEach(row => {
                lotids.push(row.id);
            });
            this.createSharesDepositRequest(lotids, 'selected');
        };

        this.pushAllToBroker = () => {

            this.createSharesDepositRequest(this.allLotIdsWithCreatedStatus, 'all');
        };

        this.createSharesDepositRequest = (lotIds: number[], depositType: createDepositType) => {

            $confirm(
                {
                    text: `All tax updates should be completed and reviewed prior to pressing OK below. <br /><br /> \
                           <em> <strong>Warning:</strong> Creating shares deposit request for the selected lot(s) cannot be reversed. Continue?</em>` },
                { size: 'sm', template: customModalTemplateProvider.template })
                .then(() => {
                    this.spinnerStatus.active = true;
                    uiAlertsService.clearAlerts();
                    uiAlertsService.addNewAlert({
                        type: "info",
                        message: "Creating shares deposit request " + this.selectedLongShares.length + " lot(s)..."
                    });

                    const promise = this.transactionSvc.getMaretCloseWithOffset();
                    promise.then(closeResult => {
                        let marketCloseUtc = new Date();
                        if (closeResult && closeResult.data && closeResult.data.value) {
                            marketCloseUtc = new Date(closeResult.data.value);
                        }
                        return marketCloseUtc;
                    }).catch(() => {
                        //suppress error message
                    }).then(marketCloseUtc => {
                        if (marketCloseUtc === undefined) {
                            const marketTime = new Date();
                            marketCloseUtc = new Date(marketTime.getTime() + marketTime.getTimezoneOffset() * 60 * 1000);
                        }
                        const currentTime = new Date();
                        const currentTimeUtc = new Date(currentTime.getTime() + currentTime.getTimezoneOffset() * 60 * 1000);
                        const showModal = currentTimeUtc > marketCloseUtc &&
                            (depositType === 'selected' && this.selectedLongShares.some(item => ['STC', 'PROCEEDS'].indexOf(item.taxpaymentmethod) >= 0) ||
                                (depositType === 'all' && (this.countSTcSellAll || 0) > 0));

                        if (showModal) {

                            this.$uibModal.open({
                                controllerAs: 'ctrl',
                                controller: 'longsharesTransactionRsSaleBatchModalNotification',
                                templateUrl: '/EM/Areas/Administration/Angular/Transactions/admin.transactions.modal.longshares.batch.notification.html',
                                size: 'sm'
                            });
                        }
                        const sharesDepositPromises = [];
                        sharesDepositPromises.push(transactionSvc.createSharesDepositRequest(lotIds));

                        $q.all(sharesDepositPromises).then(result => {

                            const recordCount = (result !== null) ? result[0].recordsChanged : 0;
                            const alert = recordCount === lotIds.length
                                ? {
                                    type: "success",
                                    message: "Successfully created shares deposit for the selected lot(s)."
                                }
                                : {
                                    type: "warning",
                                    message: "Unable to create shares deposit for all the selected lot(s)."
                                };

                            uiAlertsService.clearAlerts();
                            uiAlertsService.addNewAlert(alert);
                            this.callingDataPagerDirFn();
                            this.spinnerStatus.active = false;
                            $state.reload();
                        }, err => {
                            uiAlertsService.clearAlerts(alert);
                            uiAlertsService.createErrorAlert(err);
                            this.spinnerStatus.active = false;
                        });

                    });
                });
        };

        this.setRefreshAfterDelFn = directiveFn => {
            this.callingDataPagerDirFn = directiveFn;
        };

        this.newManualLongShareOrder = () => {
            $state.go("Transactions.LongShares.NewTransaction");
        };

        this.actionList = [
            {
                displayName: 'Push Selected Created to Broker',
                action: this.pushSelectedToBroker,
                disabled: true,
                safeForReadOnly: false
            },
            {
                displayName: 'Push All Created to Broker',
                action: this.pushAllToBroker,
                safeForReadOnly: false
            },
            {
                displayName: "Delete Selected",
                action: this.deleteSelected,
                disabled: true,
                safeForReadOnly: false
            }
        ];

        if (this.isNewAdvisorRole()) {
            this.actionList.push({
                action: this.newManualLongShareOrder,
                disabled: !this.isNewAdvisorRole,
                displayName: "New Long Share Sale",
                safeForReadOnly: this.isNewAdvisorRole
            });
        }

        this.onclickfunc = rowEntity => {
            $state.go("Transactions.LongShares.Details", { id: rowEntity.id });
        };

        this.dataTransformer = data => {
            const newData = [];
            data.forEach(function (row) {
                newData.push(row);
            });
            return newData;
        };

        const dataPromise = this.transactionSvc.getLongSharesList();
        this.datasourcePromise = dataPromise;
        this.datasourcePromise.then(result => {

            result.data.forEach(item => {
                item.id = item.lotid;
                if (item.status !== "Created" || item.sourceevent === "OptionExercise" || item.isInBatch === true) {
                    item.isCheckboxRemoved = true;
                }
                else {
                    if (['STC', 'PROCEEDS'].indexOf(item.taxpaymentmethod) >= 0) {
                        this.countSTcSellAll++;
                    }
                    this.allLotIdsWithCreatedStatus.push(item.lotid);
                }
            });
            this.transactionSvc.isInitialized.initialized = true;
        });

        $scope.$watch(() => {
            return this.selectedLongShares;
        }, () => {

            this.actionList.forEach(item => {
                switch (item.displayName) {
                    case "PUSH SELECTED CREATED TO BROKER":
                        item.disabled = this.selectedLongShares.length === 0;
                        break;
                    case "DELETE SELECTED":
                        item.disabled = this.selectedLongShares.length === 0;
                        break;
                }
            });

            const exportIndex1 = _.findLastIndex(this.actionList, { displayName: "EXPORT SELECTED" });
            if (exportIndex1 > -1) {
                  this.actionList.splice(exportIndex1, 1);
            }
        });
    }
})();
