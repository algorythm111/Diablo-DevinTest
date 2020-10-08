namespace admin.analytics {
    class adminAnalyticsWaterfallAnalysisController {
        isLoaded: boolean = true;
        pageName: string = 'Waterfall Analysis';
        spinnerStatus = { active: true };
        waterfallAnalysisOptions;
        volatilityRate;
        selectedwaterfallAnalysis = {
            exitDate: null,
            enterpriceValueFrom: null,
            enterpriceValueTo: null,
            showGrossProceeds: true,
            securities: null,
            participants: null,
            outcomeScenario: null
        };
        constructor(
            private analyticsSvc,
            private analyticsGatewaySvc,
            private $scope,
            private $location,
            private $uibModal,
            private $log,
            private $localStorage,
            private uiAlertsService,
            private $q
        ) {
            uiAlertsService.clearAlerts();
            this.getWaterfallAnalysisOptions();
        }
        async getWaterfallAnalysisOptions() {
            this.analyticsSvc.isInitialized.initialized = false;
            const value = await this.analyticsSvc.getWaterfallAnalysisOptions()
            this.waterfallAnalysisOptions = this.massageOptionsData(value.data);
            this.initializeSecuritiesAndParticipants();
            this.selectedwaterfallAnalysis.securities = this.waterfallAnalysisOptions.securities[0];
            this.selectedwaterfallAnalysis.participants = this.waterfallAnalysisOptions.participants[0];
            this.analyticsSvc.isInitialized.initialized = true;
        }
        massageOptionsData(data) {
            Object.keys(data).forEach(function (typeOfOption) {
                var optionsArr = data[typeOfOption];
                var optionValues = [];
                optionsArr.forEach(function (option) {
                    var key = Object.keys(option)[0];
                    var value = option[key];
                    optionValues.push({
                        id: key,
                        value: value
                    });
                });
                data[typeOfOption] = optionValues;
            });
            return data;
        }
        initializeSecuritiesAndParticipants = function () {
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
            if (this.selectedwaterfallAnalysis.outcomeScenario) {
                this.selectedwaterfallAnalysis.exitDate = null;
                this.selectedwaterfallAnalysis.enterpriceValueFrom = null;
                this.selectedwaterfallAnalysis.enterpriceValueTo = null;
            }
        }
        cancelClick() {
            this.selectedwaterfallAnalysis = {
                exitDate: null,
                enterpriceValueFrom: null,
                enterpriceValueTo: null,
                showGrossProceeds: true,
                securities: null,
                participants: null,
                outcomeScenario: null
            };
        }
        runClick() {
            // TODO
        }
    }
    (function () {
        angular.module('admin.analytics')
            .controller('adminAnalyticsWaterfallAnalysisController', adminAnalyticsWaterfallAnalysisController);
        //Injection notation needed for proper minification
        adminAnalyticsWaterfallAnalysisController.$inject = [
            'analyticsSvc',
            'analyticsGatewaySvc',
            '$scope',
            '$location',
            '$uibModal',
            '$log',
            '$localStorage',
            'uiAlertsService',
            '$q'
        ];
    })();
}
