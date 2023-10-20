(function () {
    "use strict";

    angular.module("settings.accounting").controller("settingsAccountingEsppForfPercentDetailsController", ctrlFn);

    ctrlFn.$inject = ["forfPercentage", "settingsEsppForfeiturePercentageService", "validationService", "$uibModalInstance", "modalAlertService", "$q", "$scope", "$localStorage"];

    function ctrlFn(forfPercentage, settingsEsppForfeiturePercentageService, validationService, $uibModalInstance, modalAlertService, $q, $scope, $localStorage) {
        var vm = this;
        vm.forfPercent = forfPercentage;
        vm.valSvc = validationService;
        vm.forfeiturepercentage = {};
        vm.forfeitureOptions = [];
        vm.alerts = [];
        currentContext.set("SETTINGS.ACCOUNTING.ESPPFORFEITUREPERCENTAGEDETAIL");
        
        vm.loadforfeitureoptions = function () {
            var promise = settingsEsppForfeiturePercentageService.getForfeitureOptions();
            promise.then(function (data) {
                vm.forfeitureOptions = settingsEsppForfeiturePercentageService.massageOptionsData(data);
                data.ppMonths.unshift({ id: "0", value: "ALL" });
                data.experienceGroups.unshift({ id: "0", value: "ALL" });
                console.log(data);
                vm.ppMonths = data.ppMonths;
                vm.experienceGroups = data.experienceGroups;
            });
            return promise;
        }

        vm.loadData = function () {
            let promises: {
                feiturePercentage?: Promise<any>,
                options?: Promise<any>
            } = {};

            promises.feiturePercentage = settingsEsppForfeiturePercentageService.getEsppForfeiturePercentage(vm.forfPercent.id);
            promises.options = vm.loadforfeitureoptions();
            $q.all(promises).then(function (results) {
                vm.forfeiturepercentage = results.feiturePercentage;
                vm.forfeiturepercentage.asofdate = new Date(vm.forfeiturepercentage.asofdate);
            });
        }

        var forfeiturePromise = vm.loadData();

        vm.validationContext = {
            updateEsppForfeiturePercentageForm: true
        };

        vm.saveAndClose = function () {
            var isValid = vm.validationContext.updateEsppForfeiturePercentageForm;
            if (isValid) {
                $uibModalInstance.close(vm.forfeiturepercentage);
            } else {
                modalAlertService.clearAlerts();
                var alert = {
                    type: 'danger',
                    message: 'Please fix all the issues before updating forfeiture percentage.'
                };
                modalAlertService.addNewAlert(alert);
                $scope.$broadcast("updateEsppForfeiturePercentageFormValidation", true);
            }
        };

        vm.cancel = function () {
            modalAlertService.clearAlerts();
            $uibModalInstance.dismiss('cancel');
        };

        // validation
        $scope.$watch('updateEsppForfeiturePercentageForm.$valid', function (value) {
            if (!angular.isUndefined(value)) {
                vm.validationContext.updateEsppForfeiturePercentageForm = value;
            }
        });

        $scope.$on("updateEsppForfeiturePercentageFormValidation", function () {
            vm.valSvc.setFormDirty($scope.updateEsppForfeiturePercentageForm);
        });
    }
})();