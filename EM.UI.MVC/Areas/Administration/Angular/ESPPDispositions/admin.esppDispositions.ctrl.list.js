(function () {
    angular.module("admin.esppDispositions").controller("adminEsppDispositionsController", ctrlFn);
    ctrlFn.$inject = ["adminEsppDispositionsService", "$confirm", "uiAlertsService", "$scope", "$q", "profileState", "downloadFileSvc", "listpageSvc"];

    function ctrlFn(adminEsppDispositionsService, $confirm, uiAlertsService, $scope, $q, profileState, downloadFileSvc, listpageSvc) {
        var me = this;
        me.esppDispositionService = adminEsppDispositionsService;
        me.showErrorMsg = false;
        me.spinnerStatus = { active: true };
        me.downloadFileSvc = downloadFileSvc;
        me.listpageSvc = listpageSvc;
        me.refreshAfterDelDirFn = null;
        // selected dispositions
        $scope.selectedEsppDispositions = [];
        me.profile = profileState.storage;
        me.roleId = me.profile.roleId;

        currentContext.set("ADMINISTRATION.DISPOSITIONS");

        //check to see if we should show or hide participant id for espp roles
        me.eqhCodeVisible = me.listpageSvc.EqhCodeVisible();

        // data to be passed into the list page directive
        var defer = $q.defer();
        me.serverFilters = defer.promise;
        var filterOptionsObj = [];
        filterOptionsObj.push({ id: 'dispositionType', value: ['Certification', 'Gift - Not to Spouse', 'Other Disposition', 'Other Qualifying Disposition',
                                    'Other Transfer','QDRO Transfer','Sale','Transfer to Estate','Transfer to Non-ESPP Account','Transfer to Other Broker','Transfer to Spouse'] });
        defer.resolve(filterOptionsObj);

        // name of the page to be passed into the list page directive
        me.pageName = "Dispositions";

        me.columnDefs = [
            { field: 'dispositionSequenceNumber', displayName: 'DISPOSITION SEQUENCE NUMBER', visible: true },
            { field: 'dispositionNumber', displayName: 'DISPOSITION NUMBER', visible: true },
            { field: 'equityHolder.displayName', displayName: 'PARTICIPANT NAME', visible: true },
            { field: 'equityHolder.equityHolderCode', displayName: 'PARTICIPANT ID', visible: true },
            { field: 'dispositionType', displayName: 'DISPOSITION TYPE', visible: true, filter: { type: 'select' }},
            { field: 'dispositionDate', cellFilter: 'datetimeformat', displayName: 'DISPOSITION DATE', type: 'date', visible: true, filterCellFiltered: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'shares', displayName: 'SHARES', visible: true, type: 'number', filterCellFiltered: false, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header' },
            { field: 'dispositionPrice', displayName: 'DISPOSITION PRICE', visible: true, cellFilter: 'number', filterCellFiltered: false, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header' }

        ];


        // functions MUST appear above the action list due to hoisting issues
        me.newEsppDisposition = function () {
            // redirect to the MVC controller
            window.location.href = '/em/Administration/EsppDispositions/Detail/';
        }

        me.deleteDisposition = function () {
             $confirm({ text: 'Deleting a Disposition is permanent and cannot be undone. The Disposition will be permanently deleted. Do you want to proceed?' }, { size: 'sm' }).then(function () {
                uiAlertsService.clearAlerts();
                me.spinnerStatus.active = true;

                var alert = {
                    type: 'info',
                    message: 'Deleting ' + $scope.selectedEsppDispositions.length + ' Disposition(s)...'
                }
                uiAlertsService.addNewAlert(alert);

                var promises = [];
                $scope.selectedEsppDispositions.forEach(function (disposition) {

                    promises.push(me.esppDispositionService.deleteDisposition(disposition.id));
                });

                $q.all(promises).then(function (results) {
                    var successfulCount = 0;

                    results.forEach(function (result) {
                        if (result.successful) successfulCount++;
                    });

                    if (successfulCount === $scope.selectedEsppDispositions.length) {
                        alert.type = 'success';
                        alert.message = 'Deleted ' + successfulCount + ' dispositions(s).';
                    }
                    else {
                        alert.type = 'warning';
                        alert.message = 'Unable to delete all dispositions(s).';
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

        me.setRefreshAfterDelFn = function (directiveFn) {
            me.refreshAfterDelDirFn = directiveFn;
        };

        me.showParticipantId = function () {
            $scope.selectedEsppDispositions.forEach(function (item) {
                item.equityHolder.equityHolderCode = item.equityHolder.equityHolderCodeActual;
            });
        }

        // action list to be passed into the list page directive
        me.actionList = [
            {
                displayName: 'New ESPP Disposition',
                action: me.newEsppDisposition,
                safeForReadOnly: false
            },
            {
                displayName: 'DELETE SELECTED',
                action: me.deleteDisposition,
                safeForReadOnly: false
            },
            {
                displayName: "Reveal Participant ID",
                action: me.showParticipantId,
                hide: me.eqhCodeVisible,
                disabled: true
            },
            {
                displayName: "EXPORT ALL",
                action: exportAll
            }
        ];

        // the grid will use this url and track on the "id" property of the row entity on the end to get to a detail page
        me.detailRelativeUrl = '/em/Administration/EsppDispositions/Detail/';

        //export All Dispositions
        function exportAll() {
            var promise = me.esppDispositionService.ExportAllDispositions();
            promise.then(function (response) {
                // detected octet-stream means I'm receiving a csv.
                if (response.headers !== undefined && response.headers["content-type"] === "application/octet-stream") {
                    var headers = response.headers;
                    var fileName = "downloadAll.csv";
                    var contentType = headers["content-type"];
                    me.downloadFileSvc.downloadFile(response.data, fileName, contentType);
                    return;
                }
            });
        }

        // Data load
        //var dataPromise = me.esppDispositionService.getEsppDispositions();
        //me.datasourcePromise = dataPromise;

        me.dataPager = function (pageSize, pageNum, theDate, filters, sort) {
            var deferredValue = $q.defer();
            
            var promise = me.esppDispositionService.getEsppDispositions(pageSize, pageNum, filters, sort);
            promise.then(function (result) {

                // hide participant ID if flag is set
                if (!me.eqhCodeVisible) {
                    result.data.forEach(function (item) {
                        item.equityHolder.equityHolderCodeActual = item.equityHolder.equityHolderCode;
                        item.equityHolder.equityHolderCode = me.listpageSvc.EqhBuffer;
                    });
                }

                deferredValue.resolve(result);
            });
            return deferredValue.promise;
        }

        $scope.$watch('selectedEsppDispositions',
            function () {
                me.actionList.forEach(function (action) {
                    if (action.displayName === "REVEAL PARTICIPANT ID") {
                        action.disabled = $scope.selectedEsppDispositions.length === 0;
                    }
                });
            });
    }
})();