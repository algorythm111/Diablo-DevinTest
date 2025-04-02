(function () {
    angular.module("admin.esppEnrollments").controller("adminEsppEnrollmentsController", ctrlFn);
    ctrlFn.$inject = ["adminEsppEnrollmentsService", "$confirm", "uiAlertsService", "$scope", "$q", "profileState", "downloadFileSvc", "listpageSvc", "$localStorage"];

    function ctrlFn(adminEsppEnrollmentsService, $confirm, uiAlertsService, $scope, $q, profileState, downloadFileSvc, listpageSvc, $localStorage: LocalStorageService) {
        var me = this;
        me.esppEnrollmentsService = adminEsppEnrollmentsService;
        me.spinnerStatus = { active: true };
        me.downloadFileSvc = downloadFileSvc;
        me.listpageSvc = listpageSvc;
        $scope.selectedEsppTransaction = [];

        const userLocalProfile: UserProfileLocalStorage = $localStorage.userProfileLocal;
        const allowMultiCurrency: boolean = userLocalProfile?.companyCurrencySettings?.allowMultiCurrency;

        currentContext.set("ADMINISTRATION.ESPPENROLLMENTS");

        //check to see if we should show or hide participant id for espp roles
        me.eqhCodeVisible = me.listpageSvc.EqhCodeVisible();

        var defer = $q.defer();
        me.serverFilters = defer.promise;
        var filterOptionsObj = [];
        filterOptionsObj.push(
            { id: 'electionType', value: ['Percent', 'Dollar', 'LumpSum', 'Withdrawn', 'Suspend', 'Refund'] },
            { id: 'enrollmentType', value: ['Enrollment Period Change', 'Change Payroll', 'Change LumpSum', 'Withdrawn', 'Suspend', 'Refund'] }
        );
        defer.resolve(filterOptionsObj);

        me.showParticipantId = function () {
            $scope.selectedEsppEnrollments.forEach(function (item) {
                item.equityholdercode = item.equityholdercodeActual;
            });
        }

        // action list to be passed into the list page directive
        me.actionList = [
            {
                displayName: "Reveal Participant ID",
                action: me.showParticipantId,
                hide: me.eqhCodeVisible,
                disabled: true
            }
        ];

        // name of the page to be passed into the list page directive
        me.pageName = "Enrollment List";

        me.columnDefs = [
            { field: 'name', displayName: 'NAME', visible: true, maskColumns: 'f_FIRST NAME|f_LAST NAME|f_OWNER NAME|f|MIDDLE NAME' },
            { field: 'equityholdercode', displayName: 'PARTICIPANT ID', visible: true, maskColumns: 'f_PARTICIPANT ID' },
            { field: 'planName', displayName: 'PLAN', visible: true },
            { field: 'opName', displayName: 'OP NAME', visible: true },
            { field: 'opBeginDate', displayName: 'OP BEGIN DATE', visible: true, type: 'date', cellFilter: 'datetimeformat', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'opEndDate', displayName: 'OP END DATE', visible: true, type: 'date', cellFilter: 'datetimeformat', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'ppName', displayName: 'PP NAME', visible: true },
            { field: 'ppBeginDate', displayName: 'PP BEGIN DATE', visible: true, type: 'date', cellFilter: 'datetimeformat', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'ppEndDate', displayName: 'PP END DATE', visible: true, type: 'date', cellFilter: 'datetimeformat', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'terminationDate', displayName: 'TERMINATION DATE', visible: true, type: 'date', cellFilter: 'datetimeformat', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', maskColumns: 'f_TERMINATION DATE' },
            { field: 'enrollmentStatus', displayName: 'ENROLLMENT STATUS', visible: true },
            { field: 'electionDate', displayName: 'ELECTION DATE', visible: true, type: 'date', cellFilter: 'datetimeformat', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'payrollAmount', displayName: 'AMT OR PCT', visible: true, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency | suffix:(row.entity.payrollCurrency || entity.payrollCurrency)', filterCellFiltered: true },
            { field: 'payrollCurrency', displayName: 'AMT CURRENCY', visible: false },
            { field: 'enrollmentType', displayName: 'ENROLLMENT TYPE', visible: true, filter: { type: 'select' } },
            { field: 'lastModDateTime', displayName: 'LAST MOD DATE', visible: true, type: 'date' },
            { field: "payrollSiteId", displayName: "PAYROLL SITE ID", visible: false },
            { field: "payrollLocation", displayName: "PAYROLL LOCATION", visible: false }
        ];

        // When multi-currency is off, take out related columns.
        if (!allowMultiCurrency) {
            const columnDefs = me.columnDefs as uiGrid.IColumnDef[];
            const index = columnDefs.findIndex(x => x.field === 'payrollCurrency');
            if (index >= 0) columnDefs.splice(index, 1);
        }

        me.detailRelativeUrl = '/em/Administration/ESPPOfferingPeriods/Detail/';
        me.pageSource = 'ESPPEnrollments';

        me.goToDetails = function(rowEntity) {
            if(userLocalProfile.accessibleMenus.indexOf('ADMINISTRATION.ESPPOFFERINGPERIODS.OFFERINGPERIODSDETAIL.ENROLLMENT.ENROLLMENTDETAILS') > -1) {
                window.location.href = `${me.detailRelativeUrl + rowEntity.offeringPeriodID}#/Enrollment/${rowEntity.enrollmentId}/Details`;
            }
            else if(userLocalProfile.accessibleMenus.indexOf('ADMINISTRATION.ESPPOFFERINGPERIODS.OFFERINGPERIODSDETAIL.ENROLLMENT.ENROLLMENTHISTORY') > -1) {
                window.location.href = `${me.detailRelativeUrl + rowEntity.offeringPeriodID}#/Enrollment/${rowEntity.enrollmentId}/History`;
            }
        }

        me.dataPager = function (pageSize, pageNum, theDate, filters, sort) {
            var deferredValue = $q.defer();

            var promise = me.esppEnrollmentsService.getEnrollmentLists(pageSize, pageNum, filters, sort);
            promise.then(function (result) {

                // hide participant ID if flag is set
                if (!me.eqhCodeVisible) {
                    result.data.forEach(function (item) {
                        item.equityholdercodeActual = item.equityholdercode;
                        item.equityholdercode = me.listpageSvc.EqhBuffer;
                    });
                }

                deferredValue.resolve(result);
            });
            return deferredValue.promise;
        }

        $scope.$watch('selectedEsppEnrollments',
            function () {
                me.actionList.forEach(function (action) {
                    if (action.displayName === "REVEAL PARTICIPANT ID") {
                        action.disabled = $scope.selectedEsppEnrollments.length === 0;
                    }
                });
            });
    }
})();