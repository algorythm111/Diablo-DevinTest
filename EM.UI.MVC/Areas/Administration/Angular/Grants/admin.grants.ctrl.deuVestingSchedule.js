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
        vm.totalCashDeu = 0;  //cash accrued type only
        vm.totalCashDeuInterest = 0;  //cash accrued type only
        vm.totalCashPlusInterest = 0;  //cash accrued type only
        vm.totalCashDeuEarned = 0;
        vm.totalCashDeuUnEarned = 0;
        vm.totalCancelledCashPlusInterest = 0;

        vm.precision = $localStorage.userProfileLocal.deuPrecision;
        vm.cashPrecision = 2;


        initVestingScheduleData();

        function initVestingScheduleData() {
            vm.isLoadingModal = true;
            vm.showCashColumn = false;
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
                    vm.totalCashDeu += deVestingSegment.cashDeu;
                    vm.totalCashDeuInterest += deVestingSegment.cashDeuInterest;
                    vm.totalCashPlusInterest += deVestingSegment.cashDeu + deVestingSegment.cashDeuInterest;
                });

                vm.totalCashDeu = (parseFloat(vm.totalCashDeu)).toFixed(vm.cashPrecision);
                vm.totalCashDeuInterest = (parseFloat(vm.totalCashDeuInterest)).toFixed(vm.cashPrecision);
                vm.totalCashPlusInterest = (parseFloat(vm.totalCashPlusInterest)).toFixed(vm.cashPrecision);
                vm.totalCashDeuEarned = (parseFloat(vm.deuVestingScheduleDetails.earnedCash)).toFixed(vm.cashPrecision);
                vm.totalCashDeuUnEarned = (parseFloat(vm.deuVestingScheduleDetails.unearnedCash)).toFixed(vm.cashPrecision);
                vm.totalCancelledCashPlusInterest =
                    (parseFloat(vm.deuVestingScheduleDetails.cancelledCashPlusInterest)).toFixed(vm.cashPrecision);
                vm.deuVestingScheduleDetails.deVestingSegments.forEach(function (deVestingSegment) {
                    // conform to 2 decimals in each segment now that totals are all summed and formatted
                    deVestingSegment.cashDeu = (parseFloat(deVestingSegment.cashDeu)).toFixed(vm.cashPrecision);
                    deVestingSegment.cashDeuInterest = (parseFloat(deVestingSegment.cashDeuInterest)).toFixed(vm.cashPrecision);
                });
                
                if (vm.deuVestingScheduleDetails.divEquivType === "A") {
                    vm.showCashColumn = true;
                    vm.deuVestingScheduleDetails.isScheduleEditable = false;
                }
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
                var errorFields = [];
                for (var error in activeForm.$error) {
                    if (activeForm.$error.hasOwnProperty(error)) {
                        activeForm.$error[error].forEach(function (err) {
                                var field = { errType: error, segment: parseInt(err.$name.split('-')[1]) + 1 };
                                errorFields.push(field);
                        });
                    }
                }
                errorFields.sort(function(a, b) {
                    return a.segment - b.segment;
                }).forEach(function (errorField) {
                    var alertError = { type: "danger", message: "" };
                    switch (errorField.errType) {
                        case 'inputNumberPrecisionValidationForbiddenValue':
                            alertError.message = 'The shares field with seg#' + errorField.segment + ' has the wrong precision. The maximum precision allowed here is ' + vm.precision + '.';
                            break;
                        case 'required':
                            alertError.message = 'The shares field with seg#' + errorField.segment + ' is required.';
                            break;
                    default:
                    }
                    modalAlertService.addNewAlert(alertError);
                });
                return;
            }
            var segmentShareTotal = 0;
            vm.deuVestingScheduleDetails.deVestingSegments.forEach(function(deVestingSegment) {
                segmentShareTotal += deVestingSegment.shares;
            });

            segmentShareTotal = +segmentShareTotal.toFixed(vm.precision);

            if (segmentShareTotal !== vm.totalShares) {
                alert.message = "The shares in tranches do not add up to the total shares.";
                modalAlertService.addNewAlert(alert);
                return;
            }

            // we do not allow to save changes for cash accrued due to interest calculation

            vm.isLoadingModal = true;

            modalAlertService.clearAlerts();
            modalAlertService.createSavingAlert();
            vm.deuVestingScheduleDetails.selectedAsOfDate = angular.copy(new Date(vm.selectedAsOfDate));
            vm.deuVestingScheduleDetails.divEquivId = divEquivId;
            var putPromise = grantService
                .updateDEUVestingScheduleDetails(vm.deuVestingScheduleDetails);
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