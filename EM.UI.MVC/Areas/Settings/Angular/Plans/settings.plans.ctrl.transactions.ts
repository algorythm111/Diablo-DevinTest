module settings.plans {

    interface PlansTransactionController {
        [key: string]: any;
        isTaxOptionEnabled: (taxEvent: TaxEventType, paymentMethod: PaymentMethodTypeOptions, emptyOptionFlag?: boolean, selectedValue?: string) => boolean;
        getTaxOptions: (taxConfig: any) => string[];
    }

    angular.module("settings.plans").controller("settingsPlansTransactionsController", ctrlFn);

    //Injection notation needed for proper minification
    ctrlFn.$inject = ["planSvc", "$scope", "validationService"];

    function ctrlFn(planSvc, $scope, validationService) {
        const me = this as PlansTransactionController;
        me.valSvc = validationService;
        me.planService = planSvc;
        me.planService.validationContext.activeForm = 'Transactions';

        const pathArray = window.location.pathname.split('/');
        const planId = pathArray.pop();

        if (planId === "Detail") {
            planSvc.loadDefaults();
        } else if (me.planService.planId !== planId) {
            planSvc.initializeData(planId);
        }

        // accordion controls
        me.exerciseSettings = {}
        me.exerciseSettings.open = true;
        me.taxPayment = {}
        me.taxPayment.open = true;
        me.shareElections = {}
        me.shareElections.open = true;
        me.rsDeferral = {}
        me.rsDeferral.open = true;
        me.rsPortalSettings = {};
        me.rsPortalSettings.open = true;

        me.toggleAllText = "Collapse All";
        me.toggleAll = (): void => {
            if (me.toggleAllText === "Collapse All") {
                me.exerciseSettings.open = me.taxPayment.open = me.shareElections.open = me.rsDeferral.open = me.rsPortalSettings.open = false;
                me.toggleAllText = "Expand All";
            } else {
                me.exerciseSettings.open = me.taxPayment.open = me.shareElections.open = me.rsDeferral.open = me.rsPortalSettings.open = true;
                me.toggleAllText = "Collapse All";
            }
        };

        me.isPlanExercisePackageListDisplayed = userProfile.enabledFeatures.indexOf("PlanExercisePackageForTransaction") < 0;

        // validation
        $scope.$watch('transactionsForm.$valid', function (value) {
            if (!angular.isUndefined(value)) {
                me.planService.validationContext.transactionsForm = value;

                //Force the field validation
                if (me.planService.validationContext.persistTabErrors) {
                    me.valSvc.setFormDirty($scope.transactionsForm);
                }
            }
        });

        $scope.$on("manualValidation", function (event, data) {
            me.valSvc.setFormDirty($scope.transactionsForm);
        });

        this.isTaxOptionEnabled = (taxEvent: TaxEventType, paymentMethod: PaymentMethodTypeOptions, emptyOptionFlag?: boolean, selectedValue?: string): boolean => {
            if (emptyOptionFlag && (typeof selectedValue === "undefined" || selectedValue === null)) {
                return true;
            }

            switch (taxEvent) {
                case "Cash Payout Performance Based": 
                case "Cash Payout Time Based": 
                case "RSA, PSS, RSP 83(b) Election": 
                case "RSU/ DSU -  Retirement Eligibility Date":
                case "RSU/ DSU - Vest w/Deferral after Retirement Eligibility Date":
                case "RSU/ DSU - Vest w/Release after Retirement Eligibility Date":
                case "Vesting w/ Deferral": {
                     return (["Cash/Check", "From Account", "Payroll Withholding", "Loan"] as PaymentMethodTypeOptions[]).includes(paymentMethod)
                }
                default: {
                    return true;
                }
            }
        };

        this.getTaxOptions = (taxConfig: ITaxPaymentConfiguration): string[] => {
            const paymentMethods: PaymentMethodTypes[] = [
                "Cash/Check",
                "From Account",
                "Payroll Withholding",
                "Loan",
                "Sell to Cover",
                "Withhold to Cover",
                "Sell All"
            ];

            const ngOptions: PaymentMethodTypeOptions[] = [];

            if (me.isTaxOptionEnabled(taxConfig.taxEvent, "", true, taxConfig.defaultTaxPaymentMethod)) {
                ngOptions.push("");
            }

            paymentMethods.forEach((value: PaymentMethodTypes): void => {
                if (me.isTaxOptionEnabled(taxConfig.taxEvent, value)) {
                    ngOptions.push(value);
                }
            });

            return ngOptions;
        };

        me.rowOnePaymentItems = [
            'Cash/Check',
            'Loan',
            'Sell to Cover',
            'Sell All'
        ];

        me.rowTwoPaymentItems = [
            'From Account',
            'Payroll Withholding',
            'Withhold to Cover'
        ];
    }
}
