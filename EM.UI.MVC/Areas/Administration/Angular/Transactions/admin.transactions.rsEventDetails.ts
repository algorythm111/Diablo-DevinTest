(function () {
    'use strict';
    angular.module("admin.transactions").controller("adminTransactionsRSEventDetailsController", ctrlFn);

    ctrlFn.$inject = ["transactionSvc", "uiAlertsService", "$scope", "validationService", "$timeout", "$localStorage"];

    function ctrlFn(transactionSvc, uiAlertsService, $scope, validationService, $timeout, $localStorage) {

        var vm = this;
        
        vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;

        var storage = $localStorage["userProfileLocal"];
        var isReadonlyForARole = window.angular.isDefined(storage) &&
            window.angular.isDefined(storage["readOnlyMenusPerRole"]) &&
            storage["readOnlyMenusPerRole"].length > 0 &&
            storage["readOnlyMenusPerRole"].indexOf(window.currentContext.get()) > -1;
        
        if (isReadonlyForARole) vm.safeForReadOnly = false;

        vm.transactionSvc = transactionSvc;
        vm.transactionSvc.initializeRSEventDetail();
        vm.newTaxItem = {
            taxItemName: null,
            rateOrAmount: null,
            isRate: null,
            type: null,
            taxItemCost: null,
            taxItemFxRate: null,
            taxItemAmount: null
        };

        vm.taxItemCurrency = '';
        vm.invalidTaxItemCosts = new Set();

        // accordion controls
        vm.participantDetail = { open: true };
        vm.grantDetail = { open: true };
        vm.rsEventDetailSection = { open: true };
        vm.rsTaxes = { open: true };
        vm.rsEventSettlement = { open: true };
        vm.toggleAllText = "Collapse All";
        vm.toggleAll = function () {
            if (vm.toggleAllText === "Collapse All") {
                vm.participantDetail.open = vm.grantDetail.open = vm.rsEventDetailSection.open = vm.rsTaxes.open = vm.rsEventSettlement.open = false;
                vm.toggleAllText = "Expand All";
            } else {
                vm.participantDetail.open = vm.grantDetail.open = vm.rsEventDetailSection.open = vm.rsTaxes.open = vm.rsEventSettlement.open = true;
                vm.toggleAllText = "Collapse All";
            }
        }

        vm.recalculateTotalTaxesDue = function () {
            var total = 0;
            vm.transactionSvc.rsEvent.taxItems.forEach(function (taxItem) {
                total += taxItem.cost;
            });
            vm.transactionSvc.rsEvent.totalTaxesDue = total;
        }

        vm.addNewTaxItem = function() {

            const alert = {} as IAlert;
            //validation
            var activeForm = $scope.rsEventDetailForm.addTaxItemForm;
            if (activeForm.$invalid) {
                uiAlertsService.clearAlerts();
                alert.type = "danger";
                alert.message = "There are missing fields required for save. See the tabs and fields indicated below.";
                uiAlertsService.addNewAlert(alert);
                $scope.$broadcast("manualValidation", true);
            } else {
                uiAlertsService.clearAlerts();
                uiAlertsService.createSavingAlert();
                vm.transactionSvc.isInitialized.initialized = false;

                vm.newTaxItem.id = vm.newTaxItem.taxItem.id;
                vm.newTaxItem.taxItemName = vm.newTaxItem.taxItem.name;
                vm.newTaxItem.taxItemCode = vm.newTaxItem.taxItem.code ? vm.newTaxItem.taxItem.code : null;
                vm.newTaxItem.isRate = vm.newTaxItem.type.toUpperCase() === "RATE";
                var getFxRatePromise = null;
                if (vm.transactionSvc.isMultiCurrencyEnabled && !vm.newTaxItem.isRate) {
                    vm.newTaxItem.taxItemCost = vm.newTaxItem.rateOrAmount;
                    getFxRatePromise = vm.transactionSvc.getFxRate(vm.newTaxItem.taxItem.isoCurrencyCode, vm.transactionSvc.rsEvent.restrictedAward.stockExchangeCurrency, vm.transactionSvc.rsEvent.eventDate)
                        .then((rate) => {
                            vm.newTaxItem.taxItemFxRate = rate;
                            vm.newTaxItem.taxItemAmount = vm.newTaxItem.rateOrAmount;
                            vm.newTaxItem.rateOrAmount = vm.newTaxItem.rateOrAmount * rate;
                            vm.addTaxItemToRSEvent(activeForm);
                        });                          

                }
                else {
                    vm.addTaxItemToRSEvent(activeForm);
                }
            }
        }

        vm.addTaxItemToRSEvent = function (activeForm){
            var createTaxItemPromise = vm.transactionSvc.addTaxItemToRSEvent(vm.transactionSvc.rsEvent.id, vm.newTaxItem);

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
                vm.transactionSvc.initializeRSEventDetail();

                vm.newTaxItem = {
                    taxItemName: null,
                    rateOrAmount: null,
                    isRate: null,
                    type: null,
                    taxItemCost: null,
                    taxItemFxRate: null,
                    taxItemAmount: null
                };
                vm.taxItemCurrency = '';
                $timeout(function () {
                    $scope.$broadcast("focusTextInputAfterAdd");
                });
                vm.recalculateTotalTaxesDue();
                activeForm.$setPristine();

            });
        }

        $scope.$on('manualValidation', function (value) {
            if (angular.isDefined(value)) {
                validationService.setFormDirty($scope.rsEventDetailForm.addTaxItemForm);
            };
        });

       $scope.$on('manualValidationForEventDetail', function (value) {
            if (angular.isDefined(value)) {
                validationService.setFormDirty($scope.rsEventDetailForm.eventDetailForm);
            };
        });


        vm.deleteTaxItem = function (taxItemSeqNo, taxItemIndex) {
            uiAlertsService.clearAlerts();
            var alert = {
                type: 'info',
                message: 'Deleting Tax Item ...'
            };
            uiAlertsService.addNewAlert(alert);
            vm.transactionSvc.isInitialized.initialized = false;
            var deletePromise = vm.transactionSvc
                .deleteTaxesForRSEvent(vm.transactionSvc.rsEvent.id, taxItemSeqNo);
            deletePromise.then(function (result) {
                if (result.successful) {
                    var savePromise = vm.transactionSvc.updateRestrictedAwardEvent();
                    savePromise.then(function () {
                        uiAlertsService.clearAlerts();
                        var alert = {
                            type: "success",
                            message: "Tax Item Deleted."
                        }
                        uiAlertsService.addNewAlert(alert);
                    });
                }
            });
            deletePromise.catch(function (response) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(response);
            });
            deletePromise.finally(function () {
                vm.transactionSvc.initializeRSEventDetail();
                vm.clearTotalTaxesDueExchangeRateError(taxItemIndex);
                vm.isDeleted = true;
                $timeout(function () {
                    $scope.$broadcast("focusTextInputAfterAdd");
                });
            });
        }

        vm.reloadTaxItems = function () {
            uiAlertsService.clearAlerts();
            var alert = {
                type: "info",
                message: "Loading Tax Items..."
            }
            uiAlertsService.addNewAlert(alert);
            vm.transactionSvc.isInitialized.initialized = false;
            var taxItemsPromise = vm.transactionSvc.reloadTaxesForRSEvent(vm.transactionSvc.rsEvent.id);
            taxItemsPromise.then(function (result) {
                vm.transactionSvc.rsEvent.taxItems = result.taxItems;
                if (result.dividendEquivalentShares != null && result.eventShares != null) {
                    vm.transactionSvc.rsEvent.grossShares = result.dividendEquivalentShares + result.eventShares;
                    if (result.sharesWithheldForTaxes != null) {
                        vm.transactionSvc.rsEvent.sharesWithheldForTaxes = result.sharesWithheldForTaxes;
                        vm.transactionSvc.rsEvent.netSharesIssued = vm.transactionSvc.rsEvent.grossShares -
                            vm.transactionSvc.rsEvent.sharesWithheldForTaxes;
                    } else {
                        vm.transactionSvc.rsEvent.netSharesIssued = vm.transactionSvc.rsEvent.grossShares;
                    }
                }       
                vm.recalculateTotalTaxesDue();
            });
            taxItemsPromise.catch(function (response) {
                uiAlertsService.createErrorAlert(response);
            });
            taxItemsPromise.finally(function () {
                uiAlertsService.clearAlerts();
                vm.transactionSvc.isInitialized.initialized = true;
                vm.clearTotalTaxesDueExchangeRateError();
            });
        }

        vm.updateTaxItemCurrency = function () {
            if (vm.transactionSvc.isMultiCurrencyEnabled) {
                vm.taxItemCurrency = vm.transactionSvc.getCurrencySymbol(vm.newTaxItem.taxItem.id);
            }
            else {
                vm.taxItemCurrency = vm.transactionSvc.rsEvent.restrictedAward.stockExchangeCurrency;
            }
        }

        vm.getTaxItemCurrency = function (taxItem) {
            return vm.transactionSvc.getCurrencySymbol(taxItem.id);
        }

        vm.validateTaxItemCost = function (cost, taxItemAmount, index) {
            if (!vm.transactionSvc.isMultiCurrencyEnabled || !vm.transactionSvc.isInitialized.initialized) {
                return;
            }
            const validationErrorKey = "noExchangeRate";
            const taxItemCost = $scope.rsEventDetailForm.addTaxItemForm['taxItemCost_' + index];
            const totalTaxesDue = $scope.rsEventDetailForm.addTaxItemForm['totalTaxesDue'];
            if (vm.transactionSvc.isMultiCurrencyEnabled) {
                if (Math.floor(cost) === 0 && Math.floor(taxItemAmount) !== 0 && taxItemCost) {
                    vm.invalidTaxItemCosts.add(index);

                    if (taxItemCost.$valid) {
                        taxItemCost.$setValidity(validationErrorKey, false);
                    }

                    if (!taxItemCost.$dirty) {
                        taxItemCost.$setDirty();
                    }

                    if (totalTaxesDue && totalTaxesDue.$valid) {
                        totalTaxesDue.$setValidity(validationErrorKey, false);
                    }

                    if (totalTaxesDue && !totalTaxesDue.$dirty) {
                        totalTaxesDue.$setDirty();
                    }
                } else {
                    if (vm.invalidTaxItemCosts.has(index)) {
                        vm.invalidTaxItemCosts.delete(index);
                    }

                    if (taxItemCost && !taxItemCost.$valid) {
                        taxItemCost.$setValidity(validationErrorKey, true);
                    }

                    if (taxItemCost && taxItemCost.$dirty) {
                        taxItemCost.$setPristine();
                    }
                }

                if (vm.invalidTaxItemCosts.size === 0 && totalTaxesDue) {
                    if (!totalTaxesDue.$valid) {
                        totalTaxesDue.$setValidity(validationErrorKey, true);
                    }

                    if (totalTaxesDue.$dirty) {
                        totalTaxesDue.$setPristine();
                    }
                }
            }
        };

        vm.clearTotalTaxesDueExchangeRateError = function () {
            if (!vm.transactionSvc.isMultiCurrencyEnabled || !vm.transactionSvc.isInitialized.initialized) {
                return;
            }
            const validationErrorKey = "noExchangeRate";
            const totalTaxesDue = $scope.rsEventDetailForm.addTaxItemForm['totalTaxesDue'];
            if (!totalTaxesDue.$valid) {
                totalTaxesDue.$setValidity(validationErrorKey, true);
            }

            if (totalTaxesDue.$dirty) {
                totalTaxesDue.$setPristine();
            }
        }

        vm.clearTotalTaxesDueExchangeRateError = function (taxItemIndex) {
            if (!vm.transactionSvc.isMultiCurrencyEnabled) {
                return;
            }
            if (vm.invalidTaxItemCosts.has(taxItemIndex)) {
                vm.invalidTaxItemCosts.delete(taxItemIndex);
            }
            const validationErrorKey = "noExchangeRate";
            const totalTaxesDue = $scope.rsEventDetailForm.addTaxItemForm['totalTaxesDue'];
            if (vm.invalidTaxItemCosts.size === 0 && totalTaxesDue) {
                if (!totalTaxesDue.$valid) {
                    totalTaxesDue.$setValidity(validationErrorKey, true);
                }

                if (totalTaxesDue.$dirty) {
                    totalTaxesDue.$setPristine();
                }
            }
        }
    }
})();