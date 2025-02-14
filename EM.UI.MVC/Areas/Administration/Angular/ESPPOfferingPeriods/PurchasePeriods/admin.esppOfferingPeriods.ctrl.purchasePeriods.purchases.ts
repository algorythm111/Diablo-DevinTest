(function () {

    'use strict';

    angular.module("admin.esppOfferingPeriods").controller("adminEOPPurchasePeriodsPurchasesController", ctrlFn);

    ctrlFn.$inject = ["adminEsppOfferingPeriodsService", "$q", "$uibModal", "uiAlertsService", "$state", "$scope",
        "$confirm", "$localStorage", "downloadFileSvc", "listpageSvc", "customModalTemplateProvider", "commonSvc"];

    function ctrlFn(adminEsppOfferingPeriodsService, $q, $uibModal, uiAlertsService, $state, $scope, $confirm, $localStorage, downloadFileSvc, listpageSvc, customModalTemplateProvider, commonSvc) {
        var vm = this;
        var profileStorage = $localStorage["userProfileLocal"];
        vm.readOnlyUser = Number(profileStorage["securityLevel"]) === 1;
        vm.esppReleaseDateLabelFlag = profileStorage["esppReleaseDateLabelFlag"];
        var settlementDateLabel = vm.esppReleaseDateLabelFlag ? "RELEASE DATE" : "SETTLEMENT DATE";
        vm.pageName = "Purchases";
        vm.offeringPeriodsSvc = adminEsppOfferingPeriodsService;
        vm.dataPager = getDataPager();
        vm.spinner = { active: false };
        vm.selectedRows = [];
        vm.allPurchaseData = [];
        vm.purchasesWithActiveLot = [];
        vm.unMaskedRows = {};
        vm.downloadFileSvc = downloadFileSvc;
        vm.listpageSvc = listpageSvc;

        //check to see if we should show or hide participant id for espp roles
        vm.eqhCodeVisible = vm.listpageSvc.EqhCodeVisible();

        vm.purchase = {};

        // custom filtering logic for currency
        vm.currencyFilter = function (searchTerm, cellValue) {
            return commonSvc.searchCurrency(searchTerm, cellValue);
        };

        vm.columnDefs = [
            { field: "approved", displayName: "APPROVED", visible: true },
            { field: "displayName", displayName: "PARTICIPANT NAME", visible: true, maskColumns: "f_FIRST NAME|f_OWNER NAME|f_MIDDLE NAME|f_LAST NAME" },
            { field: "equityholderCode", displayName: "PARTICIPANT ID", visible: true, maskColumns: "f_PARTICIPANT ID" },
            { field: "purchaseDate", displayName: "INITIAL ELECTION DATE", visible: true, cellFilter: 'datetimeformat', filterCellFiltered: true, type: "date", cellClass: "grid-align-center" },
            { field: "totalContributionsCollected", displayName: "TOTAL CONTRIBUTIONS", visible: true, type: "number", cellClass: "grid-align-number-right", headerCellClass: "grid-align-number-right-header", filterCellFiltered: true, cellFilter: "customCurrency | suffix:(row.entity.planSecurityCurrency || entity.planSecurityCurrency)", filter: { condition: vm.currencyFilter } },
            { field: "transactionShares", displayName: "TRANSACTION SHARES", visible: true, type: "number", cellClass: "grid-align-number-right", headerCellClass: "grid-align-number-right-header", cellFilter: "number" },
            { field: "purchasePrice", displayName: "PURCHASE PRICE", visible: true, type: "number", cellClass: "grid-align-number-right", headerCellClass: "grid-align-number-right-header", filterCellFiltered: true, cellFilter: "customCurrency | suffix:(row.entity.planSecurityCurrency || entity.planSecurityCurrency)", filter: { condition: vm.currencyFilter } },
            { field: "grantDate", displayName: "GRANT DATE", visible: true, cellFilter: 'datetimeformat', filterCellFiltered: true, type: "date", cellClass: "grid-align-center" },
            { field: "grantDateFairMarketValue", displayName: "GRANT DATE FMV", visible: true, type: "number", cellClass: "grid-align-number-right", headerCellClass: "grid-align-number-right-header", filterCellFiltered: true, cellFilter: "customCurrency | suffix:(row.entity.planSecurityCurrency || entity.planSecurityCurrency)", filter: { condition: vm.currencyFilter } },
            { field: "purchaseDate", displayName: "PURCHASE DATE", visible: true, cellFilter: 'datetimeformat', filterCellFiltered: true, type: "date", cellClass: "grid-align-center" },
            { field: "purchaseDateFmv", displayName: "PURCHASE DATE FMV", visible: true, type: "number", cellClass: "grid-align-number-right", headerCellClass: "grid-align-number-right-header", filterCellFiltered: true, cellFilter: "customCurrency | suffix:(row.entity.planSecurityCurrency || entity.planSecurityCurrency)", filter: { condition: vm.currencyFilter } },
            { field: "purchaseTotal", displayName: "PURCHASE TOTAL", visible: true, type: "number", cellClass: "grid-align-number-right", headerCellClass: "grid-align-number-right-header", filterCellFiltered: true, cellFilter: "customCurrency | suffix:(row.entity.planSecurityCurrency || entity.planSecurityCurrency)", filter: { condition: vm.currencyFilter } },
            { field: "valueAsOfGrantDate", displayName: "VALUE AS OF GRANT DATE", visible: true, cellClass: "grid-align-number-right", headerCellClass: "grid-align-number-right-header", filterCellFiltered: true, cellFilter: "customCurrency | suffix:(row.entity.planSecurityCurrency || entity.planSecurityCurrency)", filter: { condition: vm.currencyFilter } },
            { field: "limitResidual", displayName: "LIMIT RESIDUAL", visible: true, type: "number", cellClass: "grid-align-number-right", headerCellClass: "grid-align-number-right-header", filterCellFiltered: true, cellFilter: "customCurrency | suffix:(row.entity.planSecurityCurrency || entity.planSecurityCurrency)", filter: { condition: vm.currencyFilter } },
            { field: "fractionResidual", displayName: "FRACTIONAL RESIDUAL", visible: true, type: "number", cellClass: "grid-align-number-right", headerCellClass: "grid-align-number-right-header", filterCellFiltered: true, cellFilter: "customCurrency | suffix:(row.entity.planSecurityCurrency || entity.planSecurityCurrency)", filter: { condition: vm.currencyFilter } },
            { field: "carryForwardResidual", displayName: "CARRY FORWARD RESIDUAL", visible: true, type: "number", cellClass: "grid-align-number-right", headerCellClass: "grid-align-number-right-header", filterCellFiltered: true, cellFilter: "customCurrency | suffix:(row.entity.planSecurityCurrency || entity.planSecurityCurrency)", filter: { condition: vm.currencyFilter } },
            { field: "settlementDate", displayName: settlementDateLabel, visible: true, cellFilter: 'datetimeformat', filterCellFiltered: true, type: "date", cellClass: "grid-align-center" },
            { field: "masterPurchaseId", displayName: "MASTER PURCHASE ID", visible: true, headerCellClass: "grid-align-number-right-header", cellClass: "grid-align-right" },
            { field: "reason", displayName: "REASON", visible: true }
            , { field: "qualified423Plan", displayName: "QUALIFIED 423", visible: true, cellClass: "grid-align-center" }
            , { field: "payrollSiteId", displayName: "PAYROLL SITE ID", visible: false }
            , { field: "payrollLocation", displayName: "PAYROLL LOCATION", visible: false }
            , { field: "prevCarryForward", displayName: "PREVIOUS CARRY FORWARD", visible: true, type: "number", cellClass: "grid-align-number-right", headerCellClass: "grid-align-number-right-header", filterCellFiltered: true, cellFilter: "customCurrency | suffix:(row.entity.planSecurityCurrency || entity.planSecurityCurrency)", filter: { condition: vm.currencyFilter } }
            , { field: "currentContribUsed", displayName: "CURRENT CONTRIBUTIONS USED", visible: true, type: "number", cellClass: "grid-align-number-right", headerCellClass: "grid-align-number-right-header", filterCellFiltered: true, cellFilter: "customCurrency | suffix:(row.entity.planSecurityCurrency || entity.planSecurityCurrency)", filter: { condition: vm.currencyFilter } },
            { field: "planSecurityCurrency", displayName: "PURCHASE CURRENCY", visible: false, type: "string" },
        ];

        // When multi-currency is off, take out related column
        if (!vm.offeringPeriodsSvc.getIsMulticurrencyEnabled()) {
            const columnDefs = vm.columnDefs as uiGrid.IColumnDef[];
            const planSecurityCurrencyDef = columnDefs.findIndex(x => x.field === 'planSecurityCurrency');
            if (planSecurityCurrencyDef >= 0) columnDefs.splice(planSecurityCurrencyDef, 1);
        }
        vm.showParticipantId = function () {
            vm.selectedRows.forEach(function (item) {
                item.equityholderCode = item.equityholderCodeActual;
                vm.unMaskedRows[item.equityholderCode]=true;
            });
        };

        vm.isLongSharesEnabled = function () {
            return typeof $localStorage.userProfileLocal.enableLongShares === "boolean" &&
                $localStorage.userProfileLocal.enableLongShares;
        };

        vm.dataTransformer = function (data) {
            data.forEach(function (item) {
                if (item.approved === "Yes") {
                    var hasActiveLotsPromise = vm.offeringPeriodsSvc.hasActiveLots(item.equityholderId, item.id);
                    hasActiveLotsPromise.then(function (result) {
                        if (result.value === true) {
                            vm.purchasesWithActiveLot.push(item.id);
                        }
                    });
                }
            });
            return data;
        };

        vm.hasActiveLots = function (id) {
            if (vm.purchasesWithActiveLot.indexOf(id) >= 0) {
                uiAlertsService.clearAlerts();
                uiAlertsService.addNewAlert({
                    type: 'warning',
                    message: 'Some purchase(s) is assoicated with queued, pending or active long shares lots.  The lots must be deleted first to complete this action.'
                });
                return true;
            } else {
                return false;
            }
        };

        vm.beforeDeleteSelected = function () {
            var proceed = true;
            for (var i = 0; i < vm.selectedRows.length; i++) {
                var item = vm.selectedRows[i];
                if (item.approved === "Yes" && vm.hasActiveLots(item.id) === true) {
                    proceed = false;
                    break;
                }
            }
            if (proceed) {
                deleteSelectedPurchases();
            }
        };

        vm.beforeDeleteEntirePurchase = function () {
            var proceed = true;
            for (var i = 0; i < vm.allPurchaseData.length; i++) {
                var item = vm.allPurchaseData[i];
                if (item.approved === "Yes" && vm.hasActiveLots(item.id) === true) {
                    proceed = false;
                    break;
                }
            }
            if (proceed) {
                deleteEntirePurchase();
            }
        };

        vm.preApprovePurchase = function () {
            if (vm.isLongSharesEnabled()) {
                $confirm({
                    text: "Share lots will be created. Lots must be pushed to broker for allocation to participants' accounts. <br /><br /> "
                        + "<em><strong>Warning:</strong> Lots that are not pushed will result in shares not being made available to the participant(s). Do you want to approve selected purchase(s)?</em>"
                },
                    { size: "sm", template: customModalTemplateProvider.template })
                    .then(function () {
                        approvePurchase(null);
                    });
            } else {
                approvePurchase(null);
            }
        };
        vm.preApproveSelectedPurchase = function () {
            var confirmMessage = "Do you want to approve selected purchase(s)?";
            if (vm.isLongSharesEnabled()) {
                confirmMessage = "Share lots will be created. Lots must be pushed to broker for allocation to participants' accounts. <br /><br /> "
                    + "<em><strong>Warning:</strong> Lots that are not pushed will result in shares not being made available to the participant(s). Do you want to approve selected purchase(s)?</em>";
            }
            $confirm({ text: confirmMessage }, { size: "sm", template: customModalTemplateProvider.template })
                .then(function () {
                    uiAlertsService.clearAlerts();
                    vm.spinner.active = true;

                    var alert = { type: 'info', message: 'Approving ' + vm.selectedRows.length + ' Purchases...' };
                    uiAlertsService.addNewAlert(alert);
                    var equityholderIds = _.pluck(vm.selectedRows, 'equityholderId');
                    approvePurchase(equityholderIds);
                });
        };

        vm.actionList = [
            {
                displayName: "PREVIEW PURCHASE",
                action: goPurchaseDetails,
                safeForReadOnly: true
            },
            {
                displayName: "APPROVE ENTIRE PURCHASE",
                action: vm.preApprovePurchase,
                disabled: true,
                safeForReadOnly: false
            },
            {
                displayName: "APPROVE SELECTED PURCHASE",
                action: vm.preApproveSelectedPurchase,
                disabled: true,
                safeForReadOnly: false
            },
            {
                displayName: "DELETE SELECTED",
                action: vm.beforeDeleteSelected,
                safeForReadOnly: false
            },
            {
                displayName: "DELETE ENTIRE PURCHASE",
                action: vm.beforeDeleteEntirePurchase,
                safeForReadOnly: false,
                disabled: true
            },
            {
                displayName: "Reveal Participant ID",
                action: vm.showParticipantId,
                hide: vm.eqhCodeVisible,
                disabled: true
            }
        ];
        vm.spinner.active = true;
        if (vm.readOnlyUser == false)
        {
            var proceedPurchasePromise = vm.offeringPeriodsSvc.getCanProceedWithPurchase(vm.offeringPeriodsSvc.selectedOfferingPeriodId, vm.offeringPeriodsSvc.selectedPurchasePeriodId);
            proceedPurchasePromise.then(function (result) {
                vm.offeringPeriodsSvc.proceedPurchasePromise = result.value;
                if (vm.offeringPeriodsSvc.proceedPurchasePromise === "-1")
                {
                    uiAlertsService.clearAlerts();
                    var alert = {} as IAlert;
                    alert.message = "Please create upcoming offering period (with enrollment period) to complete the purchase";
                    alert.type = "warning";
                    vm.offeringPeriodsSvc.approvePurchase = false;
                    uiAlertsService.addNewAlert(alert);
                }
                if (vm.offeringPeriodsSvc.proceedPurchasePromise === "-2") {
                    uiAlertsService.clearAlerts();
                    var alert = {} as IAlert;
                    alert.message = "There is a reset of the offering period. Please create an offering period (with enrollment period) after the purchase date to complete the purchase.";
                    alert.type = "warning";
                    vm.offeringPeriodsSvc.approvePurchase = false;
                    uiAlertsService.addNewAlert(alert);
                }
               // vm.spinner.active = false;
            });
            proceedPurchasePromise.catch(function (errors) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(errors);
            });
            proceedPurchasePromise.finally(function () {
              //  vm.spinner.active = false;
            });
        }
        if (angular.isDefined(vm.offeringPeriodsSvc.previewPurchase) && vm.offeringPeriodsSvc.approvePurchase && (vm.readOnlyUser == false)) {
            vm.actionList.forEach(function (action) {
                if (action.displayName === "APPROVE ENTIRE PURCHASE" || action.displayName === "APPROVE SELECTED PURCHASE") {
                    action.disabled = false;
                }
            });
        }
        vm.save = function () {

        };

        function getDataPager() {
            return function (pageSize, pageNum, asOfDate, filters, sort) {
                var deferredValue = $q.defer();
                if (angular.isUndefined(filters) || filters === null) {
                    filters = {}
                }
                var includetemptable = 0;
                if (angular.isDefined(vm.offeringPeriodsSvc.previewPurchase) && vm.offeringPeriodsSvc.previewPurchase != null) {
                    includetemptable = 1;
                }
                var promise = vm.offeringPeriodsSvc.getPurchases(vm.offeringPeriodsSvc.selectedOfferingPeriodId, vm.offeringPeriodsSvc.selectedPurchasePeriodId, includetemptable, pageSize, pageNum, filters, sort);
                promise.then(function (result) {
                    var dataList = [];
                    var dataresult = {};
                    ////preview popup is closed this path is invoked and the preview result set is passed to this screen.
                    //if (angular.isDefined(vm.offeringPeriodsSvc.previewPurchase) && vm.offeringPeriodsSvc.previewPurchase != null) {
                    //    dataList = vm.offeringPeriodsSvc.previewPurchase.data;
                    //    dataresult = vm.offeringPeriodsSvc.previewPurchase;
                    //    vm.offeringPeriodsSvc.previewPurchase = null;
                    //}
                    //// when the pageload happens this path is invoked 
                    //else {
                    //    dataList = result.data;
                    //    dataresult = result;
                    //    deferredValue.resolve(result);
                    //}
                    dataList = result.data;
                    dataresult = result;
                    vm.allPurchaseData = dataList;

                    var containsApprovedpurchase = 0;
                    dataList.forEach(function (item) {
                        item.planSecurityCurrency = vm.offeringPeriodsSvc.getIsMulticurrencyEnabled() ? vm.offeringPeriodsSvc.planSecurityCurrency : "";
                        if (item.approved == "Yes") {
                            containsApprovedpurchase = 1;
                        }
                        if (item.approved == "Total") { item.isCheckboxRemoved = true; }
                        else { item.isCheckboxRemoved = false; }

                        // hide participant ID if flag is set
                        if (!vm.eqhCodeVisible) {
                            item.equityholderCodeActual = item.equityholderCode;
                            item.equityholderCode = vm.listpageSvc.EqhBuffer;

                            var itemfound = vm.unMaskedRows[item.equityholderCodeActual];

                            if (itemfound) {
                                item.equityholderCode = item.equityholderCodeActual;
                            }
                        }


                    });
                    if (containsApprovedpurchase == 1)
                    {
                        vm.actionList.forEach(function (action) {
                            if (action.displayName === "DELETE ENTIRE PURCHASE") {
                                action.disabled = false;
                            }
                        });
                    }

                    deferredValue.resolve(dataresult);
                });
                return deferredValue.promise;
            }
        }

        function approvePurchase(equityholderIds) {
            uiAlertsService.clearAlerts();
            vm.purchase = vm.offeringPeriodsSvc.previewPurchase;
            var promise = vm.offeringPeriodsSvc.createOrUpdatePurchases(vm.offeringPeriodsSvc.offeringPeriod.plan.planId,
                vm.offeringPeriodsSvc.selectedOfferingPeriodId,
                vm.offeringPeriodsSvc.selectedPurchasePeriodId,
                vm.offeringPeriodsSvc.purchaseDate,
                vm.offeringPeriodsSvc.purchasePrice,
                0, equityholderIds,
                vm.offeringPeriodsSvc.settlementDate);
            uiAlertsService.createSavingAlert();
            promise.then(function (result) {
                uiAlertsService.clearAlerts();
                var alert = {} as IAlert;
                alert.message = result.messages[0];
                alert.type = "success";
                vm.offeringPeriodsSvc.previewPurchase = null;
                vm.offeringPeriodsSvc.approvePurchase = false;
                uiAlertsService.addNewAlert(alert);
                $state.reload();
            });
            promise.catch(function (errors) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(errors);
            });
            promise.finally(function () {
                vm.spinner.active = false;
                vm.offeringPeriodsSvc.previewPurchase = null;
                vm.offeringPeriodsSvc.approvePurchase = false;
            });
        }
        function deleteEntirePurchase() {
            var confirmMessage = "Are you sure you want to delete the entire purchase?<br /><br /> <em><strong>Warning:</strong> Contributions entered after this purchase will be removed.</em>";
            if (vm.isLongSharesEnabled()) {
                confirmMessage = "Are you sure you want to delete the entire purchase?<br /><br /> <em><strong>Warning:</strong> Contributions entered, and long shares lots created after this purchase will be removed.</em>";
            }

            $confirm({ text: confirmMessage },
                { size: "sm", template: customModalTemplateProvider.template })
                .then(function () {
                    uiAlertsService.clearAlerts();
                    vm.spinner.active = true;
                    var promise = vm.offeringPeriodsSvc.deleteEntirePurchase(vm.offeringPeriodsSvc.selectedPurchasePeriodId);
                    promise.then(function (result) {
                        var alert = {} as IAlert;
                        alert.message = "Entire Purchase deleted successfully";
                        alert.type = "success";
                        uiAlertsService.addNewAlert(alert);
                        $state.reload();
                    });
                    promise.catch(function (errors) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createErrorAlert(errors);
                    });
                    promise.finally(function () {
                        vm.spinner.active = false;
                    });
                });
        }

        function goPurchaseDetails(rowEntity) {
            uiAlertsService.clearAlerts();
            var isCreatingNew = !angular.isDefined(rowEntity);

            var uibModalInsance = $uibModal.open({
                templateUrl: "/em/Areas/Administration/Angular/ESPPOfferingPeriods/PurchasePeriods/admin.esppOfferingPeriods.modal.purchaseDetails.html",
                controller: "adminEOPPurchaseDetailController",
                controllerAs: "ctrl",
                size: "sm",
                backdrop: 'static',
                keyboard: false,
                resolve: {
                    purchase: function () {
                        return angular.copy(rowEntity);
                    },
                    isCreatingNew: function () {
                        return isCreatingNew;
                    }
                }
            });

            uibModalInsance.result.then(function (result) {
                vm.offeringPeriodsSvc.previewPurchase = result;
                if (result.data.length > 1) {
                    if (vm.offeringPeriodsSvc.previewPurchase.data[0].approved == 'Total') {
                        var alert = {
                            type: 'success',
                            message: 'Preview of the purchase has been completed successfully.'
                        };
                        var q = new Date();
                        var m = q.getMonth() ;
                        var d = q.getDate();
                        var y = q.getFullYear();

                        var date = new Date(y, m, d);

                        if (vm.offeringPeriodsSvc.purchaseDate > date) {
                            if (vm.readOnlyUser == false)
                            {
                                alert.message =  alert.message + '  Purchase date is in the future, cannot approve/process purchase.';
                            }
                            vm.offeringPeriodsSvc.approvePurchase = false;
                        }
                        else {
                            if (vm.offeringPeriodsSvc.proceedPurchasePromise === "-1") {
                                alert.type = 'warning';
                                alert.message = alert.message + '  Please create upcoming offering period (with enrollment period) to complete the purchase';
                            }
                            else if (vm.offeringPeriodsSvc.proceedPurchasePromise === "-2") {
                                alert.type = 'warning';
                                alert.message = alert.message + '  There will be a reset of the offering period. Please create an offering period (with enrollment period) after the purchase date to complete the purchase.';
                            }
                            else
                            {
                                if (vm.readOnlyUser == false) {
                                    if (vm.offeringPeriodsSvc.proceedPurchasePromise === "1") {
                                        alert.message = alert.message + '  There will be a reset of the offering period. ' ;
                                    }
                                    alert.message = alert.message + '  Please approve the purchase to confirm';
                                    vm.offeringPeriodsSvc.approvePurchase = true;
                                }
                                else {
                                    vm.offeringPeriodsSvc.approvePurchase = false;
                                }

                            }
                        }

                        uiAlertsService.addNewAlert(alert);

                    }
                }
                else {
                    var alert = {
                        type: 'success',
                        message: 'No new Purchases to be made.'
                    };
                    uiAlertsService.addNewAlert(alert);
                }
                $state.reload();
            });
        }

        /*"deleteSelectedPurchases" function will be called when the link "Delete Selected" is clicked in Actions menu. */
        function deleteSelectedPurchases() {
            var confirmMessage = "Are you sure you want to delete the selected purchase(s)?<br /><br /> <em><strong>Warning:</strong> Contributions entered after this purchase will be removed.</em>";
            if (vm.isLongSharesEnabled()) {
                confirmMessage = "Are you sure you want to delete the selected purchase?<br /><br /> <em><strong>Warning:</strong> Contributions entered, and long shares lots created after this purchase will be removed.</em>";
            }
            $confirm({ text: confirmMessage },
                { size: "sm", template: customModalTemplateProvider.template })
                .then(function () {
                    uiAlertsService.clearAlerts();
                    vm.spinner.active = true;

                    var alert = {
                        type: 'info',
                        message: 'Deleting ' + vm.selectedRows.length + ' purchase(s)...'
                    }
                    var alert2 = {
                        type: 'danger',
                        message: ''
                    };
                    var alert3 = {
                        type: 'danger',
                        message: ''
                    };
                    var alert4 = {
                        type: 'danger',
                        message: ''
                    };
                    uiAlertsService.addNewAlert(alert);
                    vm.selectedRows.sort(function (a, b) { return b.id - a.id }); //sorting the selected rows by transaction id in descending order, so the most recent transaction is always picked up for deletion first
                    var purchaseTransactionIds = _.pluck(vm.selectedRows, 'id');

                    var promise = adminEsppOfferingPeriodsService.deletePurchaseTransactions(purchaseTransactionIds);

                    promise.then(function (result) {
                        var SD = "";
                        var RF = "";
                        var RP = "";
                        if (result.recordsChanged === vm.selectedRows.length) {
                            alert.type = 'success';
                            alert.message = 'Deleted ' + result.recordsChanged + ' purchase transactions.';
                        }
                        else {
                            alert.type = 'warning';
                            result.warnings.forEach(function (warning) {
                                var warningMsgs = warning.split('\n');
                                warningMsgs.sort();

                                warningMsgs.forEach(function (warningMsg) {
                                    if (warningMsg.indexOf("SD:") >= 0) {
                                        SD = SD + warningMsg.replace("SD:", "") + " , ";
                                    }
                                    if (warningMsg.indexOf("RF:") >= 0) {
                                        RF = RF + warningMsg.replace("RF:", "") + " , ";
                                    }
                                    if (warningMsg.indexOf("RP:") >= 0) {
                                        RP = RP + warningMsg.replace("RP:", "") + " , ";
                                    }
                                });
                            });

                            alert.type = "danger";
                            alert.message = "Unable to delete all the selected purchase(s).";
                            if (SD != "") {
                                alert2.message = "Unable to delete purchase(s) due to shares from this purchase being sold in a sales disposition:  " + SD.slice(0, -2) + ";";
                            }
                            if (RF != "") {
                                alert3.message = "Unable to delete purchase(s) for these participants due to residual contributions from this purchase being rolled forward and used for another purchase: " + RF.slice(0, -2) + ";";
                            }
                            if (RP != "") {
                                alert4.message = "Unable to delete purchases for these participants due to more recent purchases:  " + RP.slice(0, -2) + ";";
                            }

                        }

                        uiAlertsService.clearAlerts();
                        if (alert2.message !== '') {
                            uiAlertsService.addNewAlert(alert2);
                        }
                        if (alert3.message !== '') {
                            uiAlertsService.addNewAlert(alert3);
                        }
                        if (alert4.message !== '') {
                            uiAlertsService.addNewAlert(alert4);
                        }
                        if ((alert2.message == '') && (alert3.message == '') && (alert4.message == '')) {
                            uiAlertsService.addNewAlert(alert);
                        }
                        vm.spinner.active = false;
                        $state.reload();

                    }, function (err) {
                        uiAlertsService.clearAlerts(alert);
                        uiAlertsService.createErrorAlert(err);
                        vm.spinner.active = false;
                    });
                });
        };

        /*deleteSelected function is not used anymore when deleting individual purchases.  Instead "deleteSelectedPurchases" function will be called when the link "Delete Selected" is clicked in Actions menu.
         * "deleteSelectedPurchases" function will pass a list of transaction ids chosen for deletion instead of sending them one by one.
         * */
        function deleteSelected() {
            var confirmMessage = "Are you sure you want to delete the selected purchase(s)?<br /><br /> <em><strong>Warning:</strong> Contributions entered after this purchase will be removed.</em>";
            if (vm.isLongSharesEnabled()) {
                confirmMessage = "Are you sure you want to delete the selected purchase?<br /><br /> <em><strong>Warning:</strong> Contributions entered, and long shares lots created after this purchase will be removed.</em>";
            }

            $confirm({ text: confirmMessage },
                { size: "sm", template: customModalTemplateProvider.template })
                .then(function () {
                    uiAlertsService.clearAlerts();
                    vm.spinner.active = true;

                    var alert = {
                        type: 'info',
                        message: 'Deleting ' + vm.selectedRows.length + ' purchase(s)...'
                    };
                    var alert2 = {
                        type: 'danger',
                        message: ''
                    };
                    uiAlertsService.addNewAlert(alert);
                    var promises = [];
                    var selectedDeletedRows = 0;
                    vm.selectedRows.sort(function (a, b) { return b.id - a.id }); //sorting the selected rows by transaction id in descending order, so the most recent transaction is always picked up for deletion first
                    vm.selectedRows.forEach(function (purchase) {
                        if (purchase.approved == "Yes")
                        {
                            selectedDeletedRows++;
                            promises.push(adminEsppOfferingPeriodsService.deletePurchase(vm.offeringPeriodsSvc.selectedOfferingPeriodId, vm.offeringPeriodsSvc.selectedPurchasePeriodId, purchase.id));
                        }
                    });

                    $q.all(promises)
                        .then(function (results) {
                            var successfulCount = 0;
                            var SD = "";
                            var RF = "";
                            var RP = "";
                            results.forEach(function (result) {
                                if (result.warnings.length == 0) successfulCount++;
                                else
                                {
                                    if(result.warnings[0].indexOf("SD:")>=0)
                                    {
                                        SD = SD + result.warnings[0].replace("SD:","") + " , ";
                                    }
                                    if (result.warnings[0].indexOf("RF:") >= 0) {
                                        RF = RF + result.warnings[0].replace("RF:", "") + " , ";
                                    }
                                    if (result.warnings[0].indexOf("RP:") >= 0) {
                                        RP = RP + result.warnings[0].replace("RP:", "") + " , ";
                                    }
                                }
                            });

                            if (successfulCount === selectedDeletedRows) {
                                alert.type = 'success';
                                alert.message = 'Deleted ' + vm.selectedRows.length + ' purchase(s).';
                            } else {
                                alert.type = "danger";
                                alert.message = "Unable to delete all the selected purchase(s).";
                                if (SD !== "") {
                                    alert2.message = "Unable to delete purchase(s) due to shares from this purchase being sold in a sales disposition:  " + SD.slice(0, -2) + ";";
                                }
                                if (RF !== "") {
                                    alert2.message = "Unable to delete purchase(s) for these participants due to residual contributions from this purchase being rolled forward " + RF.slice(0, -2) + ";";
                                }
                                if (RP !== "") {
                                    alert2.message = "Unable to delete purchases for these participants due to more recent purchases:  " + RP.slice(0, -2) + ";";
                                }
                            }
                            uiAlertsService.clearAlerts();
                            if (alert2.message !== '') {
                                uiAlertsService.addNewAlert(alert2);
                            }
                            else {
                                uiAlertsService.addNewAlert(alert);
                            }
                            vm.spinner.active = false;
                            $state.reload();
                        }, function (err) {
                            uiAlertsService.clearAlerts(alert);
                            uiAlertsService.createErrorAlert(err);
                            vm.spinner.active = false;
                        });
                });
        }


        $scope.$watch(function () {
            return vm.selectedRows;
        },
            function (newVal, oldVal) {
                var val = _.filter(newVal,function (item) { return item.approved === "Yes" ; });
                vm.actionList.forEach(function (action) {
                    if (action.displayName === "DELETE SELECTED") {
                        action.disabled = val.length === 0;
                    } else if (action.displayName === "REVEAL PARTICIPANT ID") {
                        action.disabled = vm.selectedRows.length === 0;
                    }
                });
                var val = _.filter(newVal, function (item) { return item.approved === "No"; });

                vm.actionList.forEach(function (action) {
                    if (action.displayName === "APPROVE SELECTED PURCHASE") {
                        if (angular.isDefined(vm.offeringPeriodsSvc.previewPurchase) && vm.offeringPeriodsSvc.approvePurchase && (vm.readOnlyUser === false)) {
                            action.disabled = val.length === 0;
                        }
                    }
                });
            });
    }
})();