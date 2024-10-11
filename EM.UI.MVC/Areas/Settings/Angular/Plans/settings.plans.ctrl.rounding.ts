(() => {
    interface IScope extends ng.IScope {
        roundingForm: ng.IFormController,
    }

    class SettingsPlansRoundingController {

        // accordion controls
        toggleAllText = "Collapse All";
        precision = { open: true };
        shareCalc = { open: true };
        sharePayment = { open: true };

        calculationRoundingRuleOptions = ["Down", "Standard 5/4", "Up"];
        paymentRoundingRuleOptions = ["Down", "Up"];
        downResidualAmountOptions = ["Round Down and Collect", "Round Down and Ignore"];
        upResidualAmountOptions = ["Round Up and Pay Out", "Round Up and Place in Taxes", "Round Up and Ignore"];
        wtcPaymentOptions = [...this.downResidualAmountOptions, ...this.upResidualAmountOptions];

        // Injection notation needed for proper minification
        static readonly $inject = [
            "planSvc",
            "$scope",
            "validationService",
        ];

        constructor(
            private readonly planService: settings.plans.PlanService,
            private readonly $scope: IScope,
            private readonly valSvc: ValidationService,
        ) {
            this.planService.validationContext.activeForm = 'Rounding';

            // validation
            this.$scope.$watch('roundingForm.$valid', (value) => {
                if (!angular.isUndefined(value) && this.planService.isInitialized.initialized) {
                    this.planService.validationContext.roundingForm = !!value;

                    //Force the field validation
                    if (this.planService.validationContext.persistTabErrors) {
                        this.valSvc.setFormDirty(this.$scope.roundingForm);
                    }
                }
            });

            this.$scope.$on("manualValidation", (event, data) => {
                this.valSvc.setFormDirty(this.$scope.roundingForm);
            });
        }

        toggleAll = () => {
            if (this.toggleAllText === "Collapse All") {
                this.precision.open = this.shareCalc.open = this.sharePayment.open = false;
                this.toggleAllText = "Expand All";
            } else {
                this.precision.open = this.shareCalc.open = this.sharePayment.open = true;
                this.toggleAllText = "Collapse All";
            }
        };
    }

    angular.module("settings.plans")
        .controller("settingsPlansRoundingController", SettingsPlansRoundingController);

})();