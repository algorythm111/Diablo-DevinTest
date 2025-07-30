(function () {
    'use strict';
    angular.module("admin.transactions").controller("adminTransactionsRSEventDetailsController", ctrlFn);

    ctrlFn.$inject = ["transactionSvc", "uiAlertsService", "$scope", "validationService", "$timeout", "$localStorage"];

    function ctrlFn(transactionSvc, uiAlertsService, $scope, validationService, $timeout, $localStorage) {
       
        var vm = this;
        
        vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;
        vm.maskingRestrictions = $localStorage.userProfileLocal.maskingRestrictions;
        vm.enabledTaxGroup = $localStorage.userProfileLocal.enabledTaxGroup;
        vm.isComponentMasked = function(key)
        {
            return this.maskingRestrictions.includes(key);
        }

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
            type: null
        };

        // accordion controls
        vm.participantDetail = { open: true };
        vm.grantDetail = { open: true };
        vm.rsEventDetailSection = { open: true };
        vm.rsTaxes = { open: true };
        vm.rsEventSettlement = { open: true };
        vm.transactionAttributes = { open: true };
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

        vm.recaculateTotalTaxesDue = function () {
            var total = 0;
            vm.transactionSvc.rsEvent.taxItems.forEach(function (taxItem) {
                total += parseFloat(taxItem.cost) || 0; 
            });
            vm.transactionSvc.rsEvent.totalTaxesDue = total;
        }
        vm.recaculateTotalTaxesPaid = function () {
            var total = 0;
            vm.transactionSvc.rsEvent.taxItems.forEach(function (taxItem) {
                total += parseFloat(taxItem.taxItemPaidAmount) || 0;  
            });
           
            vm.transactionSvc.rsEvent.totalTaxesPaid = total;
        }

        vm.recaculateTotalTaxesResidual = function () {
            var total = 0;
            vm.transactionSvc.rsEvent.taxItems.forEach(function (taxItem) {
                total += parseFloat(taxItem.taxItemResidualAmount) || 0; 
            });
           
            vm.transactionSvc.rsEvent.totalTaxesResidual = total;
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
                vm.newTaxItem.isRate = vm.newTaxItem.type === "RATE";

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
                        type: null
                    };
                    $timeout(function () {
                        $scope.$broadcast("focusTextInputAfterAdd");
                    });
                    vm.recalculateTotalTaxesDue();
                    vm.recaculateTotalTaxesPaid();
                    vm.recaculateTotalTaxesResidual();
                    activeForm.$setPristine();

                });
            }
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


        vm.deleteTaxItem = function (taxItemSeqNo) {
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

                    var total = 0;
                    vm.transactionSvc.rsEvent.taxItems.forEach(function (taxItem) {
                        total += parseFloat(taxItem.taxItemPaidAmount) || 0;
                    });
                    
                    vm.transactionSvc.rsEvent.totalTaxesPaid = total;

                    var totalTaxesDue = 0;
                    vm.transactionSvc.rsEvent.taxItems.forEach(function (taxItem) {
                        totalTaxesDue += parseFloat(taxItem.cost) || 0;
                    });
                    vm.transactionSvc.rsEvent.totalTaxesDue = totalTaxesDue;
                }  
                
            });
            taxItemsPromise.catch(function (response) {
                uiAlertsService.createErrorAlert(response);
            });
            taxItemsPromise.finally(function () {
                uiAlertsService.clearAlerts();
                vm.transactionSvc.isInitialized.initialized = true;
            });
        }
        
        vm.RE_Date_Event = [
            'RSU/ DSU -  Retirement Eligibility Date',
            'RSA - Retirement Eligibility Date'
        ];

        vm.isREDateEvent = function () {
            const txType = vm.transactionSvc?.rsEvent?.transactionType;
            return vm.RE_Date_Event.includes(txType);
        };

        vm.RE_DE_Shares_Event = [
            'RSU/ DSU - Vest w/Release after Retirement Eligibility Date',
            'RSU/ DSU - Vest w/Deferral after Retirement Eligibility Date',
            'RSA - Vest w/Release after Retirement Eligibility Date'
        ];

        vm.isReDeSharesEvent = function () {
            const txType = vm.transactionSvc?.rsEvent?.transactionType;
            return vm.RE_DE_Shares_Event.includes(txType);
        };
    }
})();