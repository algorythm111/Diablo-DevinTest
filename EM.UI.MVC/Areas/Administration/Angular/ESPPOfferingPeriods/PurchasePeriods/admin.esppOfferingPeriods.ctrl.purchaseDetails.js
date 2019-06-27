(function () {

    'use strict';

    angular.module("admin.esppOfferingPeriods").controller("adminEOPPurchaseDetailController", ctrlFn);

    ctrlFn.$inject = ["adminEsppOfferingPeriodsService", "modalAlertService", "$timeout", "$uibModalInstance", "purchase", "isCreatingNew", "$scope", "validationService", "$localStorage"];

    function ctrlFn(adminEsppOfferingPeriodsService, modalAlertService, $timeout, $uibModalInstance, purchase, isCreatingNew, $scope, validationService, $localStorage) {

        modalAlertService.clearAlerts();

        $scope.purchaseForm = {};
        $scope.change = function () {
            vm.isPriceChanged = true;
        }
        var vm = this;
        var profileStorage = $localStorage["userProfileLocal"];
        vm.readOnlyUser = Number(profileStorage["securityLevel"]) === 1;
        vm.offeringPeriodsSvc = adminEsppOfferingPeriodsService;

        vm.isLoadingModal = false;
        vm.invalidFields = false;
        vm.isPriceChanged = false;
        vm.isCreatingNew = isCreatingNew;

        // options
        vm.purchase = {};
        if (isCreatingNew) {
            initPurchase();
        } else {
            vm.purchase = purchase;
            if (angular.isDefined(vm.purchase.purchaseDate)) {
                vm.purchase.purchaseDate = new Date(vm.purchase.purchaseDate);
            }
        }

        vm.validateSettlementDate = function () {
            vm.invalidFields = false;
            var alert = { type: "danger", message: "" };
            modalAlertService.clearAlerts();
            var settlementDateField = $scope.purchaseForm.settlementDate;
            if (settlementDateField.$modelValue !== "" && settlementDateField.$modelValue !== null) {
                if (settlementDateField.$modelValue < vm.purchase.purchaseDate) {
                    alert.message = "Settlement Date should be greater than or equal to purchase date.";
                    modalAlertService.clearAlerts();
                    modalAlertService.addNewAlert(alert);
                    validationService.setFormDirty($scope.purchaseForm);
                    vm.invalidFields = true;
                    return;
                }
            }
        }

        vm.save = function () {
            var alert = { type: "danger", message: "" };
            var startDate = '1/1/0001';
            modalAlertService.clearAlerts();
            var activeForm = $scope.purchaseForm;
            // general validations
            if (!activeForm.$valid) {
                alert.message = "There are missing fields required for save. See fields indicated below.";
                modalAlertService.clearAlerts();
                modalAlertService.addNewAlert(alert);
                validationService.setFormDirty($scope.purchaseForm);
                return;
            }

            vm.validateSettlementDate();

            if (alert.message.length > 0) {
                modalAlertService.clearAlerts();
                modalAlertService.addNewAlert(alert);
                validationService.setFormDirty($scope.purchaseForm);
                return;
            }

            vm.isLoadingModal = true;
            // set values
            vm.purchase.purchasePeriodId = vm.offeringPeriodsSvc.selectedPurchasePeriodId;
            vm.purchase.offeringPeriodId = vm.offeringPeriodsSvc.selectedOfferingPeriodId;
            vm.purchase.planId = vm.offeringPeriodsSvc.selectedPlanId;
            vm.offeringPeriodsSvc.purchaseDate = vm.purchase.purchaseDate;
            if (vm.purchase.purchasePrice == null)
            {
                vm.purchase.purchasePrice = 0;
            }
            if (vm.isPriceChanged)
                vm.offeringPeriodsSvc.purchasePrice = vm.purchase.purchasePrice;
            else
                vm.offeringPeriodsSvc.purchasePrice = 0;
            vm.offeringPeriodsSvc.settlementDate = vm.purchase.settlementDate;
           

           var sharesPromise = vm.offeringPeriodsSvc.getSharesAvailable(
                vm.offeringPeriodsSvc.selectedOfferingPeriodId,
                vm.offeringPeriodsSvc.selectedPurchasePeriodId,
                vm.offeringPeriodsSvc.offeringPeriod.plan.planId,
                vm.offeringPeriodsSvc.purchaseDate);
            sharesPromise.then(function (result) {
                var shares = result.value;                

                if (shares > 0)
                {
                    if (vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.calendarFiscalYear == 'F')
                    {
                        var fiscalPeriodPromise = vm.offeringPeriodsSvc.getFiscalCalendarYear(vm.offeringPeriodsSvc.selectedOfferingPeriodId, vm.offeringPeriodsSvc.purchaseDate);
                        fiscalPeriodPromise.then(function (result) {
                            if (result.value == '1/1/0001') {
                                startDate = null;
                            }
                            else {
                                startDate = result.value;
                            }                             

                            if (startDate != null) {
                                var promise = vm.offeringPeriodsSvc.PreviewPurchases(vm.offeringPeriodsSvc.offeringPeriod.plan.planId,
                                    vm.offeringPeriodsSvc.selectedOfferingPeriodId,
                                    vm.offeringPeriodsSvc.selectedPurchasePeriodId,
                                    vm.offeringPeriodsSvc.purchaseDate,
                                    vm.offeringPeriodsSvc.purchasePrice,
                                    1,
                                    vm.offeringPeriodsSvc.settlementDate,
                                    100, 1);
                                modalAlertService.createSavingAlert();
                                promise.then(function (result) {
                                    modalAlertService.clearAlerts();
                                    vm.purchase.recordsChanged = result.recordsChanged;
                                    vm.offeringPeriodsSvc.previewPurchase = result;
                                    $uibModalInstance.close(promise);
                                });
                                promise.catch(function (errors) {
                                    modalAlertService.clearAlerts();
                                    modalAlertService.createErrorAlert(errors.data.exceptionMessage);
                                });
                                promise.finally(function () {
                                    vm.isLoadingModal = false;
                                });
                            }
                            else if (startDate == null) {
                                modalAlertService.clearAlerts();
                                modalAlertService.createErrorAlert("Error: Missing fiscal year period; annual share/contribution limit is set to calculate based on fiscal years");
                            }
                        });
                        fiscalPeriodPromise.catch(function (errors) {
                            modalAlertService.clearAlerts();
                            modalAlertService.createErrorAlert(errors);
                        });
                        fiscalPeriodPromise.finally(function () {
                           
                        });
                    }
                    else
                    {
                        var promise = vm.offeringPeriodsSvc.PreviewPurchases(vm.offeringPeriodsSvc.offeringPeriod.plan.planId,
                            vm.offeringPeriodsSvc.selectedOfferingPeriodId,
                            vm.offeringPeriodsSvc.selectedPurchasePeriodId,
                            vm.offeringPeriodsSvc.purchaseDate,
                            vm.offeringPeriodsSvc.purchasePrice,
                            1,
                            vm.offeringPeriodsSvc.settlementDate,
                            100, 1);
                        modalAlertService.createSavingAlert();
                        promise.then(function (result) {
                            modalAlertService.clearAlerts();
                            vm.purchase.recordsChanged = result.recordsChanged;
                            vm.offeringPeriodsSvc.previewPurchase = result;
                            $uibModalInstance.close(promise);
                        });
                        promise.catch(function (errors) {
                            modalAlertService.clearAlerts();
                            modalAlertService.createErrorAlert(errors.data.exceptionMessage);
                        });
                        promise.finally(function () {
                            vm.isLoadingModal = false;
                        });
                    }                  
                }
                
                else{
                    modalAlertService.clearAlerts();
                    modalAlertService.createErrorAlert("Error: Not enough reserve shares");
                }
                
            });
            sharesPromise.catch(function (errors) {
                modalAlertService.clearAlerts();
                modalAlertService.createErrorAlert(errors);
            });
            sharesPromise.finally(function () {
                vm.isLoadingModal = false;
            });

            

        }

        vm.cancel = function () {
            $uibModalInstance.dismiss();
        }

        function initPurchase() {


            vm.isLoadingModal = true;
            var purchaseprice = 0.0;
            vm.purchase.purchaseDate = new Date(vm.offeringPeriodsSvc.purchasePeriodEndDateStr);
            var marketPricePromise = vm.offeringPeriodsSvc.getMarketPrice(vm.offeringPeriodsSvc.purchasePeriodEndDateStr, vm.offeringPeriodsSvc.offeringPeriod.plan.planId, 'PURCHASEDATE');
            marketPricePromise.then(function (result) {
                var purchasedatefmv = result.value;
                var opbeginfmv = vm.offeringPeriodsSvc.offeringPeriod.fairMarketValueAtGrant;
                var pricebasis = vm.offeringPeriodsSvc.offeringPeriod.plan.esppPurchasePriceBasis;
                var discountrate = vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.discountRate;
                discountrate = (100 - discountrate) / 100;
                if (pricebasis == "Lookback (lower Grant or Purchase Date FMV)") {
                    purchaseprice = (discountrate * Math.min(opbeginfmv, purchasedatefmv)).toFixed(4);
                }
                else if (pricebasis == "Beginning of Offering Period FMV") {
                    purchaseprice = (discountrate * opbeginfmv ).toFixed(4);
                }
                else if (pricebasis == "Purchase Date FMV") {
                    purchaseprice = (discountrate * purchasedatefmv).toFixed(4);
                }
                vm.purchase.purchasePrice = purchaseprice*1.0;
                
            });
            marketPricePromise.catch(function (err) {
                modalAlertService.clearAlerts();
                modalAlertService.createErrorAlert("Error getting Purchase Date FMV.");
            });

            marketPricePromise.finally(function () {
                vm.isLoadingModal = false;
            });


        }

    }

})();