(function () {

    'use strict';

    angular.module("admin.esppOfferingPeriods").controller("adminEOPEnrollmentListController", ctrlFn);

    ctrlFn.$inject = ["adminEsppOfferingPeriodsService", "$q", "$uibModal", "uiAlertsService", "$state", "$scope", "$confirm", "downloadFileSvc", "listpageSvc", "$localStorage"];

    function ctrlFn(adminEsppOfferingPeriodsService, $q, $uibModal, uiAlertsService, $state, $scope, $confirm, downloadFileSvc, listpageSvc, $localStorage: LocalStorageService) {

        var vm = this;
        vm.offeringPeriodsSvc = adminEsppOfferingPeriodsService;
        vm.listpageSvc = listpageSvc;
        //vm.dataPager = getDataPager();
        vm.spinner = { active: false };
        vm.selectedRows = [];
        vm.downloadFileSvc = downloadFileSvc;
        var defer = $q.defer();
        var filterOptionsObj = [];
        filterOptionsObj.push({ id: 'status', value: ['Enrolled', 'Withdrawn', 'Rolled-Fwd', 'Purchased', 'Purchased, Rolled-Fwd'] });
        vm.serverFilters = defer.promise;
        defer.resolve(filterOptionsObj);

        const userLocalProfile: UserProfileLocalStorage = $localStorage.userProfileLocal;
        const allowMultiCurrency: boolean = userLocalProfile?.companyCurrencySettings?.allowMultiCurrency;

        //check to see if we should show or hide participant id for espp roles
        vm.eqhCodeVisible = vm.listpageSvc.EqhCodeVisible();

        vm.columnDefs = [
            { field: "id", displayName: "ENROLLMENT ID", visible: true },
            {
                field: "displayname", displayName: "PARTICIPANT NAME", visible: true,
                maskColumns: 'f_FIRST NAME|f_OWNER NAME|f_LAST NAME|f_MIDDLE NAME' },
            {
                field: "equityholderCode", displayName: "PARTICIPANT ID", visible: true,
                maskColumns: 'f_PARTICIPANT ID' },
            { field: "asofDate", displayName: "ENROLLMENT DATE", visible: true, cellFilter: 'datetimeformat', filterCellFiltered: true, type: "date", cellClass: "grid-align-center" },
            { field: "enrollmentElectionDate", displayName: "ENROLLMENT ELECTION DATE", visible: true, cellFilter: 'datetimeformat', filterCellFiltered: true, type: "date", cellClass: "grid-align-center" },
            { field: "enrollmentPayrollElection", displayName: "ENROLLMENT PAYROLL ELECTION", visible: true, cellClass: "grid-align-center", cellFilter: 'customCurrency | suffix:(row.entity.enrollmentPayrollElectionCurrency || entity.enrollmentPayrollElectionCurrency)', filterCellFiltered: true },
            { field: "enrollmentPayrollElectionCurrency", displayName: "ENROLLMENT PAYROLL ELECTION CURRENCY", visible: false },// for export
            { field: "lastElectionDate", displayName: "LAST ELECTION DATE", visible: true, cellFilter: 'datetimeformat', filterCellFiltered: true, type: "date", cellClass: "grid-align-center" },
            { field: "lastPayrollElection", displayName: "LAST PAYROLL ELECTION", visible: true, cellClass: "grid-align-center", cellFilter: 'customCurrency | suffix:(row.entity.lastPayrollElectionCurrency || entity.lastPayrollElectionCurrency)', filterCellFiltered: true },
            { field: "lastPayrollElectionCurrency", displayName: "LAST PAYROLL ELECTION CURRENCY", visible: false },// for export
            { field: "status", displayName: "ENROLLMENT STATUS", visible: true, filter: { type: 'select' } },
            { field: "contributionStatus", displayName: "CONTRIBUTION STATUS", visible: true, filter: { type: 'select' } },
            { field: "payrollSiteId", displayName: "PAYROLL SITE ID", visible: false }

        ];
        
        // When multi-currency is off, take out related columns.
        if (!allowMultiCurrency) {
            const columnDefs = vm.columnDefs as uiGrid.IColumnDef[];
            ['enrollmentPayrollElectionCurrency', 'lastPayrollElectionCurrency'].forEach(c => {
                const index = columnDefs.findIndex(x => x.field === c);
                if (index >= 0) columnDefs.splice(index, 1);
            });
        }

        vm.setRefreshAfterDelFn = function (directiveFn) {
            vm.refreshAfterDelDirFn = directiveFn;
        };

        vm.rowOnClick = function (rowEntity) {
            vm.offeringPeriodsSvc.selectedEnrollmentId = rowEntity.id;
            $state.go("EnrollmentDetails", { id: rowEntity.id });
        }

        vm.showParticipantId = function () {
            vm.selectedRows.forEach(function (item) {
                item.equityholderCode = item.equityholderCodeActual;
            });
        }

        vm.actionList = [
            {
                displayName: "NEW ENROLLMENT",
                action: newEnrollment,
                safeForReadOnly: false
            },
            {
                displayName: "UPDATE RESIDUAL SETTINGS TO PLAN",
                action: updateResidualSettingToPlan,
                safeForReadOnly: false
            },
            {
                displayName: "DELETE SELECTED",
                action: deleteSelected,
                safeForReadOnly: false
            },
            {
                displayName: "ENROLLMENT EMAIL",
                action: newEnrollment,
                safeForReadOnly: false,
                hide: true
            },
            {
                displayName: "Reveal Participant ID",
                action: vm.showParticipantId,
                hide: vm.eqhCodeVisible,
                disabled: true
            }
        ];

        function updateResidualSettingToPlan() {
            $confirm({ text: "The residual settings will be updated for ALL enrollments in the offering period. Are you sure?" },
                { size: "sm" })
                .then(function () {
                    var promise;
                    promise = adminEsppOfferingPeriodsService.updateResidualSettingToPlan(vm.offeringPeriodsSvc.selectedOfferingPeriodId);
                    promise.then(function (results) {
                        const alert = {} as IAlert;
                        alert.type = 'success';
                        alert.message = 'Residual settings on all enrollment records updated with plan setting successfully.';
                        uiAlertsService.clearAlerts();
                        uiAlertsService.addNewAlert(alert);
                    },
                        function (err) {
                            uiAlertsService.clearAlerts(alert);
                            uiAlertsService.createErrorAlert(err);
                        });
                });
        }

        vm.dataPager = function (pageSize, pageNum, asOfDate, filters, sort) {
            var deferredValue = $q.defer();
            if (angular.isUndefined(filters) || filters === null) {
                filters = {}
            }

            var promise = vm.offeringPeriodsSvc.getEnrollmentslist(vm.offeringPeriodsSvc.selectedOfferingPeriodId, pageSize, pageNum, filters, sort);
            promise.then(function (result) {

                // hide participant ID if flag is set
                if (!vm.eqhCodeVisible) {
                    result.data.forEach(function (item) {
                        item.equityholderCodeActual = item.equityholderCode;
                        item.equityholderCode = vm.listpageSvc.EqhBuffer;
                    });
                }

                deferredValue.resolve(result);
            });
            return deferredValue.promise;
        }

        function newEnrollment(rowEntity) {
            uiAlertsService.clearAlerts();
            var isCreatingNew = !angular.isDefined(rowEntity);

            var uibModalInsance = $uibModal.open({
                templateUrl: "/em/Areas/Administration/Angular/ESPPOfferingPeriods/admin.esppOfferingPeriods.modal.enrollmentNew.html",
                controller: "adminEOPEnrollmentNewController",
                controllerAs: "ctrl",
                size: "enrollment-period",
                backdrop: 'static',
                keyboard: false,
                resolve: {
                    enrollment: function () {
                        return angular.copy(rowEntity);
                    },
                    isCreatingNew: function () {
                        return isCreatingNew;
                    }
                }
            });

            uibModalInsance.result.then(function (isSaved) {
                if (isSaved) {
                    uiAlertsService.createSavedAlert();
                }

                $state.reload();
            });
        }

        function deleteSelected() {
            $confirm({ text: "Selected Enrollment will be deleted. This cannot be reversed." },
                { size: "sm" })
                .then(function () {
                    uiAlertsService.clearAlerts();
                    vm.spinner.active = true;

                    var alert = {
                        type: 'info',
                        message: 'Deleting ' + vm.selectedRows.length + ' Enrollments...'
                    }
                    uiAlertsService.addNewAlert(alert);
                    var enrollmentIds = _.pluck(vm.selectedRows, 'id');

                    var promise = adminEsppOfferingPeriodsService.deleteEnrollments(enrollmentIds);

                    promise.then(function (result) {

                        if (result.recordsChanged === vm.selectedRows.length) {
                            alert.type = 'success';
                            alert.message = 'Deleted ' + result.recordsChanged + ' Enrollment(s).';
                        } else if (result.recordsChanged === 0) {
                            alert.type = 'danger';
                            alert.message = 'None of the enrollments were deleted.';
                            result.warnings.forEach(function (warning) {
                                alert.message += '\n' + warning;
                            });
                        } else {
                            alert.type = 'warning';
                            result.warnings.forEach(function (warning) {
                                if (alert.message.length > 0) {
                                    alert.message += '\n' + warning;
                                } else {
                                    alert.message = warning;
                                }

                            });

                        }

                        uiAlertsService.clearAlerts();

                        uiAlertsService.addNewAlert(alert);
                        vm.refreshAfterDelDirFn();
                        vm.spinner.active = false;

                        //$state.reload();

                    }, function (err) {
                        uiAlertsService.clearAlerts(alert);
                        uiAlertsService.createErrorAlert(err);
                        vm.spinner.active = false;
                    });
                });
        };


        $scope.$watch(function () {
            return vm.selectedRows;
        },
            function (newVal, oldVal) {
                vm.actionList.forEach(function (action) {
                    if (action.displayName === "DELETE SELECTED") {
                        action.disabled = newVal.length === 0;
                    } else if (action.displayName === "REVEAL PARTICIPANT ID") {
                        action.disabled = vm.selectedRows.length === 0;
                    }
                });
            });

    }
})();