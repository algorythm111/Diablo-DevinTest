(() => {

    class AdminGrantsCustomExpensingDateController {

        // accordion controls
        public toggleAllText = "Collapse All";
        public grantDetailSection = { open: true };

        static readonly $inject = [
            "grantService",
            "$scope",
            "uiAlertsService",
            "validationService",
            "uiGridConstants",
            "$localStorage",
        ];

        constructor(
            private readonly grantService: GrantService,
            private readonly $scope,
            private readonly uiAlertsService: uic.UiAlertsService,
            private readonly validationService: ValidationService,
            private readonly uiGridConstants: uiGrid.IUiGridConstants,
            private readonly $localStorage: LocalStorageService,
        ) {

        }

    }

    angular.module('admin.grants').controller('adminGrantsCustomExpensingDateController', AdminGrantsCustomExpensingDateController);

})();