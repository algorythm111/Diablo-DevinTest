(function() {
    angular.module("admin.esppOfferingPeriods").controller("adminEsppOfferingPeriodsController", ctrlFn);

    ctrlFn.$inject = ["adminEsppOfferingPeriodsService", "$rootScope", "$scope", "$confirm", "$state", "$uibModal", "uiAlertsService", "convertDateStringSvc", "$localStorage"];

    function ctrlFn(adminEsppOfferingPeriodsService, $rootScope, $scope, $confirm, $state, $uibModal, uiAlertsService, convertDateStringSvc, $localStorage) {

        var vm = this;
        vm.offeringPeriodsSvc = adminEsppOfferingPeriodsService;
        vm.offeringPeriodHeading = "";
        vm.disabledBtnClass = "";
        vm.currentState = "";
        vm.localStorage = $localStorage["userProfileLocal"];
        vm.accessibleMenus = vm.localStorage["accessibleMenus"];
  
        vm.clientBaseUrl = "/Administration/ESPPOfferingPeriods/Detail/";
        vm.needsRedirection = window.location.href.indexOf('#/') === -1 || window.location.href.indexOf('#') + 2 >= window.location.href.split('?')[0].length;
        vm.routeMapping = [
            { url: 'Profile', route: 'ADMINISTRATION.ESPPOFFERINGPERIODS.OFFERINGPERIODSDETAIL.PROFILE'},
            { url: 'ElectionSettings', route: 'ADMINISTRATION.ESPPOFFERINGPERIODS.OFFERINGPERIODSDETAIL.ELECTIONSETTINGS'},
            { url: 'EnrollmentPeriods', route: 'ADMINISTRATION.ESPPOFFERINGPERIODS.OFFERINGPERIODSDETAIL.ENROLLMENTPERIODS', enabled:() => !vm.offeringPeriodsSvc.isCreatingNewOffering },
            { url: 'Eligibility', route: 'ADMINISTRATION.ESPPOFFERINGPERIODS.OFFERINGPERIODSDETAIL.ELIGIBILITY', enabled:() => !vm.offeringPeriodsSvc.isCreatingNewOffering && vm.offeringPeriodsSvc.offeringPeriod.useCertentForEligibility },
            { url: 'Enrollment', route: 'ADMINISTRATION.ESPPOFFERINGPERIODS.OFFERINGPERIODSDETAIL.ENROLLMENT', enabled:() => !vm.offeringPeriodsSvc.isCreatingNewOffering },
            { url: 'PurchasePeriods', route: 'ADMINISTRATION.ESPPOFFERINGPERIODS.OFFERINGPERIODSDETAIL.PURCHASEPERIODS', enabled:() => !vm.offeringPeriodsSvc.isCreatingNewOffering }
        ];
        
        //vm.currentState = $state.
        $rootScope.$on('$stateChangeStart',
            function (event, next, current) {

                vm.currentState = next.name;
                if (vm.currentState !== "Enrollment" && vm.currentState.indexOf("PurchasePeriods") > -1) {
                    vm.offeringPeriodsSvc.selectedEnrollmentId = current.id;
                }
                if (vm.currentState !== "PurchasePeriods" && vm.currentState.indexOf("PurchasePeriods") > -1) {
                    vm.offeringPeriodsSvc.selectedPurchasePeriodId = current.id;


                    var getPromise = vm.offeringPeriodsSvc.getPurchasePeriod(vm.offeringPeriodsSvc.selectedOfferingPeriodId,
                    vm.offeringPeriodsSvc.selectedPurchasePeriodId);

                        vm.offeringPeriodsSvc.isLoading = true;

                        getPromise.then(function (result) {
                            vm.offeringPeriodsSvc.selectedPlanId = result.data.planId;
                            vm.offeringPeriodsSvc.purchasePeriodNumber = result.data.purchasePeriodNum;
                            vm.offeringPeriodsSvc.purchasePeriodBeginDateStr = result.data.beginDate;
                            vm.offeringPeriodsSvc.purchasePeriodEndDateStr = result.data.endDate;
                            vm.offeringPeriodsSvc.purchasePeriodPurchaseDateStr = result.data.purchaseDate;
                            vm.offeringPeriodsSvc.purchasePeriod = convertDateStringSvc.convertToDates(result.data);
                            vm.offeringPeriodsSvc.purchasePeriod.status = adminEsppOfferingPeriodsService
                                .generatePurchasePeriodStatus(vm.offeringPeriodsSvc.purchasePeriod.beginDate, vm.offeringPeriodsSvc.purchasePeriod.endDate);
                        });
                        getPromise.catch(function (err) {
                            uiAlertsService.clearAlerts();
                            uiAlertsService.createErrorAlert("Error getting offering period");
                        });
                        getPromise.finally(function () {
                            vm.offeringPeriodsSvc.isLoading = false;
                        });
                    
                }
            });

        $rootScope.$on('$stateChangeSuccess',
            function(event, toState, toParams, fromState, fromParams) {
                if (fromState.name !== toState.name) {
                    uiAlertsService.clearAlerts();
                }
            });
        
       

        $scope.$watch(function () { return vm.offeringPeriodsSvc.offeringPeriod.enrolledCount; },
            function () {
                if (vm.offeringPeriodsSvc.offeringPeriod.enrolledCount < 1) {
                    vm.actionList.forEach(function (action) {
                        if (action.displayName === "ADD GRANT DATE AND GRANT DATE FMV") {
                            action.disabled = true;
                        }
                    });
                }
            });
    
      var pathArray = window.location.pathname.split('/');
        vm.offeringPeriodsSvc.selectedOfferingPeriodId = pathArray[pathArray.indexOf("ESPPOfferingPeriods") + 2];
        var offeringPeriodId = vm.offeringPeriodsSvc.selectedOfferingPeriodId;
        if (angular.isNumber(Number(offeringPeriodId)) && offeringPeriodId > 0) {
            // is getting detail
            vm.offeringPeriodsSvc.initOfferingPeriodDetail(offeringPeriodId);
        } else if (offeringPeriodId == 0) { // "0"
            vm.offeringPeriodsSvc.initNewOfferingPeriod();
            vm.offeringPeriodsSvc.isCreatingNewOffering = true;
        }

        $scope.detailForm = { };

        vm.init = function() {
            vm.redirectToTab();
        }
        
        vm.redirectToTab = function() {
            if(window.location.href.indexOf(vm.clientBaseUrl) > -1 && vm.needsRedirection)
            {
                for (let x of vm.routeMapping) {
                    if ((x.enabled === undefined || x.enabled()) && $localStorage?.userProfileLocal?.accessibleMenus?.indexOf(x.route) > -1) {
                        $state.go(x.url);
                        break;  // Navigate to First Route
                    }
                }
            }
        }

        vm.actionList = [
            {
                displayName: "Save",
                action: saveAwardWithoutExit,
                disabled: false,
                safeForReadOnly: false
            },
            {
                displayName: "Save & Exit",
                action: saveAwardAndExit,
                disabled: false,
                safeForReadOnly: false
            },
            {
                displayName: "Exit without Saving",
                action: exit,
                disabled: false
            },
            {
                displayName: 'ADD GRANT DATE AND GRANT DATE FMV',
                action: setGrantDateFMV,
                safeForReadOnly: false
            }
        ];

      
        function persistOfferingPeriod(shouldExitAfterwards) {

            // validations
            var isValid = vm.offeringPeriodsSvc.validationContext.isValid();
            var alert = { type: "", message: "" };
            var alert1 = { type: "", message: "" };
            var alert3 = {} as IAlert;
            var alert4 = {} as IAlert;
            var alert5 = {} as IAlert;
            var alert6 = {} as IAlert;
            uiAlertsService.clearAlerts();
            // general validation for both save and update
           isValid = vm.offeringPeriodsSvc.validationContext.isValid();
            if (!isValid)
            {
                vm.offeringPeriodsSvc.validationContext.persistTabErrors = true;
                alert.type = "danger";
                alert.message = "There are missing fields required for save. See the tabs and fields indicated below.";
                uiAlertsService.addNewAlert(alert);
                $scope.$broadcast("manualValidation", true);
            }
            // specific validation for profile tab
            if (!vm.offeringPeriodsSvc.offeringPeriod.electionSettings.allowPercentBasedContributions &&
                !vm.offeringPeriodsSvc.offeringPeriod.electionSettings.allowAmountBasedContributions) {
                alert1.message = "At least one type of Contribution under Payroll Deduction Elections must be selected.";
                vm.offeringPeriodsSvc.validationContext.electionSettingsForm = false;
            }
            else if (vm.offeringPeriodsSvc.offeringPeriod.electionSettings.allowPercentBasedContributions) {
              if (vm.offeringPeriodsSvc.offeringPeriod.electionSettings.minimumPercentBasedContribution >
                    vm.offeringPeriodsSvc.offeringPeriod.electionSettings.maximumPercentBasedContribution) {
                    alert3
                        .message =
                        "Minimum percent based contribution cannot exceed maximum percent based contribution.";
                    vm.offeringPeriodsSvc.validationContext.electionSettingsForm = false;
                    alert3.type = "danger";
                    uiAlertsService.addNewAlert(alert3);
                    $scope.$broadcast("manualValidation", true);

                }
            }
            
            if (vm.offeringPeriodsSvc.offeringPeriod.electionSettings.allowAmountBasedContributions) {
               if (vm.offeringPeriodsSvc.offeringPeriod.electionSettings.minimumAmountBasedContribution >
                    vm.offeringPeriodsSvc.offeringPeriod.electionSettings.maximumAmountBasedContribution) {
                    alert4
                        .message =
                        "Minimum amount based contribution cannot exceed maximum amount based contribution.";
                    vm.offeringPeriodsSvc.validationContext.electionSettingsForm = false;
                    alert4.type = "danger";
                    uiAlertsService.addNewAlert(alert4);
                    $scope.$broadcast("manualValidation", true);
                }
            }
        
            if (vm.offeringPeriodsSvc.offeringPeriod.electionSettings.participantWdContribSuspendOption === 'withdrawBeforeXDays') {
                if (isNaN(vm.offeringPeriodsSvc.offeringPeriod.electionSettings.withdrawBeforeXDays) || vm.offeringPeriodsSvc.offeringPeriod.electionSettings.withdrawBeforeXDays < 1) {
                    alert5.message =
                        "The numbers of days before which the participant withdraws should be greater than or equal to 1.";
                    vm.offeringPeriodsSvc.validationContext.electionSettingsForm = false;
                    alert5.type = "danger";
                    uiAlertsService.addNewAlert(alert5);
                    $scope.$broadcast("manualValidation", true);
                }
            }
            if (((!isNaN(vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.annualCashContributionLimit) && vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.annualCashContributionLimit > 0)
                || (!isNaN(vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.annualSharesLimit) && vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.annualSharesLimit > 0))
                && (vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.calendarFiscalYear == undefined || vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.calendarFiscalYear == null))
            {                
                alert6.message = "Annual limits being used, please select calendar or fiscal year limit";
                vm.offeringPeriodsSvc.validationContext.profileForm = false;
                alert6.type = "danger";
                uiAlertsService.addNewAlert(alert6);
                $scope.$broadcast("manualValidation", true);
                
            }

            if (alert1.message.length > 0) {
                vm.offeringPeriodsSvc.validationContext.persistTabErrors = true;
                alert1.type = "danger";
                uiAlertsService.addNewAlert(alert1);
                $scope.$broadcast("manualValidation", true);
            }

            if (uiAlertsService.alerts.length > 0) {
                return;
            }

            vm.offeringPeriodsSvc.isLoading = true;
            var savePromise;
            // save new grant details and check isValid
            if (vm.offeringPeriodsSvc.isCreatingNewOffering) {

                savePromise = vm.offeringPeriodsSvc.createAnOfferingPeriod(vm.offeringPeriodsSvc.offeringPeriod);
            } else {
                savePromise = vm.offeringPeriodsSvc
                                .saveOfferingPeriod(vm.offeringPeriodsSvc.selectedOfferingPeriodId,
                                    vm.offeringPeriodsSvc.offeringPeriod);
            }

            savePromise.then(function (results) {
                uiAlertsService.clearAlerts();


                if (shouldExitAfterwards) {
                    exit();
                } else {
                    if (vm.offeringPeriodsSvc.isCreatingNewOffering) {
                        window.location.href = '/em/Administration/ESPPOfferingPeriods/Detail/' + results.createdIds[0];
                    }
                    
                    uiAlertsService.createSavedAlert();

                }
            });

            savePromise.catch(function (err) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(err);
            });
            savePromise.finally(function () {
                vm.offeringPeriodsSvc.isLoading = false;

            });
        }


        function saveAwardWithoutExit() {
            persistOfferingPeriod(false);
        }

        function saveAwardAndExit() {
            persistOfferingPeriod(true);
        }

        function exit() {
            window.location.href = '/em/Administration/ESPPOfferingPeriods/Index';
        }

        function setGrantDateFMV() {
            var promise;
            promise = adminEsppOfferingPeriodsService.setGrantDateMV(vm.offeringPeriodsSvc.selectedOfferingPeriodId);
            promise.then(function (results) {
                const alert: IAlert = {
                    type: 'success',
                    message: 'Grant Date and Grant Date FMV successfully set.'
                };

                uiAlertsService.clearAlerts();
                uiAlertsService.addNewAlert(alert);
            },
                function (err) {
                    uiAlertsService.clearAlerts(alert);
                    uiAlertsService.createErrorAlert(err);
                });
        }


        function activateOP() {
            var getEnrollmentPeriods =  vm.offeringPeriodsSvc.getEnrollmentPeriods(vm.offeringPeriodsSvc.selectedOfferingPeriodId);
            getEnrollmentPeriods.then(function(result) {
                if (result.data.length === 0) {
                    uiAlertsService.clearAlerts();
                    const alert: IAlert = {
                        type: "danger",
                        message: "ERROR: Can't Activate Offering Period. There must be an Enrollment Period associated with the beginning of this Offering Period."
                    };

                    uiAlertsService.clearAlerts();
                    uiAlertsService.addNewAlert(alert);
                } else {
                    var uibModalInsance = $uibModal.open({
                        templateUrl:
                            "/em/Areas/Administration/Angular/ESPPOfferingPeriods/admin.esppOfferingPeriods.modal.activateOfferingPeriod.html",
                        controller: "adminEsppOfferingPeriodsActivateOPController",
                        controllerAs: "ctrl",
                        size: "xl",
                        backdrop: 'static',
                        keyboard: false
                    });
                }
            });
        };

        $scope.$watch(function () {
            return vm.currentState;
        },
        function (newVal, oldVal) {
            if (newVal) {
                vm.disabledBtnClass = vm.currentState === 'EnrollmentDetails' || ['Eligibility','EnrollmentHistory','Enrollment', 'EnrollmentPeriods', 'PurchasePeriods','PurchasePeriodsProfile', 'PurchasePeriodsContributions', 'PurchasePeriodsPurchases'].indexOf(vm.currentState) > -1 ? 'disabled-btn' : '';
            }
        });

    }
})();