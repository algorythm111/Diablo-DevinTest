(function () {
    angular.module("settings.plans")
        .controller("settingsPlansTransactionsController", ctrlFn);

    //Injection notation needed for proper minification
    ctrlFn.$inject = ["planSvc", "$scope", "validationService"];
    function ctrlFn(planSvc, $scope, validationService) {
        const me = this;
        me.valSvc = validationService;
        me.planService = planSvc;
        me.planService.validationContext.activeForm = 'Transactions';

        const pathArray = window.location.pathname.split('/');
        const planId = pathArray.pop();

        if (planId === "Detail") {
            planSvc.loadDefaults();
        }
        else if (me.planService.planId !== planId) {
            planSvc.initializeData(planId);
        };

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
        me.toggleAll = function () {
            if (me.toggleAllText === "Collapse All") {
                me.exerciseSettings.open = me.taxPayment.open = me.shareElections.open = me.rsDeferral.open = me.rsPortalSettings.open = false;
                me.toggleAllText = "Expand All";
            } else {
                me.exerciseSettings.open = me.taxPayment.open = me.shareElections.open = me.rsDeferral.open = me.rsPortalSettings.open = true;
                me.toggleAllText = "Collapse All";
            }
        }

        me.isPlanExercisePackageListDisplayed = userProfile.accessibleMenus.indexOf("ADMINISTRATION.DOCUMENTMANAGEMENT") < 0;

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

        me.showTaxOption = function (taxEvent, paymentMethod, emptyOptionFlag, selectedValue) {
            if (emptyOptionFlag && selectedValue === undefined) return true;

            if (taxEvent === "Cash Payout Performance Based") {
                if (paymentMethod === "Cash/Check") { return true; }
                if (paymentMethod === "From Account") { return true; }
                if (paymentMethod === "Payroll Withholding") { return true; }
                if (paymentMethod === "Loan") { return true; }
                if (paymentMethod === "Sell to Cover") { return false; }
                if (paymentMethod === "Withhold to Cover") { return false; }
                if (paymentMethod === "Sell All") { return false; }
            }

            if (taxEvent === "Cash Payout Time Based") {
                if (paymentMethod === "Cash/Check") { return true; }
                if (paymentMethod === "From Account") { return true; }
                if (paymentMethod === "Payroll Withholding") { return true; }
                if (paymentMethod === "Loan") { return true; }
                if (paymentMethod === "Sell to Cover") { return false; }
                if (paymentMethod === "Withhold to Cover") { return false; }
                if (paymentMethod === "Sell All") { return false; }
            }

            if (taxEvent === "RSA, PSS, RSP 83(b) Election") {
                if (paymentMethod === "Cash/Check") { return true; }
                if (paymentMethod === "From Account") { return true; }
                if (paymentMethod === "Payroll Withholding") { return true; }
                if (paymentMethod === "Loan") { return true; }
                if (paymentMethod === "Sell to Cover") { return false; }
                if (paymentMethod === "Withhold to Cover") { return false; }
                if (paymentMethod === "Sell All") { return false; }
            }

            if (taxEvent === "Vesting w/ Deferral") {
                if (paymentMethod === "Cash/Check") { return true; }
                if (paymentMethod === "From Account") { return true; }
                if (paymentMethod === "Payroll Withholding") { return true; }
                if (paymentMethod === "Loan") { return true; }
                if (paymentMethod === "Sell to Cover") { return false; }
                if (paymentMethod === "Withhold to Cover") { return false; }
                if (paymentMethod === "Sell All") { return false; }
            }

            if (taxEvent === "RSU/ DSU -  Retirement Eligibility Date") {
                if (paymentMethod === "Cash/Check") { return true; }
                if (paymentMethod === "From Account") { return true; }
                if (paymentMethod === "Payroll Withholding") { return true; }
                if (paymentMethod === "Loan") { return true; }
                if (paymentMethod === "Sell to Cover") { return false; }
                if (paymentMethod === "Withhold to Cover") { return false; }
                if (paymentMethod === "Sell All") { return false; }
            }

            if (taxEvent === "RSU/ DSU - Vest w/Deferral after Retirement Eligibility Date") {
                if (paymentMethod === "Cash/Check") { return true; }
                if (paymentMethod === "From Account") { return true; }
                if (paymentMethod === "Payroll Withholding") { return true; }
                if (paymentMethod === "Loan") { return true; }
                if (paymentMethod === "Sell to Cover") { return false; }
                if (paymentMethod === "Withhold to Cover") { return false; }
                if (paymentMethod === "Sell All") { return false; }
            }

            if (taxEvent === "RSU/ DSU - Vest w/Release after Retirement Eligibility Date") {
                if (paymentMethod === "Cash/Check") { return true; }
                if (paymentMethod === "From Account") { return true; }
                if (paymentMethod === "Payroll Withholding") { return true; }
                if (paymentMethod === "Loan") { return true; }
                if (paymentMethod === "Sell to Cover") { return false; }
                if (paymentMethod === "Withhold to Cover") { return false; }
                if (paymentMethod === "Sell All") { return false; }
            }

            if (taxEvent === "Vesting w/ Deferral") {
                if (paymentMethod === "Cash/Check") { return true; }
                if (paymentMethod === "From Account") { return true; }
                if (paymentMethod === "Payroll Withholding") { return true; }
                if (paymentMethod === "Loan") { return true; }
                if (paymentMethod === "Sell to Cover") { return false; }
                if (paymentMethod === "Withhold to Cover") { return false; }
                if (paymentMethod === "Sell All") { return false; }
            }

            if (taxEvent === "RSU/ DSU -  Retirement Eligibility Date") {
                if (paymentMethod === "Cash/Check") { return true; }
                if (paymentMethod === "From Account") { return true; }
                if (paymentMethod === "Payroll Withholding") { return true; }
                if (paymentMethod === "Loan") { return true; }
                if (paymentMethod === "Sell to Cover") { return true; }
                if (paymentMethod === "Withhold to Cover") { return false; }
                if (paymentMethod === "Sell All") { return true; }
            }

            if (taxEvent === "RSU/ DSU - Vest w/Deferral after Retirement Eligibility Date") {
                if (paymentMethod === "Cash/Check") { return true; }
                if (paymentMethod === "From Account") { return true; }
                if (paymentMethod === "Payroll Withholding") { return true; }
                if (paymentMethod === "Loan") { return true; }
                if (paymentMethod === "Sell to Cover") { return true; }
                if (paymentMethod === "Withhold to Cover") { return false; }
                if (paymentMethod === "Sell All") { return true; }
            }

            return true;
        }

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
})();