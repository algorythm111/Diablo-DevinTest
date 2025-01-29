namespace settings.bulkAccountingUpdate {
    export class BulkUpdateController {

        isTabLoading: boolean = false;
        mainPageName: string = "Bulk Accounting Update";
        grantInformationPageName: string = "Grant Information";
        expenseOverridePageName: string = "Expense Overrides";
        cancellationExpenseTreatmentPageName: string = "Cancellation Expense Treatment";
        fairValueOverridesPageName: string = "Fair Value Overrides";
        forfeitureValueOverrides: string = "Forfeiture Value Overrides";
        servicePeriodOverrides: string = "Service Period Overrides";

        public static readonly $inject = [
            '$localStorage'
        ];

        constructor(
            private readonly $localStorage: LocalStorageService
        ) { }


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