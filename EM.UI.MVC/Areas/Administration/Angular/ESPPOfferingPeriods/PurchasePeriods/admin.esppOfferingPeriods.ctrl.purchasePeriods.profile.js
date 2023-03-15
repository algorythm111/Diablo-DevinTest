(function () {

    'use strict';

    angular.module("admin.esppOfferingPeriods").controller("adminEOPPurchasePeriodsProfileController", ctrlFn);

    ctrlFn.$inject = ["adminEsppOfferingPeriodsService", "convertDateStringSvc", "uiAlertsService", "$scope", "validationService", "$localStorage"];

    function ctrlFn(adminEsppOfferingPeriodsService, convertDateStringSvc, uiAlertsService, $scope, validationService, $localStorage) {

        uiAlertsService.clearAlerts();
        $scope.purchasePeriodProfileForm = {};
        var vm = this;
        var profileStorage = $localStorage["userProfileLocal"];
        vm.readOnlyUser = Number(profileStorage["securityLevel"]) === 1;
        vm.offeringPeriodsSvc = adminEsppOfferingPeriodsService;
        vm.profileSection = { open: true };
        vm.purchasePeriod = {};
        vm.isLoading = true;
        vm.loadingFMVatGrant = false;
        vm.isloadingPurchaseDateFMV = false;
        vm.toggleAllText = "Collapse All";
        vm.toggleAll = function () {
            if (vm.toggleAllText === "Collapse All") {
                vm.profileSection.open = false;
                vm.toggleAllText = "Expand All";
            } else {
                vm.profileSection.open = true;
                vm.toggleAllText = "Collapse All";
            }
        }

        vm.save = function() {
            uiAlertsService.clearAlerts();
            var alert = {};
            // validation
            var activeForm = $scope.purchasePeriodProfileForm;
            if (activeForm.$valid) {
                vm.offeringPeriodsSvc.isLoading = true;
                var promise = vm.offeringPeriodsSvc
                    .savePurchasePeriod(vm.offeringPeriodsSvc.selectedOfferingPeriodId,
                        vm.offeringPeriodsSvc.selectedPurchasePeriodId,
                        vm.purchasePeriod);
                promise.then(function (result) {
                    uiAlertsService.createSavedAlert();
                });
                promise.catch(function (errors) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(errors);
                });
                promise.finally(function () {
                    vm.offeringPeriodsSvc.isLoading = false;
                });
            } else {
                alert.type = "danger";
                alert.message = "There are missing fields required for save. See fields indicated below.";
                uiAlertsService.clearAlerts();
                uiAlertsService.addNewAlert(alert);
                validationService.setFormDirty($scope.purchasePeriodProfileForm);
            }
        }

        var getPromise = vm.offeringPeriodsSvc
            .getPurchasePeriod(vm.offeringPeriodsSvc.selectedOfferingPeriodId,
                vm.offeringPeriodsSvc.selectedPurchasePeriodId);

        vm.offeringPeriodsSvc.isLoading = true;

        getPromise.then(function (result) {

            vm.offeringPeriodsSvc.purchasePeriodBeginDate = result.data.beginDate;
            vm.offeringPeriodsSvc.purchasePeriodEndDate = result.data.endDate;
            vm.purchasePeriod = convertDateStringSvc.convertToDates(result.data);
            //vm.purchasePeriod.status = adminEsppOfferingPeriodsService
            //    .generatePurchasePeriodStatus(vm.purchasePeriod.beginDate, vm.purchasePeriod.endDate);
        });
        getPromise.catch(function (err) {
            uiAlertsService.clearAlerts();
            uiAlertsService.createErrorAlert("Error getting offering period");
        });
        getPromise.finally(function () {
            vm.offeringPeriodsSvc.isLoading = false;
        });

        vm.loadedFMVatGrant = function () {
            uiAlertsService.clearAlerts();
            vm.loadingFMVatGrant = true;
            if (vm.purchasePeriod.beginDate > Date.now()) {
                alert.type = "warning";
                alert.message = "Purchase Period Begin Date is in the Future, can't get FMV now.  Return after '" +
                    vm.purchasePeriod.beginDate.toLocaleDateString() +
                    "' to update the FMV.  It will be set to 0 for now.";
                uiAlertsService.addNewAlert(alert);
                vm.purchasePeriod.fairMarketValueAtGrant = 0;
                vm.loadingFMVatGrant = false;
            } else {
                if (profileStorage.setFMVWithDBJob) {
                    var marketPricePromise = vm.offeringPeriodsSvc.getMarketPriceAsForNonESPP(vm.purchasePeriod.beginDate,
                        vm.purchasePeriod.planId,
                        'RS',
                        'EGRANTPRICE');
                    marketPricePromise.then(function (result) {
                        if (result.value === 0) {
                            uiAlertsService.addWarning("The price on '" + vm.purchasePeriod.beginDate.toLocaleDateString() + "' is not available. The FMV will be set to $0 until a valid FMV is loaded.");
                        }
                        vm.purchasePeriod.fairMarketValueAtGrant = result.value;
                    });
                }
                else {
                    var marketPricePromise = vm.offeringPeriodsSvc.getMarketPrice(vm.purchasePeriod.beginDate,
                        vm.purchasePeriod.planId,
                        'EGRANTPRICE');
                    marketPricePromise.then(function (result) {
                        vm.purchasePeriod.fairMarketValueAtGrant = result.value;
                    });
                }
                marketPricePromise.finally(function() {
                    vm.loadingFMVatGrant = false;
                });
            }
        };
        
        vm.loadingPurchaseDateFMV = function () {
            uiAlertsService.clearAlerts();
            vm.isloadingPurchaseDateFMV = true;
            if (vm.purchasePeriod.purchaseDate > Date.now()) {
                alert.type = "warning";
                alert.message = "Purchase Date is in the Future, can't get FMV now.  Return after '" +
                    vm.purchasePeriod.purchaseDate.toLocaleDateString() +
                    "' to update the FMV.  It will be set to 0 for now.";
                uiAlertsService.addNewAlert(alert);
                vm.purchasePeriod.purchaseDateFMV = 0;
                vm.isloadingPurchaseDateFMV = false;
            } else {
                if (profileStorage.setFMVWithDBJob) {
                    var PricePromise = vm.offeringPeriodsSvc.getMarketPriceAsForNonESPP(vm.purchasePeriod.purchaseDate,
                        vm.purchasePeriod.planId,
                        'RS',
                        'PURCHASEDATE');
                    PricePromise.then(function (result) {
                        if (result.value === 0) {
                            uiAlertsService.addWarning("The price on '" + vm.purchasePeriod.purchaseDate.toLocaleDateString() + "' is not available. The FMV will be set to $0 until a valid FMV is loaded.");
                        }
                        vm.purchasePeriod.purchaseDateFMV = result.value;
                    });
                }
                else {
                    var PricePromise = vm.offeringPeriodsSvc.getMarketPrice(vm.purchasePeriod.purchaseDate,
                        vm.purchasePeriod.planId,
                        'PURCHASEDATE');
                    PricePromise.then(function (result) {
                        vm.purchasePeriod.purchaseDateFMV = result.value;
                    });
                }
                PricePromise.finally(function() {
                    vm.isloadingPurchaseDateFMV = false;
                });
            }
        };
    }
})();