(function () {
    'use strict';
    angular.module("admin.transactions").controller("adminTransactionsDetailsController", ctrlFn);

    ctrlFn.$inject = ["transactionSvc", "uiAlertsService", "$localStorage", "$window", "$scope", "$timeout", "validationService"];

    function ctrlFn(transactionSvc, uiAlertsService, $localStorage, $window, $scope, $timeout, validationService) {
        var vm = this;
        vm.transactionSvc = transactionSvc;

        if (!vm.transactionSvc.isInitialized.initialized) {
            vm.transactionSvc.initializeExercise();
        }

        vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;


        var storage = $localStorage["userProfileLocal"];
        vm.isReadonlyForARole = window.angular.isDefined(storage) &&
            window.angular.isDefined(storage["readOnlyMenusPerRole"]) &&
            storage["readOnlyMenusPerRole"].length > 0 &&
            storage["readOnlyMenusPerRole"].indexOf(window.currentContext.get()) > -1;

        if (vm.isReadonlyForARole) vm.safeForReadOnly = false;

        vm.isSecurityAccessible = window.angular.isDefined(storage) &&
            window.angular.isDefined(storage["accessibleMenus"]) &&
            storage["accessibleMenus"].length > 0 &&
            storage["accessibleMenus"].indexOf('SETTINGS.SECURITIES.SECURITYDETAIL.GENERAL') > -1;


        vm.newTaxItem = {};

        vm.taxItemCurrency = '';

        // accordion controls
        uiAlertsService.clearAlerts();
        vm.participantDetail = { open: true };
        vm.grantDetail = { open: true };
        vm.exerciseDetail = { open: true };
        vm.taxes = { open: true };
        vm.exerciseSettlementDetails = { open: true };
        vm.securityIssuances = { open: true };
        vm.rsEventDetailSection = { open: true };
        vm.toggleAllText = "Collapse All";
        vm.toggleAll = function () {
            if (vm.toggleAllText === "Collapse All") {
                vm.participantDetail.open = vm.grantDetail.open =
                vm.exerciseDetail.open = vm.taxes.open =
                vm.exerciseSettlementDetails.open = vm.securityIssuances.open = vm.rsEventDetailSection.open = false;
                vm.toggleAllText = "Expand All";
            } else {
                vm.participantDetail.open = vm.grantDetail.open =
                vm.exerciseDetail.open = vm.taxes.open =
                vm.exerciseSettlementDetails.open = vm.securityIssuances.open = vm.rsEventDetailSection.open = true;
                vm.toggleAllText = "Collapse All";
            }
        }

        vm.createTaxItem = function () {
            //validation
            var activeForm = $scope.optionDetailForm.taxItemDetailForm;
            if (activeForm.$invalid) {
                uiAlertsService.clearAlerts();
                const alert = {} as IAlert;
                alert.type = "danger";
                alert.message = "There are missing fields required for save. See the tabs and fields indicated below.";
                uiAlertsService.addNewAlert(alert);
                $scope.$broadcast("manualValidation", true);
            } else {
                uiAlertsService.clearAlerts();
                uiAlertsService.createSavingAlert();
                vm.newTaxItem.isRate = vm.newTaxItem.type.toUpperCase() === "RATE";
                vm.newTaxItem.id = vm.newTaxItem.taxItem.id;
                vm.newTaxItem.taxItemName = vm.newTaxItem.taxItem.name;
                vm.newTaxItem.taxItemCode = vm.newTaxItem.taxItem.code ? vm.newTaxItem.taxItem.code : null;
                vm.transactionSvc.isInitialized.initialized = false;
                var getFxRatePromise = null;
                if (vm.transactionSvc.isMultiCurrencyEnabled && !vm.newTaxItem.isRate) {
                    vm.newTaxItem.taxItemCost = vm.newTaxItem.rateOrAmount;
                    getFxRatePromise = vm.transactionSvc.getFxRate(vm.newTaxItem.taxItem.isoCurrencyCode, vm.transactionSvc.exercise.grant.stockExchangeCurrency, vm.transactionSvc.exercise.transaction.exerciseDate)
                        .then((rate) => {
                            vm.newTaxItem.taxItemFxRate = rate;
                            vm.newTaxItem.taxItemAmount = vm.newTaxItem.rateOrAmount;
                            vm.newTaxItem.rateOrAmount = vm.newTaxItem.rateOrAmount * rate;
                            vm.addTaxItem(activeForm);
                    });
                }
                else{
                    vm.addTaxItem(activeForm);
                }             
            }
        }

        vm.addTaxItem = function (activeForm) {
            var createTaxItemPromise = vm.transactionSvc
                .createTaxItemPromise(vm.transactionSvc.exercise.transaction.id, vm.newTaxItem);
            createTaxItemPromise.then(function (result) {
                if (result.successful) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createSavedAlert();
                }
            });

            createTaxItemPromise.catch(function (response) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(response);
            });

            createTaxItemPromise.finally(function () {
                vm.transactionSvc.initializeExercise();
                vm.newTaxItem = {};
                $timeout(function () {
                    $scope.$broadcast("focusTextInputAfterAdd");
                });
                activeForm.$setPristine();
            });
        }

        vm.deleteTaxItem = function (taxItemSeqNo) {
            uiAlertsService.clearAlerts();
            var alert = {
                type: 'info',
                message: 'Deleting Tax Item ...'
            };
            uiAlertsService.addNewAlert(alert);
            vm.transactionSvc.isInitialized.initialized = false;
            var deletePromise = vm.transactionSvc
                .deleteTaxItemPromise(vm.transactionSvc.exercise.transaction.id, taxItemSeqNo);
            deletePromise.then(function (result) {
                if (result.successful) {
                    uiAlertsService.clearAlerts();
                    var alert = {
                        type: "success",
                        message: "Tax Item Deleted."
                    }
                    uiAlertsService.addNewAlert(alert);
                }
            });
            deletePromise.catch(function (response) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(response);
            });
            deletePromise.finally(function () {
                vm.transactionSvc.initializeExercise();
                $timeout(function () {
                    $scope.$broadcast("focusTextInputAfterAdd");
                });
                vm.activeForm.$setPristine();
            });
        }

        vm.viewSecurityDetail = function (securityId) {

            var url = "/em/Settings/Securities/Detail/" + securityId + "#/General";
            $window.open(url, '_blank');
        }

        vm.reloadTaxItems = function () {
            uiAlertsService.clearAlerts();
            var alert = {
                type: "info",
                message: "Reloading Tax Items."
            }
            uiAlertsService.addNewAlert(alert);
            vm.transactionSvc.isInitialized.initialized = false;
            var taxItemsPromise = vm.transactionSvc.relaodTaxItemsPromise(vm.transactionSvc.exercise.transaction.id);
            taxItemsPromise.then(function (result) {
                vm.transactionSvc.exercise.transaction.taxItems = result.taxItems;
                vm.transactionSvc.exercise.transaction.totalTaxCost = _
                    .reduce(vm.transactionSvc.exercise.transaction.taxItems,
                        function (memo, currentValue) {
                            return memo + currentValue.cost;
                        }, 0);
                uiAlertsService.clearAlerts();
                alert = {
                    type: "success",
                    message: "Default Tax Items reloaded."
                }
                uiAlertsService.addNewAlert(alert);

            });
            taxItemsPromise.catch(function (response) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(response);
            });
            taxItemsPromise.finally(function () {
                vm.transactionSvc.initializeExercise();
                vm.activeForm.$setPristine();
                vm.transactionSvc.isInitialized.initialized = true;
            });
        }

        $scope.$on('manualValidation', function (value) {
            if (angular.isDefined(value)) {
                validationService.setFormDirty($scope.optionDetailForm.taxItemDetailForm);
            };
        });

        vm.updateTaxItemCurrency = function () {
            if (vm.transactionSvc.isMultiCurrencyEnabled) {
                vm.taxItemCurrency = vm.transactionSvc.getCurrencySymbol(vm.newTaxItem.taxItem.id);
            }
            else {
                vm.taxItemCurrency = vm.transactionSvc.exercise.grant.stockExchangeCurrency;
            }
        };

        vm.getTaxItemCurrency = function (taxItem) {
            return vm.transactionSvc.getCurrencySymbol(taxItem.id);
        };      
    }
})();