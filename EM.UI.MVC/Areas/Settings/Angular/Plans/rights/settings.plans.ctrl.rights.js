"use strict";
var settings;
(function (settings) {
    var plans;
    (function (plans) {
        var SettingsPlansRightsController = /** @class */ (function () {
            function SettingsPlansRightsController(planService, $scope, validationService) {
                this.planService = planService;
                this.$scope = $scope;
                this.validationService = validationService;
                this.yesNoOptions = [
                    { value: true, label: 'Yes' },
                    { value: false, label: 'No' }
                ];
                planService.validationContext.activeForm = 'Rights';
                $scope.$watch('rightsForm.$valid', function (value) {
                    if (!angular.isUndefined(value)) {
                        planService.validationContext.rightsForm = value;
                        //Force the field validation
                        if (planService.validationContext.persistTabErrors) {
                            validationService.setFormDirty($scope.rightsForm);
                        }
                    }
                });
                $scope.$on("manualValidation", function (event, data) {
                    validationService.setFormDirty($scope.rightsForm);
                });
            }
            Object.defineProperty(SettingsPlansRightsController.prototype, "showAccelerationPercent", {
                get: function () {
                    return this.planService.planDetail.vestingAccelerates;
                },
                enumerable: true,
                configurable: true
            });
            SettingsPlansRightsController.$inject = [
                "planSvc",
                "$scope",
                "validationService"
            ];
            return SettingsPlansRightsController;
        }());
        (function () {
            angular.module("settings.plans")
                .controller("settingsPlansRightsController", SettingsPlansRightsController);
        })();
    })(plans = settings.plans || (settings.plans = {}));
})(settings || (settings = {}));
//# sourceMappingURL=settings.plans.ctrl.rights.js.map