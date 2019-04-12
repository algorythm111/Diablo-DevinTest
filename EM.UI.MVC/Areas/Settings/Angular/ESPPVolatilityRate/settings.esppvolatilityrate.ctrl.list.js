(function () {
    angular.module("settings.esppvolatilityrate").controller("settingsEsppVolatilityRateController", ctrlFn);
    ctrlFn.$inject = ["settingsEsppVolatilityRateService", "$confirm", "uiAlertsService", "$scope", "$q", "profileState", "validationService", "deleteService", "$localStorage", "$state", "uiGridConstants"];

    function ctrlFn(settingsEsppVolatilityRateService, $confirm, uiAlertsService, $scope, $q, profileState, validationService, deleteService, $localStorage, $state, uiGridConstants) {
        var me = this;
        me.settingsEsppVolatilityRateService = settingsEsppVolatilityRateService;
        me.showErrorMsg = false;
        me.spinnerStatus = { active : true };
        me.refreshAfterDelDirFn = null;
        // selected plans
        $scope.selectedVolatilityRates =[];
        me.profile = profileState.storage;
        me.roleId = me.profile.roleId;
        //setting timeout so this context gets set when on this page,  otherwise "SETTINGS.ACCOUNTING" context is always getting set.
        setTimeout(function () { currentContext.set("SETTINGS.ESPPVOLATILITYRATE")}, 10);

        // data to be passed into the list page directive
        me.datasource = { data: []};

        // name of the page to be passed into the list page directive
        me.pageName = "Volatility Rates";
        me.datasource = { data: [] };

        me.columnDefs = [
            { field: 'volatilityDate', displayName: 'Effective Date', enableColumnMenu: false, cellFilter: 'datetimeformat', filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', visible: true },
            { field: 'security.securityName', displayName: 'Security Name', enableColumnMenu: false, visible: true },
            { field: 'esppPlanName', displayName: 'ESPP Plan Name', enableColumnMenu: false, visible: true },
            { field: 'esppOfferingPeriodName', displayName: 'Offering Period', enableColumnMenu: false, visible: true },
            { field: 'esppPurchasePeriodName', displayName: 'Purchase Period', enableColumnMenu: false, visible: true },
            { field: 'volatilityRate', displayName: 'Volatility Rate', enableColumnMenu: false, visible: true }
        ];
        // functions MUST appear above the action list due to hoisting issues
        me.newVolatilityRate = function () {
            // redirect to the MVC controller
            window.location.href = '/em/Settings/ESPPVolatilityRate/Detail';
        }

        

        me.setRefreshAfterDelFn = function (directiveFn) {
            me.refreshAfterDelDirFn = directiveFn;
        };

        me.deleteSelected = function () {
            $confirm({ text: 'Deleting an Volatilty Rate is permanent and cannot be undone. The Rate will no longer be available for expense calculations. Continue?' }, { size: 'sm' }).then(function() {
                uiAlertsService.clearAlerts();
                me.spinnerStatus.active = true;

                var alert = {
                    type: 'info',
                    message: 'Deleting ' + $scope.selectedVolatilityRates.length + ' Volatility Rate(s)...'
                }
                uiAlertsService.addNewAlert(alert);

                var promises = [];
                $scope.selectedVolatilityRates.forEach(function (volatilityRate) {

                    promises.push(settingsEsppVolatilityRateService.deleteEsppVolatilityRate(volatilityRate.volatilityRateId));
                });

                $q.all(promises).then(function (results) {
                    var successfulCount = 0;

                    results.forEach(function (result) {
                        if (result.successful) successfulCount++;
                    });

                    if (successfulCount === $scope.selectedVolatilityRates.length) {
                        alert.type = 'success';
                        alert.message = 'Deleted ' + successfulCount + ' Volatility Rate(s).';
                    }
                    else {
                        alert.type = 'warning';
                        alert.message = 'Unable to delete all Volatility Rate(s).';
                    }
                    uiAlertsService.clearAlerts();
                    uiAlertsService.addNewAlert(alert);

                    me.refreshAfterDelDirFn();

                    me.spinnerStatus.active = false;

                }, function (err) {
                    uiAlertsService.clearAlerts(alert);
                    uiAlertsService.createErrorAlert(err);
                    me.spinnerStatus.active = false;

                });
            });

        }
        // action list to be passed into the list page directive
        me.actionList = [
            {
                displayName: 'New Volatility Rate',
                action: me.newVolatilityRate,
                safeForReadOnly: false
            },
            {
                displayName: 'Delete Selected',
                action: me.deleteSelected,
                safeForReadOnly: false
            }
        ];

        // Data load
        var dataPromise = me.settingsEsppVolatilityRateService.getEsppVolatilityRateList();
        me.datasourcePromise = dataPromise;

        // the grid will use this url and track on the "id" property of the row entity on the end to get to a detail page
        me.detailRelativeUrl = '/em/Settings/ESPPVolatilityRate/Detail/';


    }
})();