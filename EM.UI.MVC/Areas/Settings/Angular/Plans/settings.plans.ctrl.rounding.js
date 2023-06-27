(function () {
    angular.module("settings.plans")
    .controller("settingsPlansRoundingController", ctrlFn);

    //Injection notation needed for proper minification
    ctrlFn.$inject = ["planSvc", "$scope", "validationService"];
    function ctrlFn(planSvc, $scope, validationService) {

        //#region ng-options

        this.calculationRoundingRuleOptions = ["Down","Standard 5/4","Up"];
        this.paymentRoundingRuleOptions = ["Down", "Up"];
        this.downResidualAmountOptions = ["Round Down and Collect", "Round Down and Ignore"];
        this.upResidualAmountOptions = ["Round Up and Pay Out", "Round Up and Place in Taxes", "Round Up and Ignore"];
        this.wtcPaymentOptions = [...this.downResidualAmountOptions, ...this.upResidualAmountOptions];

        //#endregion

        var me = this;
        me.valSvc = validationService;
        me.planService = planSvc;
        me.planService.validationContext.activeForm = 'Rounding';

        var pathArray = window.location.pathname.split('/');
        var planId = pathArray.pop();        

        if (planId === "Detail") {
            planSvc.loadDefaults();
        }
        else if (me.planService.planId !== planId) {
            planSvc.initializeData(planId);
        };

        // validation
        $scope.$watch('roundingForm.$valid', function (value) {
            if (!angular.isUndefined(value)) {
                me.planService.validationContext.roundingForm = value;

                //Force the field validation
                if (me.planService.validationContext.persistTabErrors) {
                    me.valSvc.setFormDirty($scope.roundingForm);
                }
            }
        });

        $scope.$on("manualValidation", function (event, data) {
            me.valSvc.setFormDirty($scope.roundingForm);
        });


        // accordion controls
        me.precision = {}
        me.precision.open = true;
        me.shareCalc = {}
        me.shareCalc.open = true;
        me.sharePayment = {}
        me.sharePayment.open = true;

        me.toggleAllText = "Collapse All";
        me.toggleAll = function () {
            if (me.toggleAllText === "Collapse All") {
                me.precision.open = me.shareCalc.open = me.sharePayment.open = false;
                me.toggleAllText = "Expand All";
            } else {
                me.precision.open = me.shareCalc.open = me.sharePayment.open = true;
                me.toggleAllText = "Collapse All";
            }
        }


    }
})();