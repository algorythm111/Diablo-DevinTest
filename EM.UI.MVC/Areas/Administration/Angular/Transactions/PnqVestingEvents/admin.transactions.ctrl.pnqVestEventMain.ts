(function () {
    angular.module("admin.transactions").controller("adminTransactionspnqVestEventMainController", serviceFn);

    serviceFn.$inject = ["pnqVestEventService", "$window", "$scope", "uiAlertsService", "$confirm", "$state", "$q", "$localStorage"];

    function serviceFn(pnqVestEventService, $window, $scope, uiAlertsService, $confirm, $state, $q, $localStorage) {
        var vm = this;
        vm.pageName = "Events";
        vm.pnqVestEventService = pnqVestEventService;
        vm.localStorage = $localStorage;
        vm.selectedEvents = [];
        vm.spinnerStatus = {
            active: false
        }
        vm.maskingRestrictions = vm.localStorage.userProfileLocal.maskingRestrictions;
        vm.columnDefs = [
            ...(!(vm.maskingRestrictions.includes('f_FIRST NAME') || vm.maskingRestrictions.includes('f_LAST NAME')) ? [{ field: 'equityHolder.displayName', displayName: 'NAME', visible: true }] : []),
            ...(!vm.maskingRestrictions.includes('f_PARTICIPANT ID') ? [{ field: 'equityHolder.equityHolderCode', displayName: 'PARTICIPANT ID', visible: true }] : []),
            { field: 'awardNumber', displayName: 'GRANT NUMBER', visible: true },
            { field: 'planName', displayName: 'PLAN', visible: true, type: 'text' },
            { field: 'grantDate', displayName: 'GRANT DATE', visible: true, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'vestDate', displayName: 'VEST DATE', visible: true, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'sharesGranted', displayName: 'SHARES GRANTED', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: vm.pnqVestEventService.formatShareNumber() },
            { field: 'performanceIncrementalShares', displayName: 'INCREMENTAL SHARES', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: vm.pnqVestEventService.formatShareNumber() },
            { field: 'performanceCancelledShares', displayName: 'PERFORMANCE CANCELLED SHARES', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: vm.pnqVestEventService.formatShareNumber() }
        ];


        vm.resetSelected = function () {
            $confirm({ text: "Deleting the selected PNQ vesting event is permanent and cannot be undone. Continue?" }, { size: "sm" }).then(function () {
                vm.spinnerStatus.active = true;
                var pnqIds = _.pluck(vm.selectedEvents, "id");
                var promise = pnqVestEventService.resetPnqEvents(pnqIds);
                uiAlertsService.clearAlerts();
                var alert = {
                    type: "info",
                    message: "Deleting " + vm.selectedEvents.length + " event(s)."
                }
                uiAlertsService.addNewAlert(alert);

                promise.then(function () {
                    uiAlertsService.clearAlerts();
                    alert.type = 'success';
                    alert.message = 'Deleted the selected event(s) successfully.';
                    uiAlertsService.addNewAlert(alert);

                    vm.callingDataPagerDirFn();

                });
                promise.catch(function (err) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(err);
                });
                promise.finally(function () {
                    vm.spinnerStatus.active = false;
                });
            });
        };

        vm.actionList = [
            {
                displayName: 'DELETE SELECTED',
                action: vm.resetSelected,
                disabled: true,
                safeForReadOnly: false
            }
        ];

        vm.viewDetail = function (rowEntity) {
            var url = "/em/Administration/Grants/Detail/" + rowEntity.awardType + "/" + rowEntity.id;
            $window.open(url, '_blank');
        }


        vm.setRefreshAfterDelFn = function (directiveFn) {
            vm.callingDataPagerDirFn = directiveFn;
        }


        if ($state.is("Transactions.PNQVestingEvents")) {
            vm.dataPager = function (pageSize, pageNum, asOfDate, filters, sort) {
                var promise = vm.pnqVestEventService.getpnqVestEvents(pageSize, pageNum, filters, sort);
                return promise;
            }
        } else {
            vm.dataPager = function () {
                var def = $q.defer();
                return def.promise;
            }
        }

        $scope.$watch(function () {
            return vm.selectedEvents;
        }, function () {

            vm.actionList[0].disabled = vm.selectedEvents.length === 0;
        });



    }
})();