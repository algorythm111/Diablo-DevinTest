(() => {

    class AdminGrantsISODDController {

        public readonly gridOptions = { columnDefs: [], data: [] };
        public readonly safeForReadOnly = this.$localStorage.userProfileLocal.securityLevel >= 2;
        public readonly selectedISODDs = [];

        public isInitialized = false;
        public newISODD = this.grantService.getEmptyISODD();
        public changeGridHeight = false;
        public exerSeqNos = [];

        static readonly $inject = [
            "grantService",
            "grantGateway",
            "validationService",
            "$scope",
            "uiAlertsService",
            "$q",
            "$localStorage"
        ];

        constructor(
            private readonly grantService: GrantService,
            private readonly grantGateway: GrantGateway,
            private readonly validationService: ValidationService,
            private readonly $scope,
            private readonly uiAlertsService: uic.UiAlertsService,
            private readonly $q: ng.IQService,
            private readonly $localStorage: LocalStorageService,
        ) {
            this.setupDataForISODD();

            this.grantGateway.getExercises(grantService.grant.id)
                .then((result) => {
                    this.exerSeqNos = [];
                    result.data.forEach((exer) => {
                        this.exerSeqNos.push(exer.sequenceNumber);
                    });
                });

            $scope.$on("manualValidation", (event, data) => {
                validationService.setFormDirty($scope.transactionsForm);
            });

            $scope.$on("grantDataReady", () => {
                this.setupDataForISODD();
            });
            this.isInitialized = true;
        }

        private getColumnDefs = () => {
            return [
                {
                    field: "dispositionNumber",
                    displayName: "Disposition Number",
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    type: "number",
                    minWidth: 150,
                },
                {
                    field: "exerciseSequenceNumber",
                    displayName: "Exercise Sequence Number",
                    enableColumnMenu: false,
                    enableCellEdit: true,
                    type: "number",
                    minWidth: 200,
                },
                {
                    field: "clientDispositionNumber",
                    displayName: "Client Disposition Number",
                    enableColumnMenu: false,
                    enableCellEdit: true,
                    type: "text",
                    minWidth: 200,
                },
                {
                    field: "exerciseDate",
                    displayName: "Exercise Date",
                    enableColumnMenu: false,
                    filterCellFiltered: true,
                    cellFilter: 'companyDate',
                    enableCellEdit: true,
                    type: "date",
                    minWidth: 150,
                    cellClass: 'grid-align-center',
                    editableCellTemplate:
                        "<div><form name=\"inputForm\">" +
                        "<date-picker-inline-edit input-id=\"exerciseDate\" input-name=\"exerciseDate\" date-model=\"MODEL_COL_FIELD\"></date-picker-inline-edit>" +
                        "</form></div>"
                },
                {
                    field: "fairMarketPriceOnExercise",
                    displayName: "FMV on Exercise Date",
                    enableColumnMenu: false,
                    enableCellEdit: true,
                    type: "number",
                    cellClass: 'grid-align-number-right',
                    cellFilter: this.grantService.priceCellFilter,
                    minWidth: 200,
                },
                {
                    field: "dispositionDate",
                    displayName: "Disposition Date",
                    enableColumnMenu: false,
                    filterCellFiltered: true,
                    cellFilter: 'companyDate',
                    enableCellEdit: true,
                    type: "date",
                    minWidth: 150,
                    cellClass: 'grid-align-center',
                    editableCellTemplate:
                        "<div><form name=\"inputForm\">" +
                        "<date-picker-inline-edit input-id=\"dispositionDate\" input-name=\"dispositionDate\" date-model=\"MODEL_COL_FIELD\"></date-picker-inline-edit>" +
                        "</form></div>"
                },
                {
                    field: "marketPriceOnDispositionDate",
                    displayName: "Market Price On Disposition Date",
                    enableColumnMenu: false,
                    enableCellEdit: true,
                    type: "number",
                    cellClass: 'grid-align-number-right',
                    cellFilter: this.grantService.priceCellFilter,
                    minWidth: 250,
                },
                {
                    field: "sharesDisposed",
                    displayName: "Shares Disposed",
                    enableColumnMenu: false,
                    enableCellEdit: true,
                    type: "number",
                    minWidth: 150,
                    cellFilter: 'companyShare',
                },
                {
                    field: "source",
                    displayName: "Source",
                    enableColumnMenu: false,
                    editableCellTemplate: 'ui-grid/dropdownEditor',
                    enableCellEdit: true,
                    type: "text",
                    minWidth: 150,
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
                    field: "ordinaryIncome",
                    displayName: "Ordinary Income",
                    enableColumnMenu: false,
                    enableCellEdit: true,
                    type: "number",
                    cellClass: 'grid-align-number-right',
                    cellFilter: this.grantService.priceCellFilter,
                    minWidth: 150,
                },
                {
                    field: "transactionAmount",
                    displayName: "Transaction Amount",
                    enableColumnMenu: false,
                    enableCellEdit: true,
                    type: "number",
                    cellClass: 'grid-align-number-right',
                    cellFilter: this.grantService.priceCellFilter,
                    minWidth: 150,
                }
            ];
        }

        private setupDataForISODD = () => {
            this.gridOptions.columnDefs = this.getColumnDefs();
            if (this.grantService.grant.isoDisqualifyingDispositions) {
                this.gridOptions.data = this.grantService.grant.isoDisqualifyingDispositions.forEach(item => {
                    if (item.exerciseSequenceNumber === 0) {
                        item.exerciseSequenceNumber = null;
                    }
                });

                this.gridOptions.data = this.grantService.grant.isoDisqualifyingDispositions;
                this.changeGridHeight = this.gridOptions.data.length > 5;
            }
        }

        // add new ISO DD 
        public addNewISODD = () => {

            const activeForm = this.$scope.isoddForm as IFormController;

            if (activeForm.$invalid) {
                this.validationService.setFormDirty(activeForm);
                this.uiAlertsService.danger("There are missing fields required for save. See the tabs and fields indicated below.");
                this.$scope.$broadcast('manualValidation', true);
            } else {
                this.isInitialized = false;
                this.uiAlertsService.clearAndSaving();

                const grantId = this.grantService.grant.id;
                const savePromise = this.grantService.createISODD(grantId, this.newISODD);

                savePromise.then((result) => {
                    if (result.successful) {
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.createSavedAlert();

                        const getPromise = this.grantService.getISODDs(grantId);
                        getPromise.then((result) => {
                            result.data.forEach(item => {
                                item.exerciseDate = item.exerciseDate ? new Date(item.exerciseDate) : null;
                                item.dispositionDate = item.dispositionDate ? new Date(item.dispositionDate) : null;
                            });

                            this.gridOptions.data = result.data;
                        });
                        getPromise.catch((err) => {
                            this.uiAlertsService.clearAlerts();
                            this.uiAlertsService.createErrorAlert(err);
                        });

                        this.newISODD = this.grantService.getEmptyISODD();
                    }
                });
                savePromise.catch((err) => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(err);
                });
                savePromise.finally(() => {
                    activeForm.$setPristine();
                    this.isInitialized = true;
                });
            }
        }

        // delete selected isodds
        public deleteISODDs = () => {
            const deleteTable = {};
            this.uiAlertsService.info("Deleting...");

            const deletePromises = [];
            this.selectedISODDs.forEach((isodd) => {
                deletePromises.push(this.grantService.deleteISODD(this.grantService.grant.id, isodd.id));
                if (!deleteTable[isodd.id]) {
                    deleteTable[isodd.id] = true;
                }
            });

            this.isInitialized = false;
            this.$q.all(deletePromises)
                .finally(() => this.isInitialized = true)
                .then((results) => {

                    let deleteNum = 0;

                    results.forEach((result) => {
                        if (result.successful) {
                            deleteNum++;
                        }
                    });

                    if (deleteNum === this.selectedISODDs.length) {
                        this.uiAlertsService.success('Deleted ' + deleteNum + ' ISO Disqualifying Disposition(s) successfully');
                        const newOptionData = [];
                        this.gridOptions.data.forEach((isodd) => {
                            if (!deleteTable[isodd.id]) {
                                newOptionData.push(isodd);
                            }
                        });

                        this.gridOptions.data = newOptionData;
                    } else {
                        this.uiAlertsService.danger('Unable to delete all selected ISO Disqualifying Disposition(s).');

                        const getPromise = this.grantService.getISODDs(void 0); // TODO check param
                        getPromise.then((result) => {
                            this.gridOptions.data = result.data;
                        });
                        getPromise.catch((err) => {
                            this.uiAlertsService.clearAlerts();
                            this.uiAlertsService.createErrorAlert(err);
                        });
                    }
                }, (err) => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(err);
                });
        }

        // save change to ISODD 
        public saveChangedISODD = (rowEntity, oldValue) => {
            this.uiAlertsService.clearAndSaving();

            const savePromise = this.grantService.updateISODD(this.grantService.grant.id, rowEntity.id, rowEntity);
            savePromise.then((result) => {
                if (result.successful) {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createSavedAlert();
                }
            });
            savePromise.catch((err) => {
                this.uiAlertsService.clearAlerts();
                this.uiAlertsService.createErrorAlert(err);
            });
        }
    }

    angular.module('admin.grants').controller('adminGrantsISODDController', AdminGrantsISODDController);

})();