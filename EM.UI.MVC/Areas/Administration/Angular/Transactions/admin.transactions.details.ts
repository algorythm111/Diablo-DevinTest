(function () {
    'use strict';
    angular.module("admin.transactions").controller("adminTransactionsDetailsController", ctrlFn);

    ctrlFn.$inject = ["transactionSvc", "uiAlertsService", "$localStorage", "$window", "$scope", "$timeout", "validationService"];

    function ctrlFn(transactionSvc, uiAlertsService: uic.UiAlertsService, $localStorage, $window, $scope, $timeout, validationService) {

      
        var vm = this;
        vm.transactionSvc = transactionSvc;

        if (!vm.transactionSvc.isInitialized.initialized) {
            vm.transactionSvc.initializeExercise();
        }

        vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;
        vm.maskingRestrictions = $localStorage.userProfileLocal.maskingRestrictions;
        vm.enabledTaxGroup = $localStorage.userProfileLocal.enabledTaxGroup;
        vm.isComponentMasked = function(key)
        {
            return this.maskingRestrictions.includes(key);
        }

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
        // accordion controls
        uiAlertsService.clearAlerts();
        vm.participantDetail = { open: true };
        vm.grantDetail = { open: true };
        vm.exerciseDetail = { open: true };
        vm.taxes = { open: true };
        vm.exerciseSettlementDetails = { open: true };
        vm.securityIssuances = { open: true };
        vm.rsEventDetailSection = { open: true };
        vm.transactionAttributes = { open: true };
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

        vm.recaculateTotalTaxesDue = function () {
            var total = 0;
          
            vm.transactionSvc.exercise.transaction.taxItems.forEach(function (taxItem) {
                total += parseFloat(taxItem.cost) || 0;
            });
            vm.transactionSvc.exercise.transaction.totalTaxCost = total;
        }
        vm.recaculateTotalTaxesPaid = function () {
            var total = 0;
         
            vm.transactionSvc.exercise.transaction.taxItems.forEach(function (taxItem) {
                total += parseFloat(taxItem.taxItemPaidAmount) || 0;
            });

            vm.transactionSvc.exercise.transaction.totalTaxesPaid = total;
        }

        vm.createTaxItem = function () {
            //validation
            var activeForm = $scope.optionDetailForm.taxItemDetailForm;
            if (activeForm.$invalid) {
                uiAlertsService.danger('There are missing fields required for save. See the tabs and fields indicated below.');
                $scope.$broadcast("manualValidation", true);
            } else {
                uiAlertsService.clearAlerts();
                uiAlertsService.createSavingAlert();
                vm.newTaxItem.isRate = vm.newTaxItem.type === "RATE";
                vm.newTaxItem.id = vm.newTaxItem.taxItem.id;
                vm.newTaxItem.taxItemName = vm.newTaxItem.taxItem.name;
                vm.newTaxItem.taxItemCode = vm.newTaxItem.taxItem.code ? vm.newTaxItem.taxItem.code : null;
                vm.transactionSvc.isInitialized.initialized = false;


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
        }

        vm.deleteTaxItem = function (taxItemSeqNo) {
            uiAlertsService.info('Deleting Tax Item\u2026');
            vm.transactionSvc.isInitialized.initialized = false;
            var deletePromise = vm.transactionSvc
                .deleteTaxItemPromise(vm.transactionSvc.exercise.transaction.id, taxItemSeqNo);
            deletePromise.then(function (result) {
                if (result.successful) {
                    uiAlertsService.success('Tax Item Deleted.');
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
            uiAlertsService.info('Reloading Tax Items\u2026');
            vm.transactionSvc.isInitialized.initialized = false;
            var taxItemsPromise = vm.transactionSvc.relaodTaxItemsPromise(vm.transactionSvc.exercise.transaction.id);
            vm.transactionSvc.exercise.transaction.totalTaxCost = 0;
            taxItemsPromise.then(function (result) {
                vm.transactionSvc.exercise.transaction.taxItems = result.taxItems;
                vm.transactionSvc.exercise.transaction.totalTaxCost = _
                    .reduce(vm.transactionSvc.exercise.transaction.taxItems,
                        function (memo, currentValue) {
                            return memo + currentValue.cost;
                        }, 0);
                uiAlertsService.success('Default Tax Items reloaded.');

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

    }
})();