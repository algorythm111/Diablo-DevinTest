(function () {

    'use strict';

    angular.module("admin.esppOfferingPeriods").controller("adminEOPPurchaseDetailController", ctrlFn);

    ctrlFn.$inject = ["adminEsppOfferingPeriodsService", "modalAlertService", "uiAlertsService", "$timeout", "$uibModalInstance", "purchase", "isCreatingNew", "$scope", "validationService", "$localStorage"];

    function ctrlFn(adminEsppOfferingPeriodsService, modalAlertService, uiAlertsService, $timeout, $uibModalInstance, purchase, isCreatingNew, $scope, validationService, $localStorage) {
        modalAlertService.clearAlerts();

        $scope.purchaseForm = {};
        $scope.change = function () {
            vm.isPriceChanged = true;
        }
        var vm = this;
        var profileStorage = $localStorage["userProfileLocal"];
        var esppTradeRestrictionsEnabled = profileStorage["esppTradeRestrictionsEnabled"];
        vm.esppTradeRestrictionsEnabled = esppTradeRestrictionsEnabled;
        vm.readOnlyUser = Number(profileStorage["securityLevel"]) === 1;
        vm.esppReleaseDateLabelFlag = profileStorage["esppReleaseDateLabelFlag"];
        vm.offeringPeriodsSvc = adminEsppOfferingPeriodsService;
        vm.settlementDateLabel = vm.esppReleaseDateLabelFlag ? 'RELEASE DATE' : 'SETTLEMENT DATE';
        
        vm.isLoadingModal = false;
        vm.invalidFields = false;
        vm.isPriceChanged = false;
        vm.isCreatingNew = isCreatingNew;

        //for keepAlive
        vm.waitingTime = 5 * 1000;       

        vm.availableForSaleDateVisible = vm.esppTradeRestrictionsEnabled && vm.offeringPeriodsSvc.offeringPeriod.esppSaleRestriction.enabled

        // options
        vm.purchase = {};
        vm.purchase.availableForSaleDate = calcAvailableForSaleDate();
        if (isCreatingNew) {
            initPurchase();
        } else {
            vm.purchase = purchase;
            if (angular.isDefined(vm.purchase.purchaseDate)) {
                vm.purchase.purchaseDate = new Date(vm.purchase.purchaseDate);
            }
        }
        vm.purchase.planSecurityCurrency = vm.offeringPeriodsSvc.planSecurityCurrency;
        vm.isMultiCurrencyEnabled = vm.offeringPeriodsSvc.getIsMulticurrencyEnabled();

        vm.validateSettlementDate = function () {
            vm.invalidFields = false;
            var alert = { type: "danger", message: "" };
            modalAlertService.clearAlerts();
            var settlementDateField = $scope.purchaseForm.settlementDate;
            if (settlementDateField.$modelValue !== "" && settlementDateField.$modelValue !== null) {
                if (settlementDateField.$modelValue < vm.purchase.purchaseDate) {
                    var settlementDateLabel = vm.esppReleaseDateLabelFlag ? "Release Date" : "Settlement Date";
                    alert.message = settlementDateLabel + " should be greater than or equal to purchase date.";
                    modalAlertService.clearAlerts();
                    modalAlertService.addNewAlert(alert);
                    validationService.setFormDirty($scope.purchaseForm);
                    vm.invalidFields = true;
                    return;
                }
            }
        }

        vm.validateAvailableForSaleDate = function() {
            if (!vm.availableForSaleDateVisible) {
                return;
            }
            vm.invalidFields = false;
            var alert = { type: "danger", message: "" };
            modalAlertService.clearAlerts();
            var availableForSaleDateField = $scope.purchaseForm.availableForSaleDate;
            if (availableForSaleDateField.$modelValue !== "" && availableForSaleDateField.$modelValue !== null) {
                var curDate = new Date();
                curDate.setHours(0);
                curDate.setMinutes(0);
                curDate.setSeconds(0);
                curDate.setMilliseconds(0);
                if (availableForSaleDateField.$modelValue < curDate) {
                    alert.message = "Available for Sale Date should be greater than current date.";
                    modalAlertService.clearAlerts();
                    modalAlertService.addNewAlert(alert);
                    validationService.setFormDirty($scope.purchaseForm);
                    vm.invalidFields = true;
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
            vm.validateAvailableForSaleDate();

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
            vm.offeringPeriodsSvc.availableForSaleDate = vm.purchase.availableForSaleDate;
           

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
                                previewPurchase();                                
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
                    }
                    else
                    { 
                        previewPurchase();                                               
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
               // vm.isLoadingModal = false;
            }); 
        }

        function previewPurchase() {
           
           vm.offeringPeriodsSvc.previewPurchaseInterval = setInterval(function () {
                vm.offeringPeriodsSvc.keepAlive()
            }, vm.waitingTime);            

            var promise = vm.offeringPeriodsSvc.PreviewPurchases(vm.offeringPeriodsSvc.offeringPeriod.plan.planId,
                vm.offeringPeriodsSvc.selectedOfferingPeriodId,
                vm.offeringPeriodsSvc.selectedPurchasePeriodId,
                vm.offeringPeriodsSvc.purchaseDate,
                vm.offeringPeriodsSvc.purchasePrice,
                1,
                vm.offeringPeriodsSvc.settlementDate,
                vm.offeringPeriodsSvc.availableForSaleDate,
                100, 1);
            modalAlertService.createSavingAlert();
            promise.then(function (result) {
                var residualsUsedPromise = vm.offeringPeriodsSvc.residualsUsedInNextPurchase(vm.offeringPeriodsSvc.selectedPurchasePeriodId);
                vm.offeringPeriodsSvc.previewPurchaseAPICompleted = true;
                residualsUsedPromise.then(function (result) {
                    if (result.value == true) {
                        modalAlertService.clearAlerts();
                        modalAlertService.createErrorAlert("Error: Residual balances from this purchase are already used. Delete the purchases in the next offering/purchase period then process the purchase again. ");
                    }
                    else {
                        modalAlertService.clearAlerts();
                        vm.purchase.recordsChanged = result.recordsChanged;
                        vm.offeringPeriodsSvc.previewPurchase = result;
                        $uibModalInstance.close(promise);
                    }
                    residualsUsedPromise.catch(function (errors) {
                        modalAlertService.clearAlerts();
                        modalAlertService.createErrorAlert(errors);
                    });
                });
            });
            promise.catch(function (errors) {
                vm.offeringPeriodsSvc.previewPurchaseAPICompleted = true;
                modalAlertService.clearAlerts();
                // throw user error when prices are missing
                var fmvMissing = errors.data.errors?.some(error => error.includes('Grant Date FMV is missing'));
                if (fmvMissing) {
                    $uibModalInstance.dismiss();
                    uiAlertsService.clearAlerts();
                    uiAlertsService.addNewAlert({
                        type: 'danger',
                        message: 'The Grant Date FMV is missing. Enter the price in the Securities screen, then within the Offering Period click Actions > Add Grant Date and Grant Date FMV, then refresh the FMV fields on the Offering Period and Purchase Period profiles'
                    });
                } else {
                    modalAlertService.createErrorAlert(errors.data.exceptionMessage);
                }
            });
            promise.finally(function () {
                vm.isLoadingModal = false;
            });
        }       


        vm.cancel = function () {
            $uibModalInstance.dismiss();
        }

        function initPurchase() {

            modalAlertService.clearAlerts();
            vm.isLoadingModal = true;
            var purchaseprice = 0.0;
            vm.purchase.purchaseDate = new Date(vm.offeringPeriodsSvc.purchasePeriodPurchaseDateStr);//new Date(vm.offeringPeriodsSvc.purchasePeriodEndDateStr);
            var marketPriceAsForNonESPPPromise = vm.offeringPeriodsSvc.getMarketPriceAsForNonESPP(vm.offeringPeriodsSvc.purchasePeriodPurchaseDateStr, vm.offeringPeriodsSvc.offeringPeriod.plan.planId,'RS', 'PURCHASEDATE');
            var marketPricePromise = vm.offeringPeriodsSvc.getMarketPrice(vm.offeringPeriodsSvc.purchasePeriodPurchaseDateStr, vm.offeringPeriodsSvc.offeringPeriod.plan.planId, 'PURCHASEDATE');
            marketPricePromise.then(function (result) {
                marketPriceAsForNonESPPPromise.then(function (result) {
                    if (profileStorage.setFMVWithDBJob && result.value === 0) {
                        modalAlertService.addNewAlert({ type: "warning", message: "The price on '" + vm.offeringPeriodsSvc.purchasePeriodPurchaseDateStr + "' is not available. Purchase will use most recent price date for purchase date FMV." });
                    }
                });
                marketPriceAsForNonESPPPromise.catch(function (err) {
                    modalAlertService.clearAlerts();
                    modalAlertService.createErrorAlert("Error getting Purchase Date FMV.");
                });

                marketPriceAsForNonESPPPromise.finally(function () {
                    vm.isLoadingModal = false;
                });
                var purchasedatefmv = result.value;
                var opbeginfmv = vm.offeringPeriodsSvc.offeringPeriod.fairMarketValueAtGrant;
                var pricebasis = vm.offeringPeriodsSvc.offeringPeriod.plan.esppPurchasePriceBasis;
                var discountrate = vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.discountRate;
                discountrate = (100 - discountrate) / 100;
                if (pricebasis == "Lookback (lower Grant or Purchase Date FMV)") {
                    purchaseprice = Number((discountrate * Math.min(opbeginfmv, purchasedatefmv)).toFixed(4));
                }
                else if (pricebasis == "Beginning of Offering Period FMV") {
                    purchaseprice = Number((discountrate * opbeginfmv ).toFixed(4));
                }
                else if (pricebasis == "Purchase Date FMV") {
                    purchaseprice = Number((discountrate * purchasedatefmv).toFixed(4));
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

        function calcAvailableForSaleDate() {
            var esppSaleRestriction = vm.offeringPeriodsSvc.offeringPeriod.esppSaleRestriction || {};
            if (esppSaleRestriction.enabled) {
                var date = new Date();
                date.setFullYear(date.getFullYear() + esppSaleRestriction.years || 0);
                date.setMonth(date.getMonth() + esppSaleRestriction.months || 0);
                date.setDate(date.getDate() + esppSaleRestriction.days || 0);
                return date;
            }
            return null;
        }

    }

})();