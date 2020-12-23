namespace admin.analytics {

    class adminAnalyticsWaterfallAnalysisController {
        runWaterfallAnalysisForm: IFormController;
        loading: boolean;
        pageName: string = 'Waterfall Analysis';
        spinnerStatus = { active: true };
        waterfallAnalysisOptions;
        volatilityRate;
        public selectedwaterfallAnalysis: WaterfallAnalysisReportParams;

        private readonly reportCode = 'Waterfall_Analysis';

        private get exitDateFilter(): ReportFilterDTO {
            return {
                filterCode: 'ExitDate',
                filterName: 'Exit Date',
                filterType: FilterType.Text,
                id: 0,
                isRange: false,
                reportFilterItems: [
                    { id: 'exitDate',value: this.selectedwaterfallAnalysis.exitDate }
                ]
            }
        }

        private get enterpriseValueFilter(): ReportFilterDTO {
            return {
                filterCode: 'EnterpriseValue',
                filterName: 'Enterprise Value',
                filterType: FilterType.DropDown,
                id: 0,
                isRange: true,
                reportFilterItems: [
                    { id: 'enterpriseValueFrom', value: this.selectedwaterfallAnalysis.enterpriseValueFrom },
                    { id: 'enterpriseValueTo', value: this.selectedwaterfallAnalysis.enterpriseValueTo },
                ]
            }
        }

        private get showGrossProceedsFilter(): ReportFilterDTO {
            return {
                filterCode: 'ShowGrossProceeds',
                filterName: 'Show Gross Proceeds',
                filterType: FilterType.Checkbox,
                id: 0,
                isRange: false,
                reportFilterItems: [
                    { id: 'showGrossProceeds', value: this.selectedwaterfallAnalysis.showGrossProceeds }
                ]
            }
        }

        private get securitiesFilter(): ReportFilterDTO {
            const securities = this.selectedwaterfallAnalysis.securities;
            const reportFilterItems = Array.isArray(securities) ? securities : [securities];
            return {
                filterCode: 'Securities',
                filterName: 'securities',
                filterType: FilterType.DropDown,
                id: 0,
                isRange: true,
                reportFilterItems: reportFilterItems.filter(x => Number(x.id) !== -1)
            }
        }

        private get participantsFilter(): ReportFilterDTO {
            const participants = this.selectedwaterfallAnalysis.participants;
            const reportFilterItems = Array.isArray(participants) ? participants : [participants];
            return {
                filterCode: 'Participants',
                filterName: 'participants',
                filterType: FilterType.DropDown,
                id: 0,
                isRange: true,
                reportFilterItems: reportFilterItems.filter(x => Number(x.id) !== -1)
            }
        }

        private get outcomeScenariosFilter(): ReportFilterDTO {
            const outcomeScenario = this.selectedwaterfallAnalysis.outcomeScenarios;
            const reportFilterItems = outcomeScenario ? [outcomeScenario] : [];
            return {
                filterCode: 'OutcomeScenarios',
                filterName: 'outcomeScenarios',
                filterType: FilterType.DropDown,
                id: 0,
                isRange: true,
                reportFilterItems
            }
        }

        private get reportTypeFilter(): ReportFilterDTO {
            return {
                filterCode: 'ReportType',
                filterName: 'reportType',
                filterType: FilterType.Text,
                id: 0,
                isRange: true,
                reportFilterItems: [
                    {id: this.selectedwaterfallAnalysis.reportType, value: true }
                ] 
            }
        }

        //#region Injection notation needed for proper minification
        public static readonly $inject = [
            "analyticsSvc",
            "analyticsGatewaySvc",
            "reportSvc",
            "$scope",
            "$state",
            "uiAlertsService",
            "validationService",
            "$q",
        ];

        constructor(
            public analyticsSvc: AdminAnalyticsService,
            private analyticsGatewaySvc: AnalyticsGatewayService,
            private reportService: ReportService,
            private $scope: ng.IScope,
            private $state: ng.ui.IStateService,
            private uiAlertsService: IUiAlertsService,
            private validationService: ValidationService,
            private $q: IQService,
        ) {
            this.reset();
            this.uiAlertsService.clearAlerts();
            this.getWaterfallAnalysisOptions();
            this.reportService.initializeData(this.reportCode);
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

        initializeSecuritiesAndParticipants() {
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
            this.reset();
        }

        runClick() {
            if (this.runWaterfallAnalysisForm.$invalid) {
                this.validationService.setFormDirty(this.runWaterfallAnalysisForm);
            }
            else {
                this.loading = true;
                this.reportService.reportFilterObj.filters = this.getReportFilters();
                const prom: IPromise<any> = this.reportService.runStandardReport();
                prom.finally(() => this.loading = false);
                prom.catch(e => {
                    console.error(e);
                    this.uiAlertsService.clearAndError(null, 'Error while initialize report');
                });
            }
        }

        private reset() {
            this.selectedwaterfallAnalysis = {
                exitDate: null,
                enterpriseValueFrom: null,
                enterpriseValueTo: null,
                showGrossProceeds: true,
                securities: null,
                participants: null,
                outcomeScenarios: null,
                reportType: "html",
            };
        }

        private getReportFilters(): ReportFilterDTO[] {
            
            const filters: ReportFilterDTO[] = [
                this.outcomeScenariosFilter,
                this.exitDateFilter,
                this.enterpriseValueFilter,
                this.reportTypeFilter,
                this.securitiesFilter,
                this.participantsFilter,
                this.showGrossProceedsFilter,
            ];
            return filters;
        }
    }

    (function () {
        angular.module('admin.analytics')
            .controller('adminAnalyticsWaterfallAnalysisController', adminAnalyticsWaterfallAnalysisController);
    })();
}
