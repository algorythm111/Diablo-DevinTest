namespace admin.analytics {

    class adminAnalyticsWaterfallAnalysisController {
        runWaterfallAnalysisForm: IFormController;
        isLoaded: boolean = true;
        pageName: string = 'Waterfall Analysis';
        spinnerStatus = { active: true };
        waterfallAnalysisOptions;
        volatilityRate;
        selectedwaterfallAnalysis = {
            exitDate: null,
            enterpriseValueFrom: null,
            enterpriseValueTo: null,
            showGrossProceeds: true,
            securities: null,
            participants: null,
            outcomeScenarios: null
        };

        //#region Injection notation needed for proper minification
        public static readonly $inject = [
            "analyticsSvc",
            "analyticsGatewaySvc",
            "$scope",
            "$state",
            "$uibModal",
            "$localStorage",
            "uiAlertsService",
            "uiGridConstants",
            "uiGridValidateService",
            "validationService",
            "$q"
        ];
        //#endregion

        constructor(
            public analyticsSvc: AdminAnalyticsService,
            private analyticsGatewaySvc: AnalyticsGatewayService,
            private $scope: ng.IScope,
            private $state: ng.ui.IStateService,
            private $uibModal: ng.ui.bootstrap.IModalService,
            private $localStorage: LocalStorageService,
            private uiAlertsService: IUiAlertsService,
            private uiGridConstants: uiGrid.IUiGridConstants,
            private uiGridValidateService,
            private validationService: ValidationService,
            private $q: IQService
        ) {
            uiAlertsService.clearAlerts();
            this.getWaterfallAnalysisOptions();
        }

        getWaterfallAnalysisOptions() {
            this.analyticsSvc.isInitialized.initialized = false;
            const dataPromise = this.analyticsSvc.getWaterfallAnalysisOptions();
            dataPromise.then(result => {
                this.waterfallAnalysisOptions = this.massageOptionsData(result.data);
                this.initializeSecuritiesAndParticipants();
                this.selectedwaterfallAnalysis.securities = this.waterfallAnalysisOptions.securities[0];
                this.selectedwaterfallAnalysis.participants = this.waterfallAnalysisOptions.participants[0];
                this.analyticsSvc.isInitialized.initialized = true;
            });
            dataPromise.catch((e: Error) => {
                this.uiAlertsService.createErrorAlert(e.message);
            });
            dataPromise.finally(() => {
                this.spinnerStatus.active = false;
            });
        }

        massageOptionsData(data) {
            Object.keys(data).forEach((typeOfOption) => {
                var optionsArr = data[typeOfOption];
                var optionValues = [];
                optionsArr.forEach((option) => {
                    var key = option.key;
                    var value = option.value;
                    optionValues.push({
                        id: key,
                        value: value
                    });
                });
                data[typeOfOption] = optionValues;
            });
            return data;
        }

        initializeSecuritiesAndParticipants () {
            this.waterfallAnalysisOptions.securities.unshift({ id: "-1", value: "-- All --" });
            this.waterfallAnalysisOptions.securities[0].isSelected = true;
            this.waterfallAnalysisOptions.participants.unshift({ id: "-2", value: "-- All --" });
            this.waterfallAnalysisOptions.participants.unshift({ id: "-1", value: "-- None --" });
            this.waterfallAnalysisOptions.participants[0].isSelected = true;
            this.waterfallAnalysisOptions.participants[1].isSelected = true;
        }

        showgrossProceedsClick() {
            this.selectedwaterfallAnalysis.showGrossProceeds = !this.selectedwaterfallAnalysis.showGrossProceeds;
        }

        outcomeScenarioChanged() {
            if (this.selectedwaterfallAnalysis.outcomeScenarios) {
                this.selectedwaterfallAnalysis.exitDate = null;
                this.selectedwaterfallAnalysis.enterpriseValueFrom = null;
                this.selectedwaterfallAnalysis.enterpriseValueTo = null;
            }
        }

        cancelClick() {
            this.selectedwaterfallAnalysis = {
                exitDate: null,
                enterpriseValueFrom: null,
                enterpriseValueTo: null,
                showGrossProceeds: true,
                securities: null,
                participants: null,
                outcomeScenarios: null
            };
        }

        runClick() {
            if (this.runWaterfallAnalysisForm.$invalid) {
                this.validationService.setFormDirty(this.runWaterfallAnalysisForm);
            }
            else {
                // TODO
            }
        }
    }

    (function () {
        angular.module('admin.analytics')
            .controller('adminAnalyticsWaterfallAnalysisController', adminAnalyticsWaterfallAnalysisController);
    })();
}
