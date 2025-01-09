(function () {

    'use strict';

    angular.module("admin.esppOfferingPeriods").controller("adminEOPPurchasePeriodsContributionDetailsController", ctrlFn);

    ctrlFn.$inject = ["adminEsppOfferingPeriodsService", "modalAlertService", "$timeout", "$uibModalInstance", "contribution", "isCreatingNew", "$scope", "validationService", "$localStorage", "roleEnum"];

    function ctrlFn(adminEsppOfferingPeriodsService, modalAlertService, $timeout, $uibModalInstance, contribution, isCreatingNew, $scope, validationService, $localStorage, roleEnum) {

        $scope.contributionForm = {};
        modalAlertService.clearAlerts();

        var vm = this;
        var profileStorage = $localStorage["userProfileLocal"];
        vm.readOnlyUser = Number(profileStorage["securityLevel"]) === 1;
        vm.offeringPeriodsSvc = adminEsppOfferingPeriodsService;

        vm.isLoadingModal = false;
        vm.isCreatingNew = isCreatingNew;
        vm.contribution = {};

        vm.isMultiCurrencyEnabled = function() {
            return $localStorage.userProfileLocal.companyCurrencySettings?.allowMultiCurrency;
        }

        if (vm.isMultiCurrencyEnabled()) {
            vm.companyCurrencies = $localStorage.userProfileLocal.companyCurrencySettings.currencies;
            vm.planSecurityCurrency = vm.offeringPeriodsSvc.planSecurityCurrency;
            vm.loadingRate = false;
        }

        if ($localStorage.userProfileLocal.hideEqhCode === 'Y' &&
            ($localStorage.userProfileLocal.roleId === roleEnum.ESPP_Plan_Admin)) {
            vm.showIcon = true;
            vm.eqhCodeVisible = false;
        } else {
            vm.showIcon = false;
            vm.eqhCodeVisible = true;
        }

        $scope.eqhTypeAheadLabel = function (eq) {
            var label = "";
			var ownerName = eq.ownerName ? eq.ownerName : ''; // owner name could be undefined, so convert it to ''
            var firstName = eq.firstName ? eq.firstName : '';
            var lastName = eq.lastName ? eq.lastName : '';
            var equityHolderCode = eq.equityHolderCode ? eq.equityHolderCode : '';
            if (!vm.showIcon) {
                label = firstName + ' ' + lastName + ' (' + equityHolderCode + ') ' + ownerName;
            }
            else {
                label = firstName + ' ' + lastName;
            }
            return label;
        }

        if (isCreatingNew) {
            vm.contribution = initContribution();
        } else {
            vm.contribution = contribution;
            vm.contribution.contributionDate = new Date(vm.contribution.contributionDate);
        }

        // variables for typeahead search
        vm.isOnFocus = true;
        vm.loadingparticipant = false;
        vm.noparticipantFound = false;
        vm.participantSearchName = "";
        vm.isParticipantEditable = true;
        vm.lastSearchedName = "";

        vm.participantTypeAheadFormat = function (model) {
            if (vm.participant && vm.participant.constructor === Array) {
                for (var i = 0; i < vm.proxyparticipant.length; i++) {
                    var cur = vm.participant[i];
                    if (model === cur.id) {
                        return cur.firstName + " " + cur.lastName + " (" + cur.equityHolderCode + ")";
                    }
                }
            }
            return model;
        };

        vm.pickparticipant = function ($item, skipCurrencyDefaulting: boolean = false) {
            vm.isParticipantEditable = false;
            vm.participant = $item;
            if (vm.participant.equityHolderCompanyInfo.terminationDate) {
                vm.participant.equityHolderCompanyInfo
                    .terminationDate = new Date(vm.participant.equityHolderCompanyInfo.terminationDate);
            }
            var firstName = $item.firstName ? $item.firstName : ""; // first, last and owner name could be undefined, so convert it to ""
            var lastName = $item.lastName ? $item.lastName : "";
            var ownerName = $item.ownerName ? $item.ownerName : "";
            var equityHolderCode = $item.equityHolderCode ? $item.equityHolderCode : "";

            if (!vm.eqhCodeVisible) {
                var buffer = "**********";
                if (firstName && lastName) {
                    vm.participantSearchName = lastName + ", " + firstName + " (" + buffer + ")";
                } else {
                    vm.participantSearchName = "(" + buffer + ") " + ownerName;
                }
                vm.lastSearchedName = vm.participantSearchName;
            } else {
                if (firstName && lastName) {
                    vm.participantSearchName = lastName + ", " + firstName + " (" + equityHolderCode + ") " + ownerName;
                } else {
                    vm.participantSearchName = "(" + equityHolderCode + ") " + ownerName;
                }
                vm.lastSearchedName = vm.participantSearchName;
            }
            vm.contribution.equityHolder = $item;
            if (!skipCurrencyDefaulting) vm.getEnrollmentCurrency($item.id);
        };

        vm.getEnrollmentCurrency = (equityHolderId: number) => {
            if (!vm.isMultiCurrencyEnabled()) return;
            let enrollmentCurrencyPromise = vm.offeringPeriodsSvc.getEnrollmentCurrency(vm.offeringPeriodsSvc.selectedOfferingPeriodId, vm.offeringPeriodsSvc.selectedPurchasePeriodId, equityHolderId);
            vm.isLoadingModal = true;
            enrollmentCurrencyPromise.then((result) => {
                vm.contribution.contributionCurrency = (result.value && result.value) != '' ? result.value : vm.planSecurityCurrency;
                vm.getCurrencyExchangeRate();
            }).catch((ex) => {
                vm.contribution.contributionCurrency = vm.planSecurityCurrency;
            }).finally(() => {
                vm.isLoadingModal = false;
            });
        }

        if (!isCreatingNew) {
            var equityHolderPromise = vm.offeringPeriodsSvc.getContributionParticipantList(vm.contribution.equityHolderCode,vm.offeringPeriodsSvc.selectedOfferingPeriodId, vm.offeringPeriodsSvc.selectedPurchasePeriodId);
            equityHolderPromise.then(function(result)
                {
                    vm.pickparticipant(result[0], true);
                }
            );
           
            
        }

        vm.resetToSuccessfulSearch = function () {
            vm.participantSearchName = vm.lastSearchedName;
            vm.isOnFocus = false;
            $timeout(function () {
                vm.loadingparticipant = false;
                vm.noparticipantFound = false;
            },
                500);
        }

        vm.startEditingParticipant = function () {
            vm.isParticipantEditable = true;
        }

        vm.save = function () {
            var alert = {} as IAlert;
            modalAlertService.clearAlerts();
            var activeForm = $scope.contributionForm;
            if (activeForm.$valid) {
                vm.isLoadingModal = true;
                // set values
                vm.contribution.purchasePeriodId = vm.offeringPeriodsSvc.selectedPurchasePeriodId;
                var promise = vm.offeringPeriodsSvc
                    .createOrUpdateContribution(vm.offeringPeriodsSvc.selectedOfferingPeriodId,
                        vm.offeringPeriodsSvc.selectedPurchasePeriodId,
                        vm.contribution);

                modalAlertService.createSavingAlert();
                promise.then(function(result) {
                    modalAlertService.clearAlerts();
                    $uibModalInstance.close(true);
                });
                promise.catch(function(errors) {
                    modalAlertService.clearAlerts();
                    modalAlertService.createErrorAlert(errors);
                });
                promise.finally(function() {
                    vm.isLoadingModal = false;
                });
            } else {
                alert.type = "danger";
                alert.message = "There are missing fields or fields with wrong values required for save. See fields indicated below.";
                modalAlertService.clearAlerts();
                modalAlertService.addNewAlert(alert);
                validationService.setFormDirty($scope.contributionForm);
            }
           
        }

        vm.cancel = function () {
            $uibModalInstance.dismiss();
        }

        function initContribution() {
            return {
                equityHolder: {},
                contributionDate: null,
                esppContributionType: "",
                amount: 0,
                id: 0,
                purchasePeriodId: 0,
                transactionType: "Employee Contribution", // default
                ...(vm.isMultiCurrencyEnabled() && {
                    contributionAmountInput: null,
                    contributionCurrency: vm.planSecurityCurrency,
                    currencyExchangeRate: null
                })
            };
        }

        vm.changeContributionCurrency = (isoSymbol) => {
            vm.contribution.contributionCurrency = isoSymbol;
            vm.getCurrencyExchangeRate();
        }

        vm.calculateContributionAmount = () => {
            if (!vm.isMultiCurrencyEnabled()) return;
            vm.contribution.amount = vm.contribution.contributionAmountInput * vm.contribution.currencyExchangeRate;
        }

        vm.calculateExchangeRate = () => {
            if (!vm.isMultiCurrencyEnabled()) return;
            vm.contribution.currencyExchangeRate = vm.contribution.amount / vm.contribution.contributionAmountInput;
        }

        vm.contributionDateChange = () => {
            if (!vm.isMultiCurrencyEnabled()) return;
            $timeout(() => vm.getCurrencyExchangeRate());
        }

        vm.getCurrencyExchangeRate = () => {
            if (!(vm.isMultiCurrencyEnabled() && vm.contribution.contributionDate && vm.contribution.contributionCurrency)) return;
            if (vm.contribution.contributionCurrency === vm.planSecurityCurrency) {
                vm.contribution.currencyExchangeRate = 1;
                vm.calculateContributionAmount();
                return;
            }
            let currrencyExchangeRatePromise = vm.offeringPeriodsSvc.getCurrencyExchangeRate(vm.contribution.contributionCurrency, vm.planSecurityCurrency, vm.contribution.contributionDate as Date);
            this.loadingRate = true;
            currrencyExchangeRatePromise.then((result) => {
                vm.contribution.currencyExchangeRate = result.value ?? 0;
            }).catch((ex) => {
                vm.contribution.currencyExchangeRate = null;
            }).finally(() => {
                vm.calculateContributionAmount();
                this.loadingRate = false;
            });

        }

    }

})();