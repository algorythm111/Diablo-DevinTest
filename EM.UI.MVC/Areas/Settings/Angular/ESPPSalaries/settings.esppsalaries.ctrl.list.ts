(function () {
    angular.module("settings.esppSalaries").controller("settingsEsppSalariesController", ctrlFn);
    ctrlFn.$inject = ["settingsEsppSalariesService", "$confirm", "uiAlertsService", "$scope", "$q", "profileState", "validationService", "deleteService", "$localStorage", "$state", "uiGridConstants", "listpageSvc"];

    function ctrlFn(settingsEsppSalariesService, $confirm, uiAlertsService, $scope, $q, profileState, validationService, deleteService, $localStorage, $state, uiGridConstants, listpageSvc) {
        var me = this;
        me.settingsEsppSalariesService = settingsEsppSalariesService;
        me.allowMulticurrency = $localStorage.userProfileLocal.companyCurrencySettings?.allowMultiCurrency;
        me.spinnerStatus = { active: true };
        me.listpageSvc = listpageSvc;
        me.refreshAfterDelDirFn = null;
        uiAlertsService.alerts = [];
        me.selectedSalaries = [];
        me.profile = profileState.storage;
        me.roleId = me.profile.roleId;
        setTimeout(function () { currentContext.set("SETTINGS.ESPPSALARIES") }, 10);
       
        // data to be passed into the list page directive
        me.datasource = { data: [] };

        //check to see if we should show or hide participant id for espp roles
        me.eqhCodeVisible = me.listpageSvc.EqhCodeVisible();

        // name of the page to be passed into the list page directive
        me.pageSource = "ESPPSalaries";
        me.pageName = "Salaries";
        var defer = $q.defer();
        var filterOptionsObj =[];
        filterOptionsObj.push({ id: 'payFrequency', value: ['Weekly', 'Bi-Weekly', 'Monthly', 'Semi-Monthly'] });
        me.serverFilters = defer.promise;
        defer.resolve(filterOptionsObj);
        me.columnDefs =  [
                { field: 'name', displayName: 'Name (Last, First)', enableColumnMenu: false, enableCellEdit: false, visible: true },
                { field: 'equityholderCode', displayName: 'Participant ID', enableColumnMenu: false, enableCellEdit: false, visible: true },
                { field: 'department', displayName: 'Department', enableColumnMenu: false, enableCellEdit: false},
                { field: 'asOfDate', displayName: 'Date', enableColumnMenu: false, enableCellEdit: false, cellFilter: 'datetimeformat', filterCellFiltered: false, type: 'date', visible: true },
                {
                    field: 'annualSalary', displayName: 'Annual Salary', enableColumnMenu: false, enableCellEdit: false, visible: true, type: "number",
                    filterCellFiltered: true, cellClass: 'grid-align-number-right', cellFilter: 'customCurrency | suffix:(row.entity.annualSalaryCurrency || entity.annualSalaryCurrency)',
                    filter: {
                        condition: function (searchTerm, cellValue) {
                            var regex = new RegExp('\,', 'g');
                            var str = cellValue.replace(regex, '');
                            var strSearchteam = searchTerm.replace(new RegExp("\\\\", "gi"), "");
                            if (searchTerm.indexOf(",") == -1) {
                                var result = str.indexOf(strSearchteam);
                                if (result == 0) {
                                    return true;
                                }
                                else {
                                    return false;
                                }
                            }
                            else {
                                var result = cellValue.indexOf(strSearchteam);
                                if (result == 0) {
                                    return true;
                                }
                                else {
                                    return false;
                                }
                            }
                            return true;

                        }
                    }
            },
            { displayName: "Annual Salary Currency", field: "annualSalaryCurrency", visible: false },
            { field: 'payFrequency', displayName: 'Pay Frequency', enableColumnMenu: false, enableCellEdit: false, visible: true, filter: { type: 'select' }  }
            ];

        me.newEsppSalary = function () {
            window.location.href = '/em/Settings/ESPPSalaries/Detail';
        }
        me.setRefreshAfterDelFn = function (directiveFn) {
            me.refreshAfterDelDirFn = directiveFn;
        };

        // Delete
        me.deleteSelected = function () {
            $confirm({ text: 'Deleting Payroll Data is permanent and cannot be undone. Do you want to proceed?' }, { size: 'sm' }).then(function () {
                uiAlertsService.clearAlerts();
                me.spinnerStatus.active = true;
                var alert = {
                    type: 'info',
                    message: 'Deleting ' + me.selectedSalaries.length + ' Payroll Data(s)...'
                }
                uiAlertsService.addNewAlert(alert);
                
                var promises = [];
                me.selectedSalaries.forEach(function (salary) {

                    promises.push(settingsEsppSalariesService.deleteEsppSalary(salary.id));
                });

                $q.all(promises).then(function (results) {
                    var successfulCount = 0;

                    results.forEach(function (result) {
                        if (result.successful) successfulCount++;
                    });

                    if (successfulCount === me.selectedSalaries.length) {
                        alert.type = 'success';
                        alert.message = 'Deleted ' + successfulCount + ' Payroll Data(s).';
                    }
                    else {
                        alert.type = 'warning';
                        alert.message = 'Unable to delete all Payroll Data(s).';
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

        me.showParticipantId = function () {
            me.selectedSalaries.forEach(function (item) {
                item.equityholderCode = item.equityholderCodeActual;
            });
        }

        // action list to be passed into the list page directive
        me.actionList = [
            {
                displayName: 'New Salary',
                action: me.newEsppSalary,
                safeForReadOnly: false
            },
            {
                displayName: 'Delete Selected',
                action: me.deleteSelected,
                safeForReadOnly: false
            },
            {
                displayName: "Reveal Participant ID",
                action: me.showParticipantId,
                hide: me.eqhCodeVisible,
                disabled: true
            }
        ];

        //var dataPromise = me.settingsEsppSalariesService.getEsppSalariesList();
        //me.datasourcePromise = dataPromise;

        me.dataPager = function (pageSize, pageNum, theDate, filters, sort) {
            var deferredValue = $q.defer();
            exportColumn();
            var promise = me.settingsEsppSalariesService.getEsppSalariesList(pageSize, pageNum, filters, sort);
            promise.then(function (result) {

                // hide participant ID if flag is set
                if (!me.eqhCodeVisible) {
                    result.data.forEach(function (item) {
                        item.equityholderCodeActual = item.equityholderCode;
                        item.equityholderCode = me.listpageSvc.EqhBuffer;
                    });
                }

                deferredValue.resolve(result);
            });
            return deferredValue.promise;
        }

        function exportColumn() {
            if (!me.allowMulticurrency) {
                // When multi-currency is off, take out related columns.
                const columnDefs = me.columnDefs as uiGrid.IColumnDef[];
                ['annualSalaryCurrency'].forEach(c => {
                    var indices = columnDefs.map((e, i) => e.field === c ? i : -1).filter(Number)
                    for (var i = indices.length - 1; i >= 0; i--) {
                        if (indices[i] >= 0)
                            columnDefs.splice(indices[i], 1);
                    }
                });
                
            }
        }

        // the grid will use this url and track on the "id" property of the row entity on the end to get to a detail page
        me.detailRelativeUrl = '/em/Settings/ESPPSalaries/Detail/';

        $scope.$watch(function () {
                return me.selectedSalaries;
            },
            function (newVal, oldVal) {
                me.actionList.forEach(function (action) {
                    if (action.displayName === "REVEAL PARTICIPANT ID") {
                        action.disabled = me.selectedSalaries.length === 0;
                    }
                });
            });
    }
})();