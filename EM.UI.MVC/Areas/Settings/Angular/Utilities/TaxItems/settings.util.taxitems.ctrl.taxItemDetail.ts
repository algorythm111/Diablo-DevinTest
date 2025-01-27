(() => {

    interface IScope extends ng.IScope {
        taxItemDetailForm: ng.IFormController,
        newTaxRateForm: ng.IFormController,
        gridApi: uiGrid.IGridApi,
    }

    class SettingsUtilTaxItemDetailController {

        public countryOptions = [];
        public districtOptions = [];
        public stateOptions = [];

        public selectedTaxItemRates = [];
        public showBrokerJurisdiction = false;
        public taxItem = { taxItemRates: [], taxGroups: [] } as TaxItem;
        public newTaxItemRate = {} as TaxItemRate;

        public addTaxGroupTypeaheadModel: LookupValue;
        public taxGroupSelection = {};

        public actionList = [
            {
                displayName: "Save",
                action: () => this.persistTaxItem(false),
                safeForReadOnly: false,
                disabled: () => !this.utilitiesMainSvc.isInitialized.intialized,
            },
            {
                displayName: "Save & Exit",
                action: () => this.persistTaxItem(true),
                safeForReadOnly: false,
                disabled: () => !this.utilitiesMainSvc.isInitialized.intialized,
            },
            {
                displayName: "Exit Without Saving",
                action: () => this.exit(),
            },
            {
                displayName: "Delete Tax Item",
                action: () => this.deleteTaxItem(),
                safeForReadOnly: false,
                hide: () => this.isCreatingNew,
            }
        ] as uic.types.ICallbackAction[];

        /** Cache of tax groups for empty search term.*/
        private taxGroupsOptionsCache = [] as LookupValue[];

        private taxItemId: number;

        private taxItemOptions = {
            states: [] as LookupValue[],
            countries: [] as LookupValue[],
            districts: [] as LookupValue[],
        };

        private validationContext = {
            activeForm: "General", // which form are we looking at?
            persistTabErrors: false, // should the tabs stay an ugly red due to errors?
            taxItemDetailForm: true,
            newTaxRateForm: true,
            isValid: () => this.validationContext.taxItemDetailForm,
        };

        static readonly $inject = [
            "$confirm",
            "$localStorage",
            "$q",
            "$scope",
            "$state",
            "$stateParams",
            "taxItemsSvc",
            "uiAlertsService",
            "uiGridConstants",
            "utilitiesMainSvc",
            "validationService",
        ];

        constructor(
            private readonly $confirm: IConfirmFactory,
            private readonly $localStorage: LocalStorageService,
            private readonly $q: ng.IQService,
            private readonly $scope: IScope,
            private readonly $state,
            private readonly $stateParams: ng.ui.IStateParamsService,
            private readonly taxItemsSvc: TaxItemsSvc,
            private readonly uiAlertsService: uic.UiAlertsService,
            private readonly uiGridConstants: uiGrid.IUiGridConstants,
            private readonly utilitiesMainSvc,
            private readonly validationService: ValidationService,
        ) {
            this.taxItemId = this.$stateParams.id;
            this.showBrokerJurisdiction = !!this.$localStorage.userProfileLocal?.showBrokerJurisdiction;

            if (this.isCreatingNew) {
                this.taxItem.brokerJurisdictionDesc = "None";
                this.taxItem.taxTypeDesc = "None";
            }

            uiAlertsService.clearAlerts();
            this.utilitiesMainSvc.isInitialized.intialized = false;
            this.initData().finally(() => {
                this.utilitiesMainSvc.isInitialized.intialized = true;
            });

            // validation
            $scope.$watch(() => this.$scope.taxItemDetailForm.$valid, (value) => {
                if (angular.isDefined(value)) {
                    this.validationContext.taxItemDetailForm = value;
                }
            });

            $scope.$watch(() => this.$scope.newTaxRateForm.$valid, (value) => {
                if (angular.isDefined(value)) {
                    this.validationContext.newTaxRateForm = value;
                }
            });

            $scope.$on("manualValidation", (event, data) => {
                this.validationService.setFormDirty($scope.taxItemDetailForm);
            });

            $scope.$on("newRateFormValidation", (event, data) => {
                this.validationService.setFormDirty($scope.newTaxRateForm);
            });
        }

        public get isCreatingNew() {
            return Number(this.taxItemId) <= 0;
        }

        public get ficaMedicareDisabled() {
            return !this.taxItem.isFICAMedicare
                && this.taxItem.taxItemRates.some((rate) => rate.rateOrAmountCode === "Amount");
        }

        public get deleteSelectedTaxGroupDisplayed() {
            return Object.entries(this.taxGroupSelection).some(([id, isSelected]) => isSelected);
        }

        public updateDropdownsBasedOnSelection = () => {
            const currentCountry = this.taxItem.country;
            const currentState = this.taxItem.stateOrProvince;
            const possibleStates = [];
            const possibleDistricts = [];
            if (currentCountry) {
                this.taxItemOptions.states.forEach((state) => {
                    if (state.parentLookupValue && state.parentLookupValue.description === currentCountry) {
                        possibleStates.push(state);
                    }
                });
            }

            if (currentState) {
                possibleDistricts.push({ description: '', value: '--None--' });
                this.taxItemOptions.districts.forEach((district) => {
                    if (district.parentLookupValue && district.parentLookupValue.description === currentState) {
                        possibleDistricts.push(district);
                    }
                });
            }
            this.stateOptions = possibleStates;
            this.districtOptions = possibleDistricts;
        };

        taxItemRateGridOptions = {
            columnDefs: [
                {
                    field: 'effectiveDate',
                    displayName: 'Effective Date',
                    type: 'date',
                    enableColumnMenu: false,
                    cellFilter: 'companyDate',
                    filterCellFiltered: true,
                    cellClass: 'grid-align-center',
                    defaultSort: { direction: this.uiGridConstants.ASC },
                },
                {
                    field: 'rate',
                    displayName: 'Rate / Amount',
                    enableColumnMenu: false,
                },
                {
                    field: 'annualSalaryLimit',
                    displayName: 'Annual Salary Limit',
                    enableColumnMenu: false,
                    type: 'number',
                    cellClass: 'grid-align-number-right',
                    cellFilter: 'customCurrency',
                }
            ],
            data: this.taxItem.taxItemRates,

            selectionRowHeaderWidth: 80,
            rowHeight: 40,
            enableRowSelection: true,
            enableSelectAll: true,
            enableFiltering: true,
            onRegisterApi: (gridApi) => {
                this.$scope.gridApi = gridApi;
                gridApi.selection.on.rowSelectionChanged(this.$scope, () => {
                    this.selectedTaxItemRates = gridApi.selection.getSelectedRows();
                });
                gridApi.selection.on.rowSelectionChangedBatch(this.$scope, () => {
                    this.selectedTaxItemRates = gridApi.selection.getSelectedRows();
                });
            }
        } as uiGrid.IGridOptions;

        private initData = () => {
            const promises = [
                this.taxItemsSvc.getLookUpCategoryValues(1),
                this.taxItemsSvc.getLookUpCategoryValues(6),
                this.taxItemsSvc.getLookUpCategoryValues(22),
                this.cacheTaxGroupsForEmptySearchTerm(),
            ];

            if (!this.isCreatingNew) {
                promises.push(this.taxItemsSvc.getTaxItemDetails(this.taxItemId));
            }

            return this.$q.all(promises).then((results) => {
                this.taxItemOptions.states = _.sortBy(results[0].data.lookupValues, 'description');
                this.taxItemOptions.countries = _.sortBy(results[1].data.lookupValues, 'description');
                this.taxItemOptions.districts = _.sortBy(results[2].data.lookupValues, 'value');
                this.districtOptions = angular.copy(this.taxItemOptions.districts);
                this.stateOptions = angular.copy(this.taxItemOptions.states);
                this.countryOptions = angular.copy(this.taxItemOptions.countries);

                this.taxItem = results[4].data;
                this.taxItem.brokerJurisdictionDesc = this.GetBrokerJurisdiction(this.taxItem.brokerJurisdictionId);
                this.taxItem.taxTypeDesc = this.GetTaxType(this.taxItem.taxTypeId);
                this.taxItemRateGridOptions.data = this.taxItem.taxItemRates;

                this.updateDropdownsBasedOnSelection();
            });
        };

        public addTaxItemRate = () => {
            const isValid = this.validationContext.newTaxRateForm;
            if (isValid) {
                if (this.taxItem.taxItemRates.some((rate) => {
                    const date1 = new Date(rate.effectiveDate);
                    const date2 = new Date(this.newTaxItemRate.effectiveDate);
                    return date1.getTime() == date2.getTime();
                })) {
                    this.uiAlertsService.danger("Duplicate effective date is not allowed.");
                } else {
                    this.taxItem.taxItemRates.push(this.newTaxItemRate);
                    this.newTaxItemRate = {} as TaxItemRate;
                    this.$scope.newTaxRateForm.$setPristine();
                }
            } else {
                this.uiAlertsService.danger("There are fields missing required for save. See the field(s) indicated below.");
                this.$scope.$broadcast("newRateFormValidation", true);
            }
        };

        public deleteSelected = () => {
            this.$confirm({ text: 'Deleting the selected rates cannot be reversed. Continue?' }, { size: 'sm' }).then(() => {
                this.selectedTaxItemRates.forEach((rate) => {
                    this.taxItem.taxItemRates.forEach((existingRate, i) => {
                        if (rate.rate == existingRate.rate &&
                            rate.effectiveDate == existingRate.effectiveDate &&
                            rate.withholdingSalaryLimit == existingRate.withholdingSalaryLimit) {
                            this.taxItem.taxItemRates.splice(i, 1);
                            this.taxItemRateGridOptions.data = this.taxItem.taxItemRates;
                        }
                    });
                });
            });
        };

        private persistTaxItem = (exitAfterSaving: boolean) => {
            // add tax group if user forgot to click the add button
            if (this.taxItem.applyTo === "TaxGroup" && this.taxItem.taxGroups.length === 0 && this.addTaxGroupTypeaheadModel) {
                this.taxItem.taxGroups.push(this.addTaxGroupTypeaheadModel);
                this.addTaxGroupTypeaheadModel = void 0;
            }

            // validation form
            if (!this.validationContext.isValid()) {
                this.uiAlertsService.danger("There are fields missing required for save. See the field(s) indicated below.");
                this.$scope.$broadcast("manualValidation", true);
                return;
            }

            // normalize data before saving
            if (this.taxItem.applyTo === "TaxGroup") {
                // reset location fields if tax item is group-based
                this.taxItem.country = void 0;
                this.taxItem.stateOrProvince = void 0;
                this.taxItem.district = void 0;
                this.taxItem.city = void 0;
            } else {
                // clear tax groups if tax item is location-based
                this.taxItem.taxGroups.length = 0;
            }

            this.taxItem.brokerJurisdictionId = this.GetBrokerJurisdictionId(this.taxItem.brokerJurisdictionDesc);
            this.taxItem.taxTypeId = this.GetTaxTypeId(this.taxItem.taxTypeDesc);
            if (this.taxItem.district === '--None--') {
                this.taxItem.district = null;
            }

            this.uiAlertsService.clearAlerts();
            this.uiAlertsService.createSavingAlert();
            this.utilitiesMainSvc.isInitialized.intialized = false;
            const savePromise = this.isCreatingNew
                ? this.taxItemsSvc.createTaxItem(this.taxItem)
                : this.taxItemsSvc.updateTaxItem(this.taxItem);

            savePromise.then((result) => {
                if (!result.successful) this.$q.reject(result);

                this.uiAlertsService.clearAlerts();
                this.uiAlertsService.createSavedAlert();
                if (this.isCreatingNew) {
                    this.taxItemId = result.createdIds[0];
                }

                if (exitAfterSaving) {
                    this.$scope.taxItemDetailForm.$setPristine();
                    this.utilitiesMainSvc.isInitialized.intialized = true;
                    this.exit();
                } else {
                    this.initData().then(() => {
                        this.$scope.taxItemDetailForm.$setPristine();
                        this.$scope.newTaxRateForm.$setPristine();
                    }).finally(() => {
                        this.utilitiesMainSvc.isInitialized.intialized = true;
                    });
                }
            }).catch((err) => {
                this.utilitiesMainSvc.isInitialized.intialized = true;
                this.uiAlertsService.clearAlerts();
                this.uiAlertsService.createErrorAlert(err);
            });
        };

        private exit = () => {
            this.$state.go("TaxItems", {}, { reload: true });
        };

        private deleteTaxItem = () => {
            const confirmMessage = "Deleting the Tax Item cannot be reversed.\n* Deleting this tax item will delete this tax from\n   all existing taxable event transactions.\nContinue?";
            this.$confirm({ text: confirmMessage },
                {
                    size: 'sm', template: '<div class="modal-header"><h3 class="modal-title">{{data.title}}</h3></div>' +
                        '<div class="modal-body" style="white-space: pre-wrap;">{{data.text}}</div>' +
                        '<div class="modal-footer">' +
                        '<button class="btn btn-primary" ng-click="ok()">{{data.ok}}</button>' +
                        '<button class="btn btn-secondary" ng-click="cancel()">{{data.cancel}}</button>' +
                        '</div>'
                }).then(() => {
                    const deleteTaxItemPromise = this.taxItemsSvc.deleteTaxItem(this.taxItemId);
                    this.uiAlertsService.info("Deleting Tax Item...");
                    deleteTaxItemPromise.then((result) => {
                        if (result.successful) {
                            this.uiAlertsService.success("Tax Item Deleted.");
                            this.exit();
                        }
                    });

                    deleteTaxItemPromise.catch((resp) => {
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.createErrorAlert(resp);
                    });
                });
        };

        private GetBrokerJurisdiction = (brokerJurisdictionId: number) => {
            let brokerJurisdictionDesc = "";
            switch (brokerJurisdictionId) {
                case 0:
                    brokerJurisdictionDesc = "None";
                    break;

                case 10:
                    brokerJurisdictionDesc = "Local 3";
                    break;

                case 11:
                    brokerJurisdictionDesc = "Local 4";
                    break;

                default:
                    brokerJurisdictionDesc = "None";
                    break;
            }
            return brokerJurisdictionDesc;
        };

        private GetBrokerJurisdictionId = (brokerJurisdictionDesc: string) => {
            let brokerJurisdictionId: number | null = null;
            switch (brokerJurisdictionDesc) {
                case "None":
                    brokerJurisdictionId = 0;
                    break;

                case "Local 3":
                    brokerJurisdictionId = 10;
                    break;

                case "Local 4":
                    brokerJurisdictionId = 11;
                    break;

                default:
                    brokerJurisdictionId = null;
                    break;
            }
            return brokerJurisdictionId;
        };

        private GetTaxType = (taxTypeId: number) => {
            let taxTypeDesc = "";
            switch (taxTypeId) {
                case 0:
                    taxTypeDesc = "None";
                    break;

                case 6:
                    taxTypeDesc = "Federal";
                    break;

                case 7:
                    taxTypeDesc = "State";
                    break;

                case 8:
                    taxTypeDesc = "Local 1";
                    break;

                case 9:
                    taxTypeDesc = "Local 2";
                    break;

                case 10:
                    taxTypeDesc = "Local 3";
                    break;

                case 11:
                    taxTypeDesc = "Local 4";
                    break;

                case 12:
                    taxTypeDesc = "Local 5";
                    break;

                case 13:
                    taxTypeDesc = "Local 6";
                    break;

                case 14:
                    taxTypeDesc = "FICA Medicare";
                    break;

                default:
                    taxTypeDesc = "None";
                    break;
            }
            return taxTypeDesc;
        };

        private GetTaxTypeId = (taxTypeDesc: string) => {
            let taxTypeId: number | null = null;
            switch (taxTypeDesc) {
                case "None":
                    taxTypeId = 0;
                    break;

                case "Federal":
                    taxTypeId = 6;
                    break;

                case "State":
                    taxTypeId = 7;
                    break;

                case "Local 1":
                    taxTypeId = 8;
                    break;

                case "Local 2":
                    taxTypeId = 9;
                    break;

                case "Local 3":
                    taxTypeId = 10;
                    break;

                case "Local 4":
                    taxTypeId = 11;
                    break;

                case "Local 5":
                    taxTypeId = 12;
                    break;

                case "Local 6":
                    taxTypeId = 13;
                    break;

                case "FICA Medicare":
                    taxTypeId = 14;
                    break;

                default:
                    taxTypeId = null;
                    break;
            }
            return taxTypeId;
        };

        public showTaxGroups = () => {
            return this.taxGroupsOptionsCache?.length || this.taxItem.taxGroups?.length;
        };

        public getTaxGroups = (searchText: string) => {
            const promise = searchText
                ? this.getAvailableTaxGroups(searchText)
                : this.$q.resolve(this.taxGroupsOptionsCache);

            return promise.then(g => g.filter(x => !this.taxItem.taxGroups.some(a => a.id === x.id)).slice(0, 10));
        };

        public selectAllTaxGroups = (selected: boolean) => {
            for (let x of this.taxItem.taxGroups) {
                this.taxGroupSelection[x.id] = selected;
            }
        };

        public deleteSelectedTaxGroups = () => {
            const array = this.taxItem.taxGroups;
            for (let i = array.length - 1; i >= 0; i--) {
                const item = array[i]
                if (this.taxGroupSelection[item.id]) {
                    this.taxGroupSelection[item.id] = false;
                    array.splice(i, 1);

                    // add deleted item back to typeahead cache
                    this.taxGroupsOptionsCache.push(item);
                }
            }
        };

        public addTaxGroup = (taxGroup: LookupValue) => {
            if (taxGroup?.id && !this.taxItem.taxGroups.some(tg => tg.id === taxGroup.id)) {
                this.taxItem.taxGroups.push(taxGroup);
                this.$scope.taxItemDetailForm.$setDirty();
                this.cacheTaxGroupsForEmptySearchTerm();
                this.addTaxGroupTypeaheadModel = void 0;
            }
        };

        private cacheTaxGroupsForEmptySearchTerm = () => {
            return this.getAvailableTaxGroups().then(r => this.taxGroupsOptionsCache = r);
        };

        private getAvailableTaxGroups = (searchText?: string) => {
            const exclude = this.taxItem.taxGroups.map(x => x.id);
            return this.taxItemsSvc.getLookUpCategoryValues(38, searchText, 20, exclude).then(r => r.data.lookupValues);
        };
    }

    angular.module('settings.util').controller('settingsUtilTaxItemDetailController', SettingsUtilTaxItemDetailController);

})();