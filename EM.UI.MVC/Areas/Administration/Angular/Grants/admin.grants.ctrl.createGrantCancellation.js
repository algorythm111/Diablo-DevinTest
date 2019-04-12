(function () {
    'use strict';

    angular.module('admin.grants').controller('adminCreateGrantsCancellationsController', ctrlFn);

    ctrlFn.$inject = ['$uibModalInstance', 'grantService', 'cancellationInfo', 'modalAlertService', 'validationService', '$scope', '$timeout'];


    function ctrlFn($uibModalInstance, grantService, cancellationInfo, modalAlertService, validationService, $scope, $timeout) {
        var vm = this;
        vm.cancellation = {};
        vm.grantService = grantService;
        vm.baseType = cancellationInfo.baseType;
        var awardId = cancellationInfo.id;
        vm.valSvc = validationService;
        vm.alerts = [];

        vm.validationContext = {
            createNewCancellation: true
        }

        if (vm.baseType === 'option') {
            vm.cancellation.availableSharesToCancel = vm.grantService.grant.shareBalance;
            vm.cancellation.sharesCancelled = vm.grantService.grant.shareBalance;
        } else {
            vm.cancellation.availableSharesToCancel = 0;
        }

        vm.getSharesForCancellation = function () {
            if (vm.baseType !== 'option') {
                $timeout(function () {
                    if (vm.cancellation.cancellationDate) {
                        vm.loadingShareBalance = true;
                        var avalilableSharesToCancel =
                            vm.grantService.getAvailableSharesToCancelForAwards(awardId,
                                vm.cancellation.cancellationDate);
                        avalilableSharesToCancel.then(function (result) {
                            vm.cancellation.availableSharesToCancel = result.value;
                        });
                        avalilableSharesToCancel.finally(function () {
                            vm.loadingShareBalance = false;
                        });
                    }
                });
            }
        };

        vm.saveAndClose = function () {
            var isValid = vm.validationContext.createNewCancellation;
            if (isValid) {
                $uibModalInstance.close(vm.cancellation);
            } else {
                modalAlertService.clearAlerts();
                var alert = {
                    type: 'danger',
                    message: 'Please fix all the issues before the cancellation.'
                };
                modalAlertService.addNewAlert(alert);
                $scope.$broadcast("createNewCancellationValidation", true);
            }
        };

        vm.cancel = function () {
            modalAlertService.clearAlerts();
            $uibModalInstance.dismiss('cancel');
        };

        // validation
        $scope.$watch('createNewCancellation.$valid', function (value) {
            if (!angular.isUndefined(value)) {
                vm.validationContext.createNewCancellation = value;
            }
        });

        $scope.$on("createNewCancellationValidation", function (event, data) {
            vm.valSvc.setFormDirty($scope.createNewCancellation);
        });
    }
})();