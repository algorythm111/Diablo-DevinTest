(function() {
    angular.module("settings.plans")
        .controller("settingsPlansAccountingController", ctrlFn);

    //Injection notation needed for proper minification
    ctrlFn.$inject = ["planSvc", "$scope", "validationService"];
    function ctrlFn(planSvc, $scope, validationService) {
        var me = this;
        me.valSvc = validationService;
        me.planService = planSvc;
        me.planService.validationContext.activeForm = 'Accounting';

        var pathArray = window.location.pathname.split('/');
        var planId = pathArray.pop();

        //#region ng-options arrays

        this.expenseAllocationOptions = ["Straight-Line", "Graded"];
        this.grantLifeModelOptions = ["Single Life", "Multiple Life"];
        this.pricingModelOptions = ["Black Scholes Model","FASB Minimum Value Model"];
        this.straightLineExpensingMethodOptions = [
            "Greater Of Pure Or ModifiedSL", 
            "ISO/NQ Split Awards Use ModifiedSL", 
            "All Awards Use Modified Straight Line"
        ];

        //#endregion

        if (planId === "Detail") {
            planSvc.loadDefaults();
        } else if (me.planService.planId !== planId) {
            planSvc.initializeData(planId);
        }

        // validation
        $scope.$watch('accountingForm.$valid', function(value) {
            if (!angular.isUndefined(value)) {
                me.planService.validationContext.accountingForm = value;

                //Force the field validation
                if (me.planService.validationContext.persistTabErrors) {
                    me.valSvc.setFormDirty($scope.accountingForm);
                }
            }
        });

        $scope.$on("manualValidation", function(event, data) {
            me.valSvc.setFormDirty($scope.accountingForm);
        });

        $scope.$watch(function() {
            return me.planService.planDetail.calculateVolatilityDynamically;
        },
            function(newVal, oldVal) {
                if (newVal !== oldVal) {
                    if (!newVal) {
                        me.planService.planDetail.volatilityLookbackYears = null;
                    } else {
                        me.valSvc.setFormDirty($scope.accountingForm.dynamicVolatilityLookbackYears);
                    }
                }
            });

    }
})();