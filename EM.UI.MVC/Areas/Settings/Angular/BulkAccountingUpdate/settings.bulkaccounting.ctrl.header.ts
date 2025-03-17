namespace settings.bulkAccountingUpdate {
    export class BulkUpdateController {

        isTabLoading: boolean = false;
        mainPageName: string = "Bulk Accounting Update";
        grantInformationPageName: string = "Grant Information";
        expenseOverridePageName: string = "Expense Overrides";
        cancellationExpenseTreatmentPageName: string = "Cancellation Expense Treatment";
        fairValueOverridesPageName: string = "Fair Value Overrides";
        forfeitureRateOverrides: string = "Forfeiture Rate Overrides";
        servicePeriodOverrides: string = "Service Period Overrides";

        servicePeriodOverridesIsAccessible: boolean;
        fairValueOverridesIsAccessible: boolean;
        cancellationExpenseOverrideIsAccessible: boolean;
        forfeitureRateOverrideIsAccessible: boolean;

        public static readonly $inject = [
            '$localStorage'
        ];

        constructor(
            private readonly $localStorage: LocalStorageService
        ) {
            this.servicePeriodOverridesIsAccessible = this.accessibleMenus.indexOf('SETTINGS.BULKACCOUNTINGUPDATE.SERVICEPERIODOVERRIDES') > 0;
            this.cancellationExpenseOverrideIsAccessible = this.accessibleMenus.indexOf('SETTINGS.BULKACCOUNTINGUPDATE.CANCELLATIONEXPENSETREATMENT') > 0;
            this.forfeitureRateOverrideIsAccessible = this.accessibleMenus.indexOf('SETTINGS.BULKACCOUNTINGUPDATE.FORFEITURERATEOVERRIDE') > 0
            this.fairValueOverridesIsAccessible = this.accessibleMenus.indexOf('SETTINGS.BULKACCOUNTINGUPDATE.FAIRVALUEOVERRIDES') > 0;
        }


        get localStorage() {
            return (this.$localStorage['userProfileLocal'] || {}) as UserProfileLocalStorage;
        }

        get accessibleMenus() {
            return this.localStorage['accessibleMenus'];
        }

    }

    (function () {
        angular.module('settings.bulkAccountingUpdate')
            .controller('bulkUpdateController', BulkUpdateController);

    })();
}