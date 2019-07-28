(function () {

    'use strict';

    angular.module('admin.grants').controller('adminGrantsDeuVestingScheduleController', ctrlFn);

    ctrlFn.$inject = ["$uibModalInstance", "$scope", "grantService", "$q", "modalAlertService", "divEquivId", "$localStorage"];
    function ctrlFn($uibModalInstance, $scope, grantService, $q, modalAlertService, divEquivId, $localStorage) {
        modalAlertService.clearAlerts();

        var alert = { type: "", message: "" };
        var vm = this;
        vm.deuVestingScheduleDetails = {};
        vm.selectedAsOfDate = null;
        vm.totalShares = 0;

        vm.precision = $localStorage.userProfileLocal.deuPrecision;

        initVestingScheduleData();

        function initVestingScheduleData() {
            vm.isLoadingModal = true;
            var getPromise = grantService.getDEUVestingScheduleDetails(divEquivId);
            getPromise.then(function (result) {

                vm.deuVestingScheduleDetails = result.data;
                if (vm.deuVestingScheduleDetails.recordDate) {
                    vm.deuVestingScheduleDetails.recordDate = new Date(vm.deuVestingScheduleDetails.recordDate);
                }
                vm.selectedAsOfDate = vm.deuVestingScheduleDetails.vestingScheduleAsOfDates[0];
                vm.deuVestingScheduleDetails.deVestingSegments.forEach(function (deVestingSegment) {
                    deVestingSegment.vestDate = new Date(deVestingSegment.vestDate);                    
                    vm.totalShares += deVestingSegment.shares;
                });
            });
            getPromise.catch(function (err) {

                modalAlertService.clearAlerts();
                alert.type = "danger";
                alert.message = "Error while getting deu vesting schedule info.";
                modalAlertService.addNewAlert(alert);
            });
            getPromise.finally(function () {
                vm.totalShares = +vm.totalShares.toFixed(vm.precision);
                vm.isLoadingModal = false;
            });
        }

        vm.queryVestingSegment = function (asOfDate) {
            vm.isLoadingModal = true;

            var convertedDate = angular.copy(new Date(asOfDate)); // parameter asOfDate is string. Convert to date to prevent timezone problem 
            var getPromise = grantService.getDEVestingSegments(divEquivId, convertedDate, vm.deuVestingScheduleDetails.deVestingSegments);
            getPromise.then(function (result) {
                var deVestingSegments = result.data;
                vm.totalShares = 0;
                deVestingSegments.forEach(function(deVestingSegment) {
                    deVestingSegment.vestDate = new Date(deVestingSegment.vestDate);
                    vm.totalShares += deVestingSegment.shares;
                });
                vm.deuVestingScheduleDetails.deVestingSegments = deVestingSegments;
            });
            getPromise.catch(function (err) {
                modalAlertService.clearAlerts();
                alert.type = "danger";
                alert.message = "Error while getting deu vesting segment info.";
                modalAlertService.addNewAlert(alert);
            });
            getPromise.finally(function () {
                vm.totalShares = +vm.totalShares.toFixed(vm.precision);
                vm.isLoadingModal = false;
            });
        }

        vm.saveVestingSchedule = function () {
            modalAlertService.clearAlerts();
            // validation
            alert = { type: "danger", message: ""};
            
            var activeForm = $scope.deuScheduleForm;
            if (activeForm.$invalid) {
                alert.message = "There are missing fields required for save. See the fields indicated below.";
                modalAlertService.addNewAlert(alert);
                return;
            }
            var segmentShareTotal = 0;
            vm.deuVestingScheduleDetails.deVestingSegments.forEach(function(deVestingSegment) {
                segmentShareTotal += deVestingSegment.shares;
            });

            segmentShareTotal = +segmentShareTotal.toFixed(vm.precision);

            if (segmentShareTotal > vm.totalShares) {
                alert.message = "The shares in tranches do not add up to the total shares.";
                modalAlertService.addNewAlert(alert);
                return;
            }

            vm.isLoadingModal = true;

            modalAlertService.clearAlerts();
            modalAlertService.createSavingAlert();
            var convertedDate = angular.copy(new Date(vm.selectedAsOfDate));
            var putPromise = grantService
                .updateDEVestingSegments(divEquivId, convertedDate, vm.deuVestingScheduleDetails.deVestingSegments);
            putPromise.then(function(result) {
                if (result.successful) {
                    $uibModalInstance.close();
                } else {
                    if (result.errors && result.errors.length > 0) {
                        result.errors.forEach(function(err) {
                            alert = { type: 'danger', message: err };
                            modalAlertService.addNewAlert(alert);
                        });
                    }
                }
            });
            putPromise.catch(function (err) {
                modalAlertService.clearAlerts();
                modalAlertService.createErrorAlert(err);
            });
            putPromise.finally(function() {
                vm.isLoadingModal = false;
            });

        }

        vm.exitModal = function () {
            $uibModalInstance.dismiss();
        }

        vm.onVestingScheduleSharesChange = function(index) {
            vm.deuVestingScheduleDetails.deVestingSegments[index].shares =
                +vm.deuVestingScheduleDetails.deVestingSegments[index].shares.toFixed(vm.precision);
        };

    }


})();