namespace settings.bulkAccountingUpdate {
    class ExpenseOverrideUpdateController {

        public static readonly $inject = [
            "bulkAccountingService",
            "$sessionStorage",
            "uiGridConstants",
            "$scope",
            "$uibModalInstance",
            "uiAlertsService",
            "validationService",

        ];
        private readonly spinnerStatus: { active: boolean };
        private refreshAfterDelDirFn: Function | null;
        private callingDataPagerDirFn: Function | null;
        private selectedRows: any;
        private readonly storage: ngStorage.StorageService;
      
        constructor(
            private readonly bulkAccountingService: BulkAccountingService,
            private readonly $sessionStorage: ngStorage.StorageService,
            private readonly uiGridConstants: uiGrid.IUiGridConstants,
            private readonly $scope: ng.IScope,
            private $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
            private readonly uiAlertsService: uic.UiAlertsService,
            private readonly validationService: ValidationService
        ) {
            this.refreshAfterDelDirFn = null;
            this.callingDataPagerDirFn = null;
            this.storage = $sessionStorage;
            this.initializeWindowUnload();
        }
        pageName = "Expense Overrides";

        private initializeWindowUnload(): void {
            window.onbeforeunload = () => {
                if (this.$sessionStorage.hasOwnProperty("grantIds")) {
                    this.$sessionStorage["grantIds"] = null;
                }
            }
        }

        saveAndClose = () => {
        }

        cancel = () => {
            this.$uibModalInstance.dismiss('cancel');
        }

        public setRefreshAfterDelFn(directiveFn: Function) {
            this.refreshAfterDelDirFn = directiveFn;
        }

        public setCallingDataPagerFn = (directiveFn: Function) => {
            this.callingDataPagerDirFn = directiveFn;
        };
    }

    angular.module("settings.bulkAccountingUpdate")
        .controller("expenseOverrideUpdateController", ExpenseOverrideUpdateController);
}