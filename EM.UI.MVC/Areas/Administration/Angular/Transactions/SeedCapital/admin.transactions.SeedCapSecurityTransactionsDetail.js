(function() {
    "use strict";

    angular.module("admin.transactions").controller("adminTransactionsSeedCapSecurityTransactionsDetailController", ctrlFn);

    ctrlFn.$inject = ["seedCapSvc", "transactionSvc", "$state", "$stateParams", "uiAlertsService", "validationService", "$scope", "$localStorage", "$q", "$window"];

    function ctrlFn(seedCapSvc, transactionSvc, $state, $stateParams, uiAlertsService, validationService, $scope, $localStorage, $q, $window) {

        var vm = this;
        vm.transactionId = Number($stateParams.id);
        var profileStorage = $localStorage["userProfileLocal"];
        vm.readOnlyUser = Number(profileStorage["securityLevel"]) < 10;
        vm.seedCapSvc = seedCapSvc;
        vm.transactionSvc = transactionSvc;
        vm.seedCapSvc.isInitialized.initialized = false;
        vm.valSvc = validationService;
        vm.seedCapParticipantDetail = { open: true };
        vm.seedCapDetail = { open: true };
        vm.seedCapOnlineAcceptance = { open: true };
        vm.seedCapEventDetail = { open: true };
        vm.seedCapSecurityOwner = { open: true };
        vm.seedCapSecurityIssuances = { open: true };
        vm.toggleAllText = "Collapse All";
        vm.seedCapSecurityTransaction = { equityHolder: { taxID: "" } };
        vm.converted = false;

        vm.taxIdVisible = false;
        vm.latestTaxIdBuffer = "";
        vm.taxIdBuffer = "";
        vm.warrantCoverageMin = 0;

        vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;


        var storage = $localStorage["userProfileLocal"];
        vm.isReadonlyForARole = $window.angular.isDefined(storage) &&
            $window.angular.isDefined(storage["readOnlyMenusPerRole"]) &&
            storage["readOnlyMenusPerRole"].length > 0 &&
            storage["readOnlyMenusPerRole"].indexOf($window.currentContext.get()) > -1;

        if (vm.isReadonlyForARole) vm.safeForReadOnly = false;

        vm.isSecurityAccessible = $window.angular.isDefined(storage) &&
            $window.angular.isDefined(storage["accessibleMenus"]) &&
            storage["accessibleMenus"].length > 0 &&
            storage["accessibleMenus"].indexOf('SETTINGS.SECURITIES.SECURITYDETAIL.GENERAL') > -1;
        
        vm.interestPaymentMethods = [
            { value: "Accrued" },
            { value: "Paid in Cash" }
        ];
        
        uiAlertsService.clearAlerts();
        vm.toggleAll = function() {
            if (vm.toggleAllText === "Collapse All") {
                vm.seedCapParticipantDetail.open = vm.seedCapDetail.open = vm.seedCapOnlineAcceptance.open = vm.seedCapEventDetail = vm.seedCapSecurityOwner = vm.seedCapSecurityIssuances = false;
                vm.toggleAllText = "Expand All";
            } else {
                vm.seedCapParticipantDetail.open = vm.seedCapDetail.open = vm.seedCapOnlineAcceptance.open = vm.seedCapEventDetail = vm.seedCapSecurityOwner = vm.seedCapSecurityIssuances = true;
                vm.toggleAllText = "Collapse All";
            }
        }

        vm.save = function () {
            vm.persistTransaction(false);
        }
        vm.saveAndExit = function() {
            vm.persistTransaction(true);
        }

        vm.exit = function() {
            $state.go("Transactions.SeedCapital");
        }

        vm.reInitBoolValues = function() {
            // set db Y N values back to JS true false
            vm.seedCapSecurityTransaction.warrantCoverage =
                (vm.seedCapSecurityTransaction.warrantCoverage === "Y") ? true : false;
        }

        vm.convertDataPriorToSave = function () {
            // set warrant coverage percentage to 0 if warrant coverage is false
            if (!vm.seedCapSecurityTransaction.warrantCoverage) {
                vm.seedCapSecurityTransaction.warrantCoveragePercentage = 0;
            }
            // convert JS true false to Y N for db save
            vm.seedCapSecurityTransaction.warrantCoverage =
                vm.seedCapSecurityTransaction.warrantCoverage ? "Y" : "N";
        }

        // reset values not related to safe in case they were set while convertible debt was selected
        vm.resetSafeDataBeforeSave = function () {
            vm.seedCapSecurityTransaction.interestRate = null;
            vm.seedCapSecurityTransaction.interestStartDate = null;
            vm.seedCapSecurityTransaction.interestPaymentMethod = null;
            vm.seedCapSecurityTransaction.debtMaturityDate = null;
        }

        vm.persistTransaction = function(shouldExit) {
            var activeForm = $scope.seedCapitalSecurityTransactionsDetailForm;
            var alert;
            if (activeForm.$valid) {
                vm.convertDataPriorToSave();
                vm.seedCapSvc.isInitialized.initialized = false;
                uiAlertsService.clearAlerts();
                uiAlertsService.createSavingAlert();
                if (vm.options.seedCapitalSecurity.securityType.toLowerCase().trim() === 'safe') {
                    vm.resetSafeDataBeforeSave();
                }
                if (vm.options.seedCapitalSecurity.interestRateVariesOverTime) {
                    vm.seedCapSecurityTransaction.interestRate = null;
                }
                
                var savePromise = vm.seedCapSvc.saveSeedCapTransaction(vm.seedCapSecurityTransaction, vm.transactionId);
                savePromise.then(function (result) {
                    vm.reInitBoolValues();
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createSavedAlert();
                    if (result.successful && shouldExit) {
                        vm.exit();
                    }
                });
                savePromise.catch(function(response) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(response);
                });
                savePromise.finally(function () {
                    vm.setSeedCapDetails();
                    vm.seedCapSvc.isInitialized.initialized = true;
                });
            } else {
                uiAlertsService.clearAlerts();
                alert = {};
                alert.type = "danger";
                alert.message = "There are missing fields required for save. See the tabs and fields indicated below.";

                uiAlertsService.addNewAlert(alert);
                $scope.$broadcast("manualValidation", true);
            }
        }

        vm.actionList = [
            {
                displayName: "Save",
                action: vm.save,
                safeForReadOnly: false
            },
            {
                displayName: "Save and Exit",
                action: vm.saveAndExit,
                safeForReadOnly: false
            },
            {
                displayName: "Exit Without Saving",
                action: vm.exit
            }
        ];
    
        var promises = {
            detailsPromise: vm.seedCapSvc.getSeedCapTransaction($stateParams.id),
            optionsPromise: vm.seedCapSvc.getSeedCapOptions(),
            conversionPromise: vm.seedCapSvc.getSeedCapConversion($stateParams.id)
        };

        $q.all(promises).then(function (results) {
            vm.seedCapSecurityTransaction = results.detailsPromise.data;
            // flag as converted to disable form
            if (results.detailsPromise.data.status === 'Converted') {
                vm.converted = true;
            }
            vm.seedCapSecurityTransaction.issueDate = new Date(vm.seedCapSecurityTransaction.issueDate);
            if (vm.seedCapSecurityTransaction.activatedDate) {
                vm.seedCapSecurityTransaction.activatedDate = new Date(vm.seedCapSecurityTransaction.activatedDate);
            }
            if (vm.seedCapSecurityTransaction.repaymentDate) {
                vm.seedCapSecurityTransaction.repaymentDate = new Date(vm.seedCapSecurityTransaction.repaymentDate);
            }
            if (vm.seedCapSecurityTransaction.deletedDate) {
                vm.seedCapSecurityTransaction.deletedDate = new Date(vm.seedCapSecurityTransaction.deletedDate);
            }

            vm.detailsPromiseData = results.detailsPromise.data;
            vm.conversionPromiseData = results.conversionPromise;
            vm.createOptions(results);
            vm.setFormDetails(vm.seedCapSecurityTransaction, vm.detailsPromiseData, vm.conversionPromiseData);
            
            vm.seedCapSvc.isInitialized.initialized = true;
            if ($stateParams.type && $stateParams.type === "success") { 
                var alert = {
                    type: "success",
                    message: $stateParams.message
                }
                uiAlertsService.addNewAlert(alert);
            }
        }, function () {
            vm.seedCapSvc.isInitialized.initialized = true;
            });

        vm.setFormDetails = function (seedCapSecurityTransaction, detailsPromiseData, conversionPromiseData) {
            vm.setSeedCapParticipantDetails();
            vm.setSeedCapDetails();
            vm.setOnlineAcceptance(detailsPromiseData);
            vm.setEventDetails(seedCapSecurityTransaction, conversionPromiseData);
            vm.setSecurityOwner(seedCapSecurityTransaction.equityHolder);
            vm.setSecurityIssuance(seedCapSecurityTransaction);
        }

        vm.createOptions = function(results) {
            vm.options = {};
            vm.options.seedCapitalSecuritiesList = results.optionsPromise.seedCapitalSecurities;
            vm.options.seedCapitalSecuritiesList.forEach(function (seedCapSecurity) {
                if (seedCapSecurity.id === vm.seedCapSecurityTransaction.seedCapitalId) {
                    vm.options.seedCapitalSecurity = seedCapSecurity;
                }
            });
            vm.options.conversionSecuritiesList = vm.seedCapSvc.objectConvertToArray(results.optionsPromise.conversionSecurities);
            vm.options.grantPkgCodes = results.optionsPromise.grantPackageCodes;
            // sort alphabetically
            vm.options.grantPkgCodes = _.sortBy(vm.options.grantPkgCodes);
            vm.options.equityHolders = results.optionsPromise.equityHolders;
            //online acceptance options
            vm.options.grantPkgCodesList = vm.seedCapSvc.objectConvertToArray(results.optionsPromise.grantPackageCodes);
            vm.options.grantActionSetupList = vm.seedCapSvc.objectConvertToArray(results.optionsPromise.grantActionSetup);
            vm.options.specialInstructionsList = [
                { id: 0, value: "None" },
                { id: 1, value: "Bypass" },
                { id: 2, value: "No Reporting" },
                { id: 3, value: "Special Process" }
            ];
            vm.options.grantActionStatusList = [
                { id: 4, value: "None" },
                { id:0, value: "Pending" },
                { id:1, value: "Acknowledged" },
                { id:2, value: "Accepted" },
                { id:3, value: "Declined" }
            ];
            vm.options.grantActionSetupList = [
                { id: 0, value: "None"},
                { id: 1, value: "Acknowledgement"},
                { id: 2, value: "Acceptance Requested"},
                { id: 3, value: "Acceptance Required" },
                { id: 4, value: "Acceptance Enforced"}
            ];
        }

        vm.setSeedCapParticipantDetails = function() {
            vm.latestTaxIdBuffer = vm.seedCapSecurityTransaction.equityHolder.taxID
                ? vm.seedCapSecurityTransaction.equityHolder.taxID
                : "";
            // conceal taxId initially, until someone clicks to reveal
            vm.concealTaxId();
        }

        vm.setSeedCapDetails = function () {
            if (!vm.seedCapSecurityTransaction.boardApprovalDate || vm.seedCapSecurityTransaction.boardApprovalDate === "1/1/0001") {
                vm.seedCapSecurityTransaction.boardApprovalDate = new Date(vm.options.seedCapitalSecurity.boardApprovalDate);
            } else {
                vm.seedCapSecurityTransaction.boardApprovalDate = new Date(vm.seedCapSecurityTransaction.boardApprovalDate);
            }
            if (!vm.seedCapSecurityTransaction.maxAuthorizedPrincipal) {
                vm.seedCapSecurityTransaction.maxAuthorizedPrincipal =
                    vm.options.seedCapitalSecurity.maxAuthorizedPrincipal;
            }
            if (!vm.seedCapSecurityTransaction.debtIssued) {
                vm.seedCapSecurityTransaction.debtIssued = vm.options.seedCapitalSecurity.maxAuthorizedPrincipal;
            }
            if (!vm.seedCapSecurityTransaction.conversionPrice) {
                vm.seedCapSecurityTransaction.conversionPrice =
                    vm.options.seedCapitalSecurity.conversionPrice;
            }
            if (!vm.seedCapSecurityTransaction.discountPercentage && vm.seedCapSecurityTransaction.discountPercentage === "0") {
                vm.seedCapSecurityTransaction.discountPercentage = vm.options.seedCapitalSecurity.discountPercentage;
            }
            if (!vm.seedCapSecurityTransaction.additionalConversionCost) {
                vm.seedCapSecurityTransaction.additionalConversionCost =
                    vm.options.seedCapitalSecurity.additionalConversionCostPerShare;
            }
            
            vm.seedCapSecurityTransaction.estimatedConversionSharesToDate =
                Math.floor(vm.seedCapSecurityTransaction.estimatedConversionSharesToDate);
            vm.seedCapSecurityTransaction.conversionAmountToDate =
                round(vm.seedCapSecurityTransaction.conversionAmountToDate, 2);

            
            if (!vm.seedCapSecurityTransaction.valuationCap) {
                vm.options.seedCapitalSecurity.valuationCap;
            }
            vm.seedCapSecurityTransaction.warrantCoverage =
                (vm.seedCapSecurityTransaction.warrantCoverage === "Y") ? true : false;
            vm.seedCapSecurityTransaction.estimatedConversionSharesToMaturityDate =
                Math.floor(vm.seedCapSecurityTransaction.estimatedConversionSharesToMaturityDate);
            if (vm.options.seedCapitalSecurity.securityType.toLowerCase().trim() !== 'safe') {
                vm.setNonSafeSeedCapDetails();
            }
        }

        vm.setNonSafeSeedCapDetails = function()
        {
                vm.seedCapSecurityTransaction.interestStartDate =
                    new Date(vm.seedCapSecurityTransaction.interestStartDate);

                if (!vm.seedCapSecurityTransaction.interestPaymentMethod) {
                    vm.seedCapSecurityTransaction.interestPaymentMethod =
                        vm.options.seedCapitalSecurity.interestPaymentMethod;
                }

                //if interest varies over time we will disable the field and populate with rate based on today's date and the setup
                //otherwise the field is enabled and we will save the interest rate
                if (vm.options.seedCapitalSecurity.interestRateVariesOverTime) {
                    // get date for today and the start date it falls in
                    var todaysDate = Date.now();
                    vm.options.seedCapitalSecurity.interestRates.forEach(function (interestRate) {
                        var from = Date.parse(interestRate.from);
                        var to = Date.parse(interestRate.to);
                        if (from <= todaysDate && todaysDate <= to) {
                            vm.seedCapSecurityTransaction.interestRate = interestRate.rate;
                        }
                    });
                } else {
                    if (!vm.seedCapSecurityTransaction.interestRate) {
                        vm.seedCapSecurityTransaction.interestRate = vm.options.seedCapitalSecurity.interestRate;
                    }
                }

                vm.seedCapSecurityTransaction.interestAccruedToDate =
                    round(vm.seedCapSecurityTransaction.interestAccruedToDate, 2);

                // TODO calculate interest payment amount and set it here once feature implemented
                vm.options.interestPmtAmount = 0;

                if (!vm.seedCapSecurityTransaction.debtMaturityDate) {
                    vm.seedCapSecurityTransaction.debtMaturityDate =
                        new Date(vm.options.seedCapitalSecurity.debtMaturityDate);
                } else {
                    vm.seedCapSecurityTransaction.debtMaturityDate =
                        new Date(vm.seedCapSecurityTransaction.debtMaturityDate);
                }
        }

        vm.setOnlineAcceptance = function (detailsPromiseData) {
            //set grant pkg code to "" instead of 0, db can handle null but there is no code 0 for the FK to reference
            if (!vm.seedCapSecurityTransaction.grantPkgCode) {
                vm.seedCapSecurityTransaction.grantPkgCode = "";
            }
            if (!vm.seedCapSecurityTransaction.grantActionSetupCode) {
                vm.seedCapSecurityTransaction.grantActionSetupCode = 0;
            }
            if (!vm.seedCapSecurityTransaction.grantActionStatusCode) {
                vm.seedCapSecurityTransaction.grantActionStatusCode = 4;
            }
            if (!vm.seedCapSecurityTransaction.specialInstructionsCode) {
                vm.seedCapSecurityTransaction.specialInstructionsCode = 0;
            }
            if (vm.seedCapSecurityTransaction.grantActionAcceptByDate) {
                vm.seedCapSecurityTransaction.grantActionAcceptByDate = new Date(detailsPromiseData.grantActionAcceptByDate);
            }
            vm.seedCapSecurityTransaction.grantStatusChangeName = detailsPromiseData.grantStatusChangeName;
            vm.seedCapSecurityTransaction.grantActionChangedByLoginId = detailsPromiseData.grantActionChangedByLoginId;
            if (vm.seedCapSecurityTransaction.grantActionChangeDateTime) {
                vm.seedCapSecurityTransaction.grantActionChangeDateTime =
                    moment(new Date(detailsPromiseData.grantActionChangeDateTime)).format('MM/DD/YYYY h:mm a');
            }
        }

        vm.setEventDetails = function (transaction, conversionPromiseData) {
            vm.eventDetails = {};
            //TO DO set event details from table where we record the conversion
            if (transaction.status === 'Converted') {
                vm.eventDetails.eventDate = conversionPromiseData.conversionDate;
                vm.eventDetails.eventType = "Security Conversion";
                vm.eventDetails.eventDiscount = conversionPromiseData.discountPercentage * 100;
                vm.eventDetails.eventPricePerShare = conversionPromiseData.discountPurchasePrice;
                vm.eventDetails.principalConverted = conversionPromiseData.principal;
                vm.eventDetails.addlConversionCost = conversionPromiseData.additionalConversionCost;
                vm.eventDetails.totalConversionAmt = conversionPromiseData.totalConversionAmount;
                vm.eventDetails.recordImported = conversionPromiseData.recordImported;

                vm.options.conversionSecuritiesList.forEach(function (conversionSecurity) {
                    if (conversionSecurity.id === vm.seedCapSecurityTransaction.conversionSecurityId) {
                        vm.eventDetails.eventConversionSecurity = conversionSecurity.value;
                    }
                });
                vm.eventDetails.eventConversionResidual = conversionPromiseData.conversionResidual;
                vm.eventDetails.totalSharesConverted = conversionPromiseData.conversionShares;

                // set non safe related fields
                if (vm.options.seedCapitalSecurity.securityType.toLowerCase().trim() !== 'safe') {
                    vm.eventDetails.interestConverted = conversionPromiseData.conversionInterest;
                    vm.eventDetails.interestConvertedOverridden = conversionPromiseData.conversionInterestOverridden;
                }

                vm.eventDetails.calculatedConversionShares = angular.isNumber(conversionPromiseData.calculatedConversionShares)
                    ? Math.floor(conversionPromiseData.calculatedConversionShares)
                    : 0;
            }
        }

        vm.setSecurityIssuance = function (transaction) {
            vm.securityIssuance = {};
            if (transaction.status === "Converted") {
                vm.securityIssuance.security = vm.eventDetails.eventConversionSecurity;
                vm.securityIssuance.certificateNumber = transaction.securityTransaction.certificateNumber;
                vm.securityIssuance.registeredName = transaction.securityTransaction.registeredOwner.displayName;
                vm.securityIssuance.issueType = vm.eventDetails.eventType;
                vm.securityIssuance.source = vm.options.seedCapitalSecurity.displaySecurityName;
                vm.securityIssuance.sharesIssued = vm.eventDetails.totalSharesConverted;
                vm.securityIssuance.issueDate = vm.eventDetails.eventDate;
                vm.securityIssuance.sharePrice = vm.eventDetails.eventPricePerShare;
                vm.securityIssuance.issueStatus = transaction.securityTransaction.issueStatus;
            }
        }

        vm.setSecurityOwner = function (equityHolder) {
            vm.equityHolder = equityHolder;
        }

        vm.concealTaxId = function () {
            var buffer = "";
            for (var i = 0; i < vm.latestTaxIdBuffer.length; i++) {
                buffer += "*";
            }
            vm.latestTaxIdBuffer = buffer;
            vm.taxIdVisible = !vm.taxIdVisible;
        }

        vm.revealTaxId = function () {
            vm.latestTaxIdBuffer = angular.isDefined(vm.seedCapSecurityTransaction.equityHolder.taxID) ? vm.seedCapSecurityTransaction.equityHolder.taxID : "";
            vm.taxIdVisible = !vm.taxIdVisible;
        }

        vm.revealOrConcealTaxId = function() {
            if (vm.taxIdVisible) {
                vm.revealTaxId();
            } else {
                vm.concealTaxId();
            }
        }

        vm.setWarrantCoverageMin = function() {
            if (vm.seedCapSecurityTransaction.warrantCoverage) {
                vm.warrantCoverageMin = 1;
            } else {
                vm.warrantCoverageMin = 0;
            }
        }

        //round a number to fixed decimal places
        function round(value, decimals) {
            return Number(Math.round(value + 'e' + decimals) + 'e-' + decimals).toFixed(decimals);
        }

        vm.viewSecurityDetail = function (securityId) {
            var url = "/em/Settings/Securities/Detail/" + securityId + "#/General";
            $window.open(url, '_blank');
        }	

        // validation
        $scope.$on("manualValidation", function (event, data) {
            vm.valSvc.setFormDirty($scope.seedCapitalSecurityTransactionsDetailForm);
        });
    }
})()
