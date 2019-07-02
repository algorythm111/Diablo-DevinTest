(function () {
    'use strict';
    angular.module('admin.comms')
        .controller('grantsList', GrantsListController);

    GrantsListController.$inject = ['$state', '$localStorage', '$q', 'ogcService', 'uiAlertsService'];

    function GrantsListController($state, $localStorage, $q, ogcService, uiAlertsService) {
        var vm = this;
        vm.$state = $state;
        vm.$localStorage = $localStorage;
        vm.ogcService = ogcService;

        vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;
        vm.selectedPackageCode = $state.params.grantPackageCode;
        vm.spinnterStatus = { active: true };

        // list page variables
        vm.pageName = "Grants";
        vm.selectedGrants = { rows: [] };
        vm.resetSelectedGrantStatus = function () {

            vm.spinnerStatus.active = true;
            uiAlertsService.clearAlerts();
            var alert = {
                type: 'info',
                message: 'Resetting the selected grant(s).'
            };
            uiAlertsService.addNewAlert(alert);

            var promises = [];
            vm.selectedGrants.rows.forEach(function (grant) {
                promises.push(ogcService.resetStatusMethodCaller(grant.awardType, grant.id));
            });

            $q.all(promises).then(function (results) {

                var selectedRowsNum = vm.selectedGrants.rows.length; // store the num because vm.selectedGrants.rows will be empty after delete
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

                vm.spinnerStatus.active = false;

            }, function (err) {
                uiAlertsService.clearAlerts(alert);
                uiAlertsService.createErrorAlert(err);
                vm.spinnerStatus.active = false;
                });

            vm.$state.reload('OnlineGrantCommunications.Grants');
        };
        vm.callingDataPagerFn = null;
        vm.setCallingDataPagerFn = function (dirFn) {
            vm.callingDataPagerFn = dirFn;
        };

        vm.spinnerStatus = {
            active: true
        };

        vm.dataPager = function (pageSize, pageNum) {
            var grantPackageCodes = vm.ogcService.getGrantPackageCodeListOptions;
            var grantPackageCode = grantPackageCodes.find(function (element) { return element.id === vm.selectedPackageCode; });
            var deferredValue = $q.defer();
            if (vm.selectedPackageCode !== null) {

                var filters = JSON.stringify({ grantPackageCode: [grantPackageCode.value] });

                var promise1 = vm.ogcService.getOptionGrants(pageSize, pageNum, filters, true);
                var promise2 = vm.ogcService.getPerformanceGrants(pageSize, pageNum, filters, true);
                var promise3 = vm.ogcService.getRestrictedAwards(pageSize, pageNum, filters, true);
                var promise4 = vm.ogcService.getPerformanceRestrictedAwards(pageSize, pageNum, filters, true);

                $q.all([promise1, promise2, promise3, promise4]).then(function (values) {
                    var combined = { data: [], totalResults: 0 };
                    var datas = _.union(values[0].data, values[1].data, values[2].data, values[3].data);
                    combined.data = datas;
                    combined.totalResults = values[0].totalResults + values[1].totalResults + values[2].totalResults + values[3].totalResults;

                    deferredValue.resolve(combined);
                });
            }

            return deferredValue.promise;

        };

        vm.columnDefs = [
            {
                field: "equityHolder.displayName", displayName: "NAME", enableColumnMenu: false, enableCellEdit: false, type: "text", minWidth: 150
            },
            {
                field: "equityHolder.equityHolderCode", displayName: "PARTICIPANT ID", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 150
            },
            {
                field: "grantNumberWithPrefixAndSuffix", displayName: "GRANT NUMBER", enableColumnMenu: false, enableCellEdit: false, type: "text", minWidth: 150
            },
            {
                field: "awardType", displayName: "GRANT TYPE", enableColumnMenu: false, enableCellEdit: false, type: "text", minWidth: 150
            },
            {
                field: "grantDate", displayName: "GRANT DATE", enableColumnMenu: false, cellFilter: "date: MM/dd/yyyy", enableCellEdit: false,
                type: "date", cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 150
            },
            {
                field: "sharesGranted", displayName: "SHARES GRANTED", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', minWidth: 150
            },
            {
                field: "grantActionSetup", displayName: "GRANT ACTION SETUP", enableColumnMenu: false, enableCellEdit: false, type: "text", minWidth: 150
            },
            {
                field: "grantActionStatus", displayName: "GRANT ACTION STATUS", enableColumnMenu: false, enableCellEdit: false, type: "text", minWidth: 150
            },
            {
                field: "visibleToParticipant", displayName: "RELEASED", enableColumnMenu: false, enableCellEdit: false, type: "text", minWidth: 150
            }
        ];

        // transforms the list page data after it has been received by the list page directive
        vm.dataTransformer = function (origData) {
            var newData = [];
            origData.forEach(function (item) {
                // modify data here
                item.visibleToParticipant = item.visibleToParticipant ? 'Yes' : 'No';
                newData.push(item);
            });
            return newData;
        };
    }
})();