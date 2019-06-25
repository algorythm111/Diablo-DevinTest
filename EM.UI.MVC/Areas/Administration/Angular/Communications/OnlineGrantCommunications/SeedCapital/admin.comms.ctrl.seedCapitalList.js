(function () {
    'use strict';
    angular.module('admin.comms')
        .controller('seedCapitalList', SeedCapitalController);

    SeedCapitalController.$inject = ['$state', '$localStorage', '$q', 'commsSeedCapSvc', 'uiAlertsService'];

    function SeedCapitalController($state, $localStorage, $q, seedCapSvc, uiAlertsService) {
        var controller = this;
        controller.$state = $state;
        controller.seedCapSvc = seedCapSvc;

        controller.grantPackageCode = controller.$state.params.grantPackageCode;
        controller.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;

        controller.dataPager = function (pageSize, pageNum) {
            return controller.seedCapSvc.getSeedCapitalTransactionsAndOptionsByGrantPackageCode(pageSize, pageNum, new Date(), controller.grantPackageCode);
        };

        controller.columnDefs = [
            { field: "equityHolder.displayName", displayName: "NAME", enableColumnMenu: false, enableCellEdit: false, type: "text", minWidth: 150 },
            { field: "equityHolder.equityHolderCode", displayName: "PARTICIPANT ID", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 150 },
            { field: "debtIdNumber", displayName: "SEED CAPITAL ID", enableColumnMenu: false, enableCellEdit: false, type: "text", minWidth: 150 },
            { field: "securityName", displayName: "SECURITY NAME", enableColumnMenu: false, enableCellEdit: false, type: "text", minWidth: 150 },
            { field: "issueDate", displayName: "ISSUE DATE", enableColumnMenu: false, cellFilter: "date: MM/dd/yyyy", enableCellEdit: false,
                type: "date", cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 150 },
            { field: "debtIssued", displayName: "PRICIPAL ISSUED", enableColumnMenu: false, enableCellEdit: false,
                type: "number", cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', minWidth: 150 },
            { field: "grantActionSetup", displayName: "GRANT ACTION SETUP", enableColumnMenu: false, enableCellEdit: false, type: "text", minWidth: 150 },
            { field: "grantActionStatus", displayName: "GRANT ACTION STATUS", enableColumnMenu: false, enableCellEdit: false, type: "text", minWidth: 150 },
            { field: "visibleToParticipant", displayName: "RELEASED", enableColumnMenu: false, enableCellEdit: false, type: "text", minWidth: 150 }
        ];

        controller.selectedSeedCapital = { rows: [] };

        controller.spinnerStatus = { active: true };

        controller.callingDataPagerFn = null;

        controller.setCallingDataPagerFn = function (dirFn) {
            controller.callingDataPagerFn = dirFn;
        };

        controller.dataTransformer = function (origData) {
            var newData = [];
            origData.forEach(function (item) {
                // modify data here
                item.visibleToParticipant = item.visibleToParticipant ? 'Yes' : 'No';
                newData.push(item);
            });
            return newData;
        };

        controller.resetSelectedGrantStatus = function () {

            controller.spinnerStatus.active = true;
            uiAlertsService.clearAlerts();
            var alert = {
                type: 'info',
                message: 'Resetting the selected grant(s).'
            };
            uiAlertsService.addNewAlert(alert);

            var promises = [];
            controller.selectedSeedCapital.rows.forEach(function (seedCapital) {
                promises.push(controller.seedCapSvc.resetSeedCapitalStatus(seedCapital.id));
            });

            $q.all(promises).then(function (results) {

                var selectedRowsNum = controller.selectedSeedCapital.rows.length; // store the num because vm.selectedGrants.rows will be empty after delete
                var successCount = 0;
                results.forEach(function (result) {
                    if (result.successful) {
                        successCount++;
                    }
                });

                alert = successCount === selectedRowsNum
                    ? { type: 'success', message: 'All the selected grant status have been reset.' }
                    : { type: 'warning', message: 'Unable to reset all the selected grant status.' };

                uiAlertsService.clearAlerts();
                uiAlertsService.addNewAlert(alert);

                controller.spinnerStatus.active = false;

            }, function (err) {
                uiAlertsService.clearAlerts(alert);
                uiAlertsService.createErrorAlert(err);
                    controller.spinnerStatus.active = false;
            });
        };
    }
})();