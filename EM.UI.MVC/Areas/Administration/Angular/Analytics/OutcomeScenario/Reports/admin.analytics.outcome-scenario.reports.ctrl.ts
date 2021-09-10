namespace admin.analytics {

    class AdminAnalyticsOutcomeScenarioReportsController implements ng.IController {

        public isLoaded: boolean = true;
        public pageName: string = 'Outcome Scenarios';
        public spinnerStatus = { active: true };
        public roleId = this.profileState.storage.roleId;

        public reportList = [
            {
                reportCode: 'Outcome_Scenarios',
                action: () => this.modalOutcomeScenarios()
            },
            {
                reportCode: 'Break_Point_Analyzer',
                action: () => this.breakPointAnalyzer()
            },
            {
                reportCode: 'SEC_TERMS_CONDTS',
                action: () => this.modalTermsConditions()
            },
            {
                reportCode: 'PIU_EXIT_TABLE_SUMMARY',
                action: () => this.modalPIUExitTableSummary()
            },
            {
                reportCode: 'PIU_EXIT_TABLE_DETAIL',
                action: () => this.modalPIUExitTableDetail()
            },
            {
                reportCode: 'Personal_Outcome_Analysis',
                action: () => this.modalPersonalOutcomeAnalysis()
            },
            {
                reportCode: 'CAP_TAB_FUL_DTL',
                action: () => this.modalFullyDiluted()
            },
        ];

        public columnDefs: uiGrid.IColumnDef[];

        public dataSourcePromise = this.reportGatewaySvc.getAllAvailableReportsForCapAnalytics();

        public static readonly $inject = [
            'reportSvc',
            'reportGatewaySvc',
            'uiGridConstants',
            '$uibModal',
            'uiAlertsService',
            'roleEnum',
            'profileState'
        ];

        constructor(
            private reportService: ReportService,
            private reportGatewaySvc: ReportGatewayService,
            private uiGridConstants: uiGrid.IUiGridConstants,
            private $uibModal: ng.ui.bootstrap.IModalService,
            private uiAlertsService,
            private roleEnum,
            private profileState
        ) {
            this.initColumnDefs();
            uiAlertsService.clearAlerts();
        }

        public modalOutcomeScenarios() {
            this.openExecuteOutcomeScenarioModal({
                data: () => ({
                    title: 'Execute Outcome Scenario',
                    reportCode: 'Outcome_Scenarios',
                    filterCodes: ['ReportType'],
                    isInteractive: false
                })
            });
        }

        public breakPointAnalyzer() {
            this.openReportModal({
                data: () => ({
                    title: 'Break Point Analyzer',
                    reportCode: 'Break_Point_Analyzer',
                    filterCodes: ['ReportDateRange', 'ReportType', 'IncProfitInterest', 'ApplyInvestorBuyInValue'],
                    isInteractive: false
                })
            });
        }

        public modalTermsConditions() {
            var uibModalInstance = this.openReportModal({
                data: () => ({
                    title: 'Terms & Conditions',
                    reportCode: 'SEC_TERMS_CONDTS',
                    filterCodes: ['ReportType'],
                    isInteractive: false
                })
            });
        }

        public modalPIUExitTableSummary() {
            this.openReportModal({
                data: () => ({
                    title: 'PIU Exit Table-Summary',
                    reportCode: 'PIU_EXIT_TABLE_SUMMARY',
                    filterCodes: ['ReportDateRange', 'IncProfitInterest', 'IncludeSeedCapitalIssuances', 'ReportType'],
                    isInteractive: false
                })
            });
        }

        public modalPIUExitTableDetail() {
            this.openReportModal({
                data: () => ({
                    title: 'PIU Exit Table-Detail',
                    reportCode: 'PIU_EXIT_TABLE_DETAIL',
                    filterCodes: ['ReportDateRange', 'IncProfitInterest', 'IncludeSeedCapitalIssuances', 'ReportType'],
                    isInteractive: false
                })
            });
        }

        public modalPersonalOutcomeAnalysis() {
            var uibModalInstance = this.openReportModal({
                data: () => ({
                    title: 'Personal Outcome Analysis',
                    reportCode: 'Personal_Outcome_Analysis',
                    filterCodes: ['OutcomeScenario', 'Participants', 'IncProfitInterest', 'ShowOwnershipWithZeroProceeds', 'ReportType'],
                    isInteractive: false
                })
            });
        }

        public modalFullyDiluted() {
            var uibModalInstance = this.openReportModal({
                data: () => ({
                    title: 'Fully Diluted Capitalization Table - Detail',
                    reportCode: 'CAP_TAB_FUL_DTL',
                    filterCodes: ['ReportDateRange', 'ReportType'],
                    isInteractive: false
                })
            });
        }

        // things to pass into the directive local scope
        public gridScopeObjects = {
            detailClick: (item) => this.onClickFunc(item.entity.reportCode),
            favoriteClick: (item) => this.onFavoriteClick(item),
            showQuickLook: (item) => this.onQuickLookClick(item)
        }

        exitClick() {
            window.location.href = '/em/Administration/Analytics/Index#/OutcomeScenarios';
        }

        private onClickFunc(reportCode: string) {
            let selectedReport = this.reportList.find(item => item.reportCode == reportCode);
            if (selectedReport) {
                selectedReport.action();
            }
        }

        private onFavoriteClick(item) {
            item.isFavorite = !item.isFavorite;
            var promise = this.reportGatewaySvc.updateFavorite(item);
        }

        private onQuickLookClick(item) {
            var cshid = this.reportService.getCSHID(item.reportCode);
            if (this.roleId !== this.roleEnum.ESPP_Plan_Admin && this.roleId !== this.roleEnum.ESPP_ACCOUNTING_ADMIN) {
                MadCap.OpenHelp(cshid, null, null, null, "../help");
            } else {
                MadCap.OpenHelp(cshid, null, null, null, "../help_espp");
            }
        }

        private openReportModal(resolve: any) {
            return this.$uibModal.open({
                templateUrl: '/em/Areas/Administration/Angular/Analytics/Reports/admin.analytics.report.modal.tmpl.html',
                controller: 'AdminAnalyticsReportModalController',
                controllerAs: 'ctrl',
                backdrop: 'static',
                keyboard: false,
                size: 'sm',
                resolve: { ...resolve }
            })
        }

        private openExecuteOutcomeScenarioModal(resolve: any) {
            return this.$uibModal.open({
                templateUrl: '/em/Areas/Administration/Angular/Analytics/OutcomeScenario/ExecuteOutcomeScenario/admin.analytics.tmpl.execute-outcome-scenario.html',
                controller: 'AdminAnalyticsExecuteOutcomeScenarioModalController',
                controllerAs: 'ctrl',
                backdrop: 'static',
                keyboard: false,
                size: 'sm',
                resolve: { ...resolve }
            })
        }

        private initColumnDefs() {
            const colDefs: uic.types.IListPageColumnDefinition[] = [
                {
                    field: "title",
                    displayName: "REPORT TITLE",
                    visible: true,
                    minWidth: 400,
                    cellTemplate:
                        "<div ng-click=\"grid.appScope.detailClick(row, $event)\" class='report-title-ellipsis report-text-down-5'>{{row.entity.title}}</div>"
                },
                {
                    field: "isFavorite",
                    displayName: "FAVORITE",
                    width: 100,
                    visible: true,
                    cellFilter: "friendlyBoolFilter",
                    filterCellFiltered: true,
                    filter: {
                        term: "1",
                        type: this.uiGridConstants.filter.SELECT,
                        selectOptions: [{ value: "Yes", label: "Yes" }, { value: "No", label: "No" }]
                    },
                    cellTemplate:
                        "<div class='text-center'><i ng-class='{\"fa fa-star fa-2x fa-icon-favorite\": row.entity.isFavorite, \"fa fa-star-o fa-2x report-icon-not-favorite\": !row.entity.isFavorite }' aria-hidden='true' ng-click='grid.appScope.favoriteClick(row.entity)'></i></div>"
                },
                {
                    field: "reportCode",
                    displayName: "QUICK LOOK",
                    visible: true,
                    filteringDisabled: true,
                    width: 108,
                    cellTemplate:
                        "<div class='text-center'><i ng-class='{\"fa fa-eye fa-2x report-icon-not-favorite\": true }' aria-hidden='true' ng-click='grid.appScope.showQuickLook(row.entity)'><a href='#' onclick='grid.appScope.showQuickLook(row.entity)'></a></i></div>"
                },
                {
                    field: "reportCode",
                    displayName: "REPORT CODE",
                    visible: true,
                    minWidth: 200,
                    maxWidth: 350,
                    cellTemplate:
                        "<div ng-click=\"grid.appScope.detailClick(row, $event)\" class='report-text-down-5'>{{row.entity.reportCode}}</div>"
                }
            ];

            this.columnDefs = colDefs;
        }
    }

    (function () {
        angular.module('admin.analytics')
            .controller('adminAnalyticsOutcomeScenarioReportsController', AdminAnalyticsOutcomeScenarioReportsController);
    })();

}
