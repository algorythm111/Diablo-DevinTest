(() => {

    interface IScope extends ng.IScope {
        transactionsForm: ng.IFormController;
    }

    class SettingsPlansTransactionsController {

        // accordion controls
        toggleAllText = "Collapse All";
        exerciseSettings = { open: true };
        taxPayment = { open: true };
        shareElections = { open: true };
        rsDeferral = { open: true };
        rsPortalSettings = { open: true };

        isPlanExercisePackageListDisplayed: boolean;
        enableRetirementEligibilityRule: boolean = false;
        shareDistribution = Object.keys(settings.plans.SharesDistribution)
            .filter(key => !isNaN(Number(key)))
            .map(key => ({ name: settings.plans.SharesDistribution[key], id: Number(key) }));

        rowOnePaymentItems = [
            'Cash/Check',
            'Loan',
            'Sell to Cover',
            'Sell All',
        ];

        rowTwoPaymentItems = [
            'From Account',
            'Payroll Withholding',
            'Withhold to Cover',
        ];

        //Injection notation needed for proper minification
        static readonly $inject = [
            "planSvc",
            "$scope",
            "validationService",
            '$localStorage',
        ];

        constructor(
            private readonly planService: settings.plans.PlanService,
            private readonly $scope: IScope,
            private readonly valSvc: ValidationService,
            private readonly $localStorage: LocalStorageService,
        ) {
            this.enableRetirementEligibilityRule = this.$localStorage.userProfileLocal.enableRetirementEligibilityRule;
            this.planService.validationContext.activeForm = 'Transactions';
            this.isPlanExercisePackageListDisplayed = userProfile.enabledFeatures.indexOf("PlanExercisePackageForTransaction") < 0;

            // validation
            this.$scope.$watch('transactionsForm.$valid', (value) => {
                if (!angular.isUndefined(value) && this.planService.isInitialized.initialized) {
                    this.planService.validationContext.transactionsForm = !!value;

                    //Force the field validation
                    if (this.planService.validationContext.persistTabErrors) {
                        this.valSvc.setFormDirty(this.$scope.transactionsForm);
                    }
                }
            });

            this.$scope.$on("manualValidation", (event, data) => {
                this.valSvc.setFormDirty(this.$scope.transactionsForm);
            });
        }

        toggleAll = () => {
            if (this.toggleAllText === "Collapse All") {
                this.exerciseSettings.open = this.taxPayment.open = this.shareElections.open = this.rsDeferral.open = this.rsPortalSettings.open = false;
                this.toggleAllText = "Expand All";
            } else {
                this.exerciseSettings.open = this.taxPayment.open = this.shareElections.open = this.rsDeferral.open = this.rsPortalSettings.open = true;
                this.toggleAllText = "Collapse All";
            }
        };

        isTaxOptionEnabled = (taxEvent: settings.plans.TaxEventType, paymentMethod: settings.plans.PaymentMethodTypeOptions, emptyOptionFlag?: boolean, selectedValue?: string): boolean => {
            if (emptyOptionFlag && (typeof selectedValue === "undefined" || selectedValue === null)) {
                return true;
            }

            switch (taxEvent) {
                case "Cash Payout Performance Based":
                case "Cash Payout Time Based":
                case "RSA, PSS, RSP 83(b) Election":
                case "Vesting w/ Deferral": {
                    return (["Cash/Check", "From Account", "Payroll Withholding", "Loan"] as settings.plans.PaymentMethodTypeOptions[]).includes(paymentMethod)
                }
                case "RSU/ DSU - Vest w/Deferral after Retirement Eligibility Date":
                case "RSU/ DSU -  Retirement Eligibility Date":
                case "RSU/ DSU - Vest w/Release after Retirement Eligibility Date":
                case "RSA - Retirement Eligibility Date":
                case "RSA - Vest w/Release after Retirement Eligibility Date":
                case "RSA - Vest w/Deferral after Retirement Eligibility Date": {
                    return this.$localStorage.userProfileLocal.enableRetirementEligibilityRule ? (["Cash/Check", "From Account", "Payroll Withholding", "Loan", "Withhold to Cover"] as settings.plans.PaymentMethodTypeOptions[]).includes(paymentMethod) :
                        (["Cash/Check", "From Account", "Payroll Withholding", "Loan"] as settings.plans.PaymentMethodTypeOptions[]).includes(paymentMethod);
                }
                default: {
                    return true;
                }
            }
        };

        getTaxOptions = (taxConfig: settings.plans.ITaxPaymentConfiguration) => {
            const paymentMethods: settings.plans.PaymentMethodTypes[] = [
                "Cash/Check",
                "From Account",
                "Payroll Withholding",
                "Loan",
                "Sell to Cover",
                "Withhold to Cover",
                "Sell All"
            ];

            const ngOptions: settings.plans.PaymentMethodTypeOptions[] = [];

            if (this.isTaxOptionEnabled(taxConfig.taxEvent, "", true, taxConfig.defaultTaxPaymentMethod)) {
                ngOptions.push("");
            }

            paymentMethods.forEach((value: settings.plans.PaymentMethodTypes) => {
                if (this.isTaxOptionEnabled(taxConfig.taxEvent, value)) {
                    ngOptions.push(value);
                }
            });

            return ngOptions;
        };

        isRSUREDate = (typeccode: string) => typeccode == settings.plans.TaxEventType.RSUDSURetirementEligibilityDate;
    }

    angular.module("settings.plans").controller("settingsPlansTransactionsController", SettingsPlansTransactionsController);

})();