(function () {
    angular.module("settings.esppforfeiturepercentage").controller("settingsEsppForfeiturePercentageController", ctrlFn);
    ctrlFn.$inject = ["settingsEsppForfeiturePercentageService", "$confirm", "uiAlertsService", "$scope", "$q", "profileState", "validationService", "deleteService", "$localStorage", "$state", "uiGridConstants" ];

    function ctrlFn(settingsEsppForfeiturePercentageService, $confirm, uiAlertsService, $scope, $q, profileState, validationService, deleteService, $localStorage, $state, uiGridConstants) {
        var me = this;
        me.addingNew = false;
        settingsEsppForfeiturePercentageService.isInitialized.intialized = false;
        me.spinnerStatus = { active: true };
        //setting timeout so this context gets set when on this page,  otherwise "SETTINGS.ACCOUNTING" context is always getting set.
        setTimeout(function () { currentContext.set("SETTINGS.ESPPFORFEITUREPERCENTAGE")}, 10);
        me.settingsEsppForfeiturePercentageService = settingsEsppForfeiturePercentageService;
        uiAlertsService.alerts = [];
        me.selectedRates = [];
        me.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2; 

        me.pageSource = "ESPPForfeiturePercentage";
        me.pageName = "Forfeiture Percentage";
        me.datasource = { data: [] };

        me.columnDefs = [
            { field: 'experienceGroup', displayName: 'Experience Group', enableColumnMenu: false, enableCellEdit: false, visible: true },
            { field: 'asofdate', displayName: 'Effective Date', enableColumnMenu: false, cellFilter: 'datetimeformat', filterCellFiltered: true, type: 'date', enableCellEdit: false, visible: true },
            { field: 'ppMonths', displayName: 'Purchase Period Months', enableColumnMenu: false, enableCellEdit: false, visible: true },
            { field: 'forfeiturePct', displayName: 'Forfeiture Experience Percentage', enableColumnMenu: false, enableCellEdit: false, visible: true, filter: { condition: uiGridConstants.filter.STARTS_WITH } },
            { field: 'statisticalForfeiturePct', displayName: 'Statistical Forfeiture Experience Percentage', enableColumnMenu: false, visible: true, filter: { condition: uiGridConstants.filter.STARTS_WITH } }
        ];

        me.newEsppForfeiture = function () {
            window.location.href = '/em/Settings/ESPPForfeiturePercentage/Detail';
        }
        me.setRefreshAfterDelFn = function (directiveFn) {
            me.refreshAfterDelDirFn = directiveFn;
        };
 
        // Delete
        me.deleteSelected = function () {
            $confirm({ text: 'Deleting an Forfeiture Percentage value is permanent and cannot be undone. The Rate will no longer be available for expense calculations. Continue?' }, { size: 'sm' }).then(function () {
                uiAlertsService.clearAlerts();
                me.spinnerStatus.active = true;
                var alert = {
                    type: 'info',
                    message: 'Deleting ' + me.selectedRates.length + ' Forfeiture Percentage(s)...'
                }
                uiAlertsService.addNewAlert(alert);

                var promises = [];
                me.selectedRates.forEach(function (forfeiture) {

                    promises.push(settingsEsppForfeiturePercentageService.deleteEsppForfeiturePercentage(forfeiture.forfeitureExpPctId));
                });

                $q.all(promises).then(function (results) {
                    var successfulCount = 0;

                    results.forEach(function (result) {
                        if (result.successful) successfulCount++;
                    });

                    if (successfulCount === me.selectedRates.length) {
                        alert.type = 'success';
                        alert.message = 'Deleted ' + successfulCount + ' Forfeiture Percentage(s).';
                    }
                    else {
                        alert.type = 'warning';
                        alert.message = 'Unable to delete all Forfeiture Percentage(s).';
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
                displayName: 'New Forfeiture',
                action: me.newEsppForfeiture,
                safeForReadOnly: false
            },
            {
                displayName: 'Delete Selected',
                action: me.deleteSelected,
                safeForReadOnly: false
            }
        ];

        var dataPromise = me.settingsEsppForfeiturePercentageService.getEsppForfeiturePercentageList();
        dataPromise.then(function (data) {
            data.forEach(function (item) {
                //item.asofdate = new Date(item.asofdate);
                if (item.allPpMonths == 'Y') {
                    item.ppMonths = 'ALL';
                } else {
                    item.ppMonths = item.ppmonths;
                }
            });
            console.log(data);
        });
        me.datasourcePromise = dataPromise;
        // the grid will use this url and track on the "id" property of the row entity on the end to get to a detail page
        me.detailRelativeUrl = '/em/Settings/ESPPForfeiturePercentage/Detail/';
    }
})();