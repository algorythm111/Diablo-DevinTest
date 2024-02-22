"use strict";
var settings;
(function (settings) {
    var utilities;
    (function (utilities) {
        var ParticpantAttributeController = /** @class */ (function () {
            function ParticpantAttributeController($scope, $uibModalInstance, retirementEligibilitySvc, validationService) {
                this.$scope = $scope;
                this.$uibModalInstance = $uibModalInstance;
                this.retirementEligibilitySvc = retirementEligibilitySvc;
                this.validationService = validationService;
                this.isLoading = false;
                this.alerts = [];
                this.isLoading = false;
                this.categories = this.retirementEligibilitySvc.categories;
                this.attributes = this.retirementEligibilitySvc.participantAttributes;
            }
            Object.defineProperty(ParticpantAttributeController.prototype, "currentScope", {
                get: function () {
                    return this.$scope;
                },
                enumerable: false,
                configurable: true
            });
            ParticpantAttributeController.prototype.add = function () {
                var participantAttribute = {};
                participantAttribute.categories = this.categories;
                this.attributes.push(participantAttribute);
            };
            ;
            ParticpantAttributeController.prototype.deleteRow = function (i) {
                this.attributes.splice(i, 1);
            };
            ;
            ParticpantAttributeController.prototype.saveAndClose = function () {
                this.$uibModalInstance.close({ attributes: this.attributes, updatedSuccessful: true });
            };
            ParticpantAttributeController.prototype.cancel = function () {
                this.$uibModalInstance.dismiss('cancel');
            };
            ParticpantAttributeController.$inject = [
                "$scope",
                "$uibModalInstance",
                "retirementEligibilitySvc",
                "validationService"
            ];
            return ParticpantAttributeController;
        }());
        utilities.ParticpantAttributeController = ParticpantAttributeController;
        angular.module("settings.util")
            .controller("settingsUtilParticpantAttributeController", ParticpantAttributeController);
    })(utilities = settings.utilities || (settings.utilities = {}));
})(settings || (settings = {}));
//# sourceMappingURL=settings.util.retirementeligibility.ctrl.participantAttribute.js.map