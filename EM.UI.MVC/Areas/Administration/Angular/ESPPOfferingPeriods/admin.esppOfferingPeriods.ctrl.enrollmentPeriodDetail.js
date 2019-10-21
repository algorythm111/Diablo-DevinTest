(function () {

    'use strict';

    angular.module('admin.esppOfferingPeriods').controller('adminEsppOfferingPeriodsEnrollmentPeriodDetailController', ctrlFn);

    ctrlFn.$inject = ["adminEsppOfferingPeriodsService", "$uibModal", "$uibModalInstance", "modalAlertService", "enrollmentPeriod", "isCreatingNew", "$scope", "validationService", "$localStorage", "isReadOnly"];

    function ctrlFn(adminEsppOfferingPeriodsService, $uibModal, $uibModalInstance, modalAlertService, enrollmentPeriod, isCreatingNew, $scope, validationService, $localStorage, isReadOnly) {

        modalAlertService.clearAlerts();

        $scope.enrollmentPeriodForm = {};
        var vm = this;
        var profileStorage = $localStorage["userProfileLocal"];
        vm.safeForReadOnly = isReadOnly.getReadOnly();

        vm.offeringPeriodsSvc = adminEsppOfferingPeriodsService;
        vm.isLoadingModal = true;

        var promise = vm.offeringPeriodsSvc.getPurchasePeriods(vm.offeringPeriodsSvc.selectedOfferingPeriodId);
        promise.then(function (result) {
            vm.isLoadingModal = true;
            vm.offeringPeriodsSvc.offeringPeriod.purchasePeriods = result.data;
            modalAlertService.clearAlerts();
        });
        promise.catch(function(errors) {
            modalAlertService.clearAlerts();
            modalAlertService.createErrorAlert(errors);
            vm.isLoadingModal = false;
        });
        promise.finally(function() {
            vm.isLoadingModal = false;
        });

        if (isCreatingNew) {
            // create new
            vm.enrollmentPeriod = {
                enrollmentNumber: null,
                appliesToPurchasePeriod: null,
                beginDate: null,
                endDate: null,
                description: "",
                status: "Active",
                closeDayCutOffTime: "00:00a",
                prefix: "1",
                offeringPeriodId: vm.offeringPeriodsSvc.selectedOfferingPeriodId
            }
        } else {
            vm.enrollmentPeriod = enrollmentPeriod;
            if (angular.isDefined(vm.enrollmentPeriod.beginDate)) {
                vm.enrollmentPeriod.beginDate = new Date(vm.enrollmentPeriod.beginDate);
            }
            if (angular.isDefined(vm.enrollmentPeriod.endDate)) {
                vm.enrollmentPeriod.endDate = new Date(vm.enrollmentPeriod.endDate);
            }

        }

        vm.save = function () {
            var alert = {};
            modalAlertService.clearAlerts();
            // validation
            var activeForm = $scope.enrollmentPeriodForm;
            if (activeForm.$valid) {
                vm.isLoadingModal = true;
                var promise;
                if (isCreatingNew) {
                    promise = vm.offeringPeriodsSvc
                        .createEnrollmentPeriod(vm.offeringPeriodsSvc.selectedOfferingPeriodId, vm.enrollmentPeriod);
                } else {
                    promise = vm.offeringPeriodsSvc
                        .updateEnrollmentPeriod(vm.offeringPeriodsSvc.selectedOfferingPeriodId,
                            vm.enrollmentPeriod.id,
                            vm.enrollmentPeriod);
                }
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
                alert.message = "";
                if (angular.isDefined($scope.enrollmentPeriodForm.$error.maxlength)) {
                    if ($scope.enrollmentPeriodForm.$error.maxlength.length > 0) {
                        alert.message = "Enrollment Period Number cannot be greater than 15 digits.  "
                    }
                }
                if (angular.isDefined($scope.enrollmentPeriodForm.$error.required)) {
                    if ($scope.enrollmentPeriodForm.$error.required.length > 0) {
                        alert.message = alert.message + "There are missing fields required for save. See fields indicated below."
                    }
                }
                modalAlertService.clearAlerts();
                modalAlertService.addNewAlert(alert);
                validationService.setFormDirty($scope.enrollmentPeriodForm);
            }

        }

        vm.cancel = function() {
            $uibModalInstance.dismiss();
        }
    }


})();