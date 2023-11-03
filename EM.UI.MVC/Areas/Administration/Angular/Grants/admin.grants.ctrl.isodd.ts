(function () {

    'use strict';

    angular.module('admin.grants').controller('adminGrantsISODDController', controllerFn);

    controllerFn.$inject = ["grantService", "grantGateway", "validationService", "$scope", "uiAlertsService", "$q", "$timeout", "$localStorage"];

    function controllerFn(grantService: GrantService, grantGateway, validationService, $scope, uiAlertsService, $q, $timeout, $localStorage) {

        var vm = this;
        vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;

        vm.grantService = grantService;
        vm.grantGateway = grantGateway;
        vm.isInitialized = false;
        vm.newISODD = grantService.getEmptyISODD();
        vm.changeGridHeight = false;
        vm.selectedISODDs = [];
        vm.gridOptions = {};
        vm.exerSeqNos = [];
        vm.stockExchangeCurrency = grantService.grant.stockExchangeCurrency;  // TODO won't set if grant is loading
        vm.gridOptions.columnDefs = [
            {
                field: "dispositionNumber", displayName: "Disposition Number", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 150
            },
            {
                field: "exerciseSequenceNumber", displayName: "Exercise Sequence Number", enableColumnMenu: false, enableCellEdit: true, type: "number", minWidth: 200
            },
            {
                field: "clientDispositionNumber", displayName: "Client Disposition Number", enableColumnMenu: false, enableCellEdit: true, type: "text", minWidth: 200
            },
            {
                field: "exerciseDate", displayName: "Exercise Date", enableColumnMenu: false, filterCellFiltered: true, cellFilter: 'date:"MM/dd/yyyy"', enableCellEdit: true, type: "date",
                minWidth: 150, cellClass: 'grid-align-center',
                editableCellTemplate:
                    "<div><form name=\"inputForm\">" +
                    "<date-picker-inline-edit input-id=\"exerciseDate\" input-name=\"exerciseDate\" date-model=\"MODEL_COL_FIELD\"></date-picker-inline-edit>" +
                    "</form></div>"
            },
            {
                field: "fairMarketPriceOnExercise", displayName: "FMV on Exercise Date", enableColumnMenu: false, enableCellEdit: true, type: "number", cellClass: 'grid-align-number-right', cellFilter: `customCurrency | suffix:'${vm.stockExchangeCurrency}'`, minWidth: 200
            },
            {
                field: "dispositionDate", displayName: "Disposition Date", enableColumnMenu: false, filterCellFiltered: true, cellFilter: 'date:"MM/dd/yyyy"', enableCellEdit: true, type: "date",
                minWidth: 150, cellClass: 'grid-align-center',
                editableCellTemplate:
                    "<div><form name=\"inputForm\">" +
                    "<date-picker-inline-edit input-id=\"dispositionDate\" input-name=\"dispositionDate\" date-model=\"MODEL_COL_FIELD\"></date-picker-inline-edit>" +
                    "</form></div>"
            },
            {
                field: "marketPriceOnDispositionDate", displayName: "Market Price On Disposition Date", enableColumnMenu: false, enableCellEdit: true, type: "number", cellClass: 'grid-align-number-right', cellFilter: `customCurrency | suffix:'${vm.stockExchangeCurrency}'`, minWidth: 250
            },
            {
                field: "sharesDisposed", displayName: "Shares Disposed", enableColumnMenu: false, enableCellEdit: true, type: "number", minWidth: 150, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "source", displayName: "Source", enableColumnMenu: false, editableCellTemplate: 'ui-grid/dropdownEditor', enableCellEdit: true, type: "text", minWidth: 150,
                editDropdownOptionsArray: [
                    { id: 'At Exercise (SDS)', value: 'At Exercise (SDS)' },
                    { id: 'At Exercise (WHTC)', value: 'At Exercise (WHTC)' },
                    { id: 'At Exercise (SDS/WHTC)', value: 'At Exercise (SDS/WHTC)' },
                    { id: 'Sale', value: 'Sale' },
                    { id: 'Gift', value: 'Gift' },
                    { id: 'Other', value: 'Other' }
                ],
                filter: { type: 'select' }
            },
            {
                field: "ordinaryIncome", displayName: "Ordinary Income", enableColumnMenu: false, enableCellEdit: true, type: "number", cellClass: 'grid-align-number-right', cellFilter: `customCurrency | suffix:'${vm.stockExchangeCurrency}'`, minWidth: 150
            },
            {
                field: "transactionAmount", displayName: "Transaction Amount", enableColumnMenu: false, enableCellEdit: true, type: "number", cellClass: 'grid-align-number-right', cellFilter: `customCurrency | suffix:'${vm.stockExchangeCurrency}'`, minWidth: 150
            }
        ];

        function setupDataForISODD() {
            if (vm.grantService.grant.isoDisqualifyingDispositions) {
                vm.gridOptions.data = vm.grantService.grant.isoDisqualifyingDispositions.forEach(function (item) {
                    if (item.exerciseSequenceNumber === 0) {
                        item.exerciseSequenceNumber = null;
                    }
                });

                vm.gridOptions.data = vm.grantService.grant.isoDisqualifyingDispositions;
                vm.changeGridHeight = vm.gridOptions.data.length > 5;
            }
        }

        setupDataForISODD();

        // add new ISO DD 
        vm.addNewISODD = function () {

            var activeForm = $scope.isoddForm;

            if (activeForm.$invalid) {
                validationService.setFormDirty(activeForm);
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert("There are missing fields required for save. See the tabs and fields indicated below.");
                $scope.$broadcast('manualValidation', true);
            } else {

                vm.isInitialized = false;
                uiAlertsService.clearAlerts();
                var alert: IAlert = {
                    type: "info",
                    message: "Saving..."
                };
                uiAlertsService.addNewAlert(alert);

                var grantId = vm.grantService.grant.id;
                var savePromise = grantService.createISODD(grantId, vm.newISODD);

                savePromise.then(function (result) {
                    if (result.successful) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createSavedAlert();

                        var getPromise = grantService.getISODDs(grantId);
                        getPromise.then(function (result) {

                            result.data.forEach(function (item) {
                                item.exerciseDate = item.exerciseDate ? new Date(item.exerciseDate) : null;
                                item.dispositionDate = item.dispositionDate ? new Date(item.dispositionDate) : null;
                            });

                            vm.gridOptions.data = result.data;
                        });
                        getPromise.catch(function (err) {
                            uiAlertsService.clearAlerts();
                            uiAlertsService.createErrorAlert(err);
                        });

                        vm.newISODD = grantService.getEmptyISODD();
                    }
                });
                savePromise.catch(function (err) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(err);
                });
                savePromise.finally(function () {
                    activeForm.$setPristine();
                    vm.isInitialized = true;
                });

            }
        }

        // delete selected isodds
        vm.deleteISODDs = function () {
            uiAlertsService.clearAlerts();
            vm.isInitialized = false;
            const alert: IAlert = {
                type: "info",
                message: "Deleting..."
            };

            var deleteTable = {};
            uiAlertsService.addNewAlert(alert);

            var deletePromises = [];
            vm.selectedISODDs.forEach(function (isodd) {
                deletePromises.push(grantService.deleteISODD(vm.grantService.grant.id, isodd.id));
                if (!deleteTable[isodd.id]) {
                    deleteTable[isodd.id] = true;
                }
            });

            $q.all(deletePromises).then(function (results) {

                var deleteNum = 0;

                results.forEach(function (result) {
                    if (result.successful) {
                        deleteNum++;
                    }
                });

                if (deleteNum === vm.selectedISODDs.length) {
                    alert.type = 'success';
                    alert.message = 'Deleted ' + deleteNum + ' ISO Disqualifying Disposition(s) successfully';

                    uiAlertsService.clearAlerts();
                    uiAlertsService.addNewAlert(alert);
                    var newOptionData = [];
                    vm.gridOptions.data.forEach(function (isodd) {
                        if (!deleteTable[isodd.id]) {
                            newOptionData.push(isodd);
                        }
                    });

                    vm.gridOptions.data = newOptionData;
                    vm.isInitialized = true;

                } else {
                    alert.type = 'danger';
                    alert.message = 'Unable to delete all selected ISO Disqualifying Disposition(s).';
                    uiAlertsService.clearAlerts();
                    uiAlertsService.addNewAlert(alert);

                    var getPromise = grantService.getISODDs(void 0); // TODO check param
                    getPromise.then(function (result) {
                        vm.gridOptions.data = result.data;
                    });
                    getPromise.catch(function (err) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createErrorAlert(err);
                    });
                }
            }, function (err) {

                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(err);
                vm.isInitialized = true;
            });

        }

        // save change to ISODD 
        vm.saveChangedISODD = function (rowEntity, oldValue) {
            uiAlertsService.createSavingAlert();

            var savePromise = grantService.updateISODD(vm.grantService.grant.id, rowEntity.id, rowEntity);
            savePromise.then(function (result) {
                if (result.successful) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createSavedAlert();
                }
            });
            savePromise.catch(function (err) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(err);
            });
            savePromise.finally(function () {
                uiAlertsService.clearAlerts();
            });
        }


        var exerPromise = vm.grantGateway.getExercises(vm.grantService.grant.id);
        exerPromise.then(function (result) {
            vm.exerSeqNos = [];
            result.data.forEach(function (exer) {
                vm.exerSeqNos.push(exer.sequenceNumber);
            });
        });

        $scope.$on("manualValidation", function (event, data) {
            validationService.setFormDirty($scope.transactionsForm);
        });

        $scope.$on("grantDataReady", function () {
            setupDataForISODD();
        });



        vm.isInitialized = true;


    }

})();