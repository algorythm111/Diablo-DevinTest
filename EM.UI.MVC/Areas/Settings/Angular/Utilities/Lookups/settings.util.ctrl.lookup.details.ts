(() => {
    class SettingsLookupDetailsController {
        lookupValueId = this.$stateParams.id;
        lookupCategoryId = this.$stateParams.lookupCategoryId;
        disableLookupValue = false;
        isLoading = false;

        actionList = [
            {
                displayName: "Save",
                action: () => this.saveLookup(),
                safeForReadOnly: false,
                disabled: () => this.isLoading || (this.lookupService.lookupDetail.categorySelection === 21
                    && !this.lookupService.lookupDetail.lookupValueId),
            },
            {
                displayName: "Save & Exit",
                action: () => this.saveLookupAndExit(),
                safeForReadOnly: false,
                disabled: () => this.isLoading || (this.lookupService.lookupDetail.categorySelection === 21
                    && !this.lookupService.lookupDetail.lookupValueId),
            },
            {
                displayName: "Exit without Saving",
                action: () => this.exit()
            },
            {
                displayName: "Delete Lookup",
                action: () => this.deleteLookup(),
                safeForReadOnly: false,
                disabled: () => this.isLoading || !this.lookupService.lookupDetail?.lookupValueId,
            }
        ] as uic.types.ICallbackAction[];

        //Injection notation needed for proper minification
        static readonly $inject = [
            "$stateParams",
            "lookupSvc",
            "uiAlertsService",
            "$state",
            "$scope",
            "validationService",
            "$confirm"
        ];

        constructor(
            private readonly $stateParams: ng.ui.IStateParamsService,
            private readonly lookupService: LookupSvc,
            private readonly uiAlertsService: uic.UiAlertsService,
            private readonly $state: ng.ui.IStateService,
            private readonly $scope,
            private readonly valSvc: ValidationService,
            private readonly $confirm: IConfirmFactory,
        ) {
            this.uiAlertsService.clearAlerts();
            if (this.lookupValueId === "") this.lookupValueId = 0;

            this.isLoading = true;
            this.lookupService.initializeData(this.lookupValueId, this.lookupCategoryId).finally(() => this.isLoading = false);

            //add watch for validation
            $scope.$watch('lookupDetailForm.$valid', (value) => {
                if (!angular.isUndefined(value)) {
                    this.lookupService.validationContext.lookupDetailForm = value;
                }
            });

            ////broadcast
            $scope.$on("manualValidation", () => {
                this.valSvc.setFormDirty($scope.lookupDetailForm);
            });

            $scope.$watch(() => this.lookupService.lookupDetail.categorySelection, () => {
                if ((this.lookupService.lookupDetail.categorySelection === 1 || this.lookupService.lookupDetail.categorySelection === 6 || this.lookupService.lookupDetail.categorySelection === 16) &&
                    this.lookupService.lookupDetail.lookupValueId) {
                    this.disableLookupValue = true;
                }
            });
        }

        saveLookup = () => {
            this.uiAlertsService.clearAlerts();
            this.uiAlertsService.createSavingAlert();
            if (this.lookupValueId === 0) {
                this.persistLookup(false, true);
            } else {
                this.persistLookup(false, false);
            }
        };

        saveLookupAndExit = () => {
            this.uiAlertsService.clearAlerts();
            this.uiAlertsService.createSavingAlert();
            this.persistLookup(true, true);
        };

        addAll = () => {
            this.$confirm({
                text: 'Saving all records in drop down. Depending on the number of lookups it may take a long time to save. Continue?'
            }, { size: 'sm' }).then(() => {
                this.isLoading = true;

                this.uiAlertsService.clearAlerts();
                this.uiAlertsService.createSavingAlert();

                this.lookupService.lookupDetail.id = this.lookupService.lookupDetail.categorySelection;
                const promise = this.lookupService.saveAllLookupChanges(this.lookupService.lookupDetail);

                promise.then((result) => {
                    this.lookupService.lookupDetail = {};
                    this.$state.go("LookupTables", null, { reload: true });
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createSavedAlert();
                });
                promise.catch((err) => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(err);
                });
                promise.finally(() => {
                    this.isLoading = false;
                });
            });
        };

        persistLookup = (shouldExit, isNew) => {
            const isValid = this.lookupService.validationContext.isValid();
            //variable to store alerts
            if (isValid) {
                this.lookupService.lookupDetail.id = this.lookupService.lookupDetail.categorySelection;

                if (this.lookupService.lookupDetail.categorySelection === 21) {
                    //if ($scope.categorySelection === 21) {
                    this.lookupService.lookupDetail
                        .description = this.lookupService.lookupDetail.countryCurrency.symbol +
                        '|' +
                        this.lookupService.lookupDetail.countryCurrency.abbreviation +
                        '|' +
                        this.lookupService.lookupDetail.countryCurrency.name;
                }

                this.isLoading = true;
                const promise = this.lookupService.saveLookupChanges(this.lookupService.lookupDetail);
                promise.then((resp) => {

                    if (shouldExit) {
                        this.lookupService.lookupDetail = {};
                        this.$state.go("LookupTables", null, { reload: true });
                    }
                    if (isNew) {
                        const category = this.lookupService.lookupDetail.categorySelection;
                        this.lookupService.lookupDetail = {};
                        this.lookupService.lookupDetail.categorySelection = category;
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.createSavedAlert();
                        this.$scope.lookupDetailForm.$setPristine();
                    } else {
                        this.lookupService.lookupDetail.lookupValueId = resp.createdIds[0];
                        this.lookupService.lookupValueId = resp.createdIds[0];
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.createSavedAlert();
                    }
                });
                promise.catch((err) => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(err);
                });
                promise.finally(() => {
                    this.isLoading = false;
                });
            } else {
                this.uiAlertsService.danger("There are a missing fields or fields that should be entered in a correct format before saving.");
                this.$scope.$broadcast("manualValidation", true);
            }
        };

        exit = () => {
            this.$state.go("LookupTables", null, { reload: true });
        };

        deleteLookup = () => {
            this.uiAlertsService.clearAlerts();
            this.$confirm({
                text: 'Deleting this lookup cannot be reversed. Continue?'
            }, { size: 'sm' }).then(() => {
                this.uiAlertsService.info('Deleting\u2026'); // Unicode Character 'HORIZONTAL ELLIPSIS' (U+2026)
                this.isLoading = true;
                const catId = this.lookupService.lookupDetail.categorySelection as number;
                const lookupValueId = this.lookupService.lookupDetail.lookupValueId as number;
                this.lookupService.deleteLookupValues(catId, [lookupValueId]).then(() => {
                    this.lookupService.lookupDetail = {};
                    this.$state.go("LookupTables", null, { reload: true });
                    this.uiAlertsService.success('Lookup entry deleted successfully.');
                }).catch((err) => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(err);
                }).finally(() => {
                    this.isLoading = false;
                });
            });
        };

        onChangeOfCategory = () => {
            this.lookupService.lookupDetail.value = "";
            this.lookupService.lookupDetail.description = "";
            this.lookupService.lookupDetail.parentLookupValueId = "";
            this.lookupService.lookupDetail.parentLookupValue = "";
            if (!this.lookupService.lookupDetail.lookupValueId) {
                this.lookupService.lookupDetail.countrySelection = undefined;
                this.lookupService.lookupDetail.countryCurrenySelection = undefined;
                this.lookupService.lookupDetail.stateSelection = undefined;
                this.lookupService.lookupDetail.stateCountrySelection = undefined;
                this.lookupService.lookupDetail.districtSelection = undefined;
                this.lookupService.lookupDetail.stockExchanges = undefined;
            }
        };

        getCountryLookupValue = () => {
            this.lookupService.lookupDetail.value = this.lookupService.lookupDetail.countrySelection.id.toUpperCase();
            this.lookupService.lookupDetail.description = this.lookupService.lookupDetail.countrySelection.value;
        };

        getCountryLoogetCountryCurrencyLookupValuekupValue = () => {
            this.lookupService.lookupDetail.value = this.lookupService.lookupDetail.countryCurrenySelection.id.toUpperCase();
        };

        getStateCountryLookupValue = () => {

            this.lookupService.lookupDetail.value = "";
            this.lookupService.lookupDetail.description = "";

            this.lookupService.lookupDetail.stateSelection = undefined;

            this.lookupService.lookupDetail.parentLookupValueId = this.lookupService.lookupDetail.stateCountrySelection.id;
            this.lookupService.lookupDetail.parentLookupValue = this.lookupService.lookupDetail.stateCountrySelection.value;
        };

        getStateLookupValue = () => {
            this.lookupService.lookupDetail.value = this.lookupService.lookupDetail.stateSelection.id.toUpperCase();
            this.lookupService.lookupDetail.description = this.lookupService.lookupDetail.stateSelection.value;
        };

        getDistrictStateCountryValue = () => {
            this.lookupService.lookupDetail.parentLookupValueId = this.lookupService.lookupDetail.districtSelection.id;
            this.lookupService.lookupDetail.parentLookupValue = this.lookupService.lookupDetail.districtSelection.value;
        };

        getStockExchangeValue = () => {
            this.lookupService.lookupDetail.value = this.lookupService.lookupDetail.stockExchangeSelection.id.toUpperCase();
            this.lookupService.lookupDetail.description = this.lookupService.lookupDetail.stockExchangeSelection.value;
        };

    }

    angular.module("settings.util").controller("settingsLookupDetailsController", SettingsLookupDetailsController);

})();
