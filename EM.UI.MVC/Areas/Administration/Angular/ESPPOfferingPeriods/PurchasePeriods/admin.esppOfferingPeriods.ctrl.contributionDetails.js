(function () {

    'use strict';

    angular.module("admin.esppOfferingPeriods").controller("adminEOPPurchasePeriodsContributionDetailsController", ctrlFn);

    ctrlFn.$inject = ["adminEsppOfferingPeriodsService", "modalAlertService", "$timeout", "$uibModalInstance", "contribution", "isCreatingNew", "$scope", "validationService", "$localStorage"];

    function ctrlFn(adminEsppOfferingPeriodsService, modalAlertService, $timeout, $uibModalInstance, contribution, isCreatingNew, $scope, validationService, $localStorage) {

        $scope.contributionForm = {};
        modalAlertService.clearAlerts();

        var vm = this;
        var profileStorage = $localStorage["userProfileLocal"];
        vm.readOnlyUser = Number(profileStorage["securityLevel"]) === 1;
        vm.offeringPeriodsSvc = adminEsppOfferingPeriodsService;

        vm.isLoadingModal = false;
        vm.isCreatingNew = isCreatingNew;
        vm.contribution = {};

        if ($localStorage.userProfileLocal.hideEqhCode === 'Y' &&
            ($localStorage.userProfileLocal.roleId === 23 || $localStorage.userProfileLocal.roleId === 30741)) {
            vm.showIcon = true;
            vm.eqhCodeVisible = false;
        } else {
            vm.showIcon = false;
            vm.eqhCodeVisible = true;
        }

        $scope.eqhTypeAheadLabel = function (eq) {
            var label = "";
			var ownerName = eq.ownerName ? eq.ownerName : ''; // owner name could be undefined, so convert it to ''
            if (!vm.showIcon) {
                label = eq.firstName + ' ' + eq.lastName + ' (' + eq.equityHolderCode + ') ' + ownerName;
            } else {
                label = eq.firstName + ' ' + eq.lastName;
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

        vm.pickparticipant = function ($item) {
            vm.isParticipantEditable = false;
            vm.participant = $item;
            if (vm.participant.equityHolderCompanyInfo.terminationDate) {
                vm.participant.equityHolderCompanyInfo
                    .terminationDate = new Date(vm.participant.equityHolderCompanyInfo.terminationDate);
            }
            var firstName = $item.firstName ? $item.firstName : ""; // first, last and owner name could be undefined, so convert it to ""
            var lastName = $item.lastName ? $item.lastName : "";
            var ownerName = $item.ownerName ? $item.ownerName : "";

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
                    vm.participantSearchName = lastName + ", " + firstName + " (" + $item.equityHolderCode + ") " + ownerName;
                } else {
                    vm.participantSearchName = "(" + $item.equityHolderCode + ") " + ownerName;
                }
                vm.lastSearchedName = vm.participantSearchName;
            }
            vm.contribution.equityHolder = $item;
        };

        if (!isCreatingNew) {
            var equityHolderPromise = vm.offeringPeriodsSvc.getContributionParticipantList(vm.contribution.equityHolderCode,vm.offeringPeriodsSvc.selectedOfferingPeriodId, vm.offeringPeriodsSvc.selectedPurchasePeriodId);
            equityHolderPromise.then(function(result)
                {
                    vm.pickparticipant(result[0]);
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
            var alert = {};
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
                transactionType: "Employee Contribution" // default
            };
        }

    }

})();