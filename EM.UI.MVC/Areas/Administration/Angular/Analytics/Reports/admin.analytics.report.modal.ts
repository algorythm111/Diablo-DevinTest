namespace admin.analytics {

    class AdminAnalyticsReportModalController {

        errorMessage = "Seed Capital issuance(s) do not have a Conversion Price Per Share entered.";
        private isInvestorBuyInDisabled: boolean = false;        
        private outcomeScenarioNotSelected: boolean = false;

        public static readonly $inject = [
            'reportSvc',
            'reportGatewaySvc',
            '$scope',
            '$state',
            '$uibModal',
            '$log',
            '$localStorage',
            'uiAlertsService',
            '$q',
            '$uibModalInstance',
            'downloadFileSvc',
            'profileState',
            'validationService',

            'data'
        ];

        constructor(
            private reportService: ReportService,
            private reportGateway: ReportGatewayService,
            private $scope,
            private $state: ng.ui.IStateProvider,
            private $uibModal: ng.ui.bootstrap.IModalService,
            private $log: ng.ILogProvider,
            private $localStorage: LocalStorageService,
            private uiAlertsService: uic.UiAlertsService,
            private $q: ng.IQService,
            private $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
            private downloadFileSvc,
            private profileState,
            private validationService: ValidationService,

            public readonly data: IAnalyticsReportModal,
        ) {
            this.uiAlertsService.clearAlerts();
            if (this.reportService.reportCode !== this.data.reportCode) {
                this.reportService.initializeData(this.data.reportCode);
            }
        }

        public run() {
            var isValid = this.validateFields();
            if (!isValid) return;

            this.reportService.isInitialized.initialized = false;
            let self = this;
            this.setReportDefaults();
            this.reportService.runStandardReport(self.data.isInteractive).then((response) => {
                if (response.errors.indexOf('Cap Control Configuration Error') !== -1) {
                    this.uiAlertsService.clearAlerts();
                    var alert = {} as any;
                    alert.type = 'danger';
                    alert.message = 'Missing Rights information at the security and/or plan level. Please review settings under Settings > Securities or Settings > Plans and run the report again.';
                    this.uiAlertsService.addNewAlert(alert);
                    return;
                }

                if (response.headers !== undefined &&
                    response.headers['content-type'] === 'application/octet-stream') {
                    var headers = response.headers;
                    var fileName = headers['content-disposition'].split('=').splice(-1)[0];
                    var contentType = headers['content-type'];
                    self.downloadFileSvc.downloadFile(response.data, fileName, contentType);
                }
            }).finally(() => {
                self.reportService.isInitialized.initialized = true;
            });
            // this.$uibModalInstance.close();
        }

        setReportDefaults() {
            this.reportService.reportFilterObj.isSummary = false;

            if (this.data && this.data.filters && this.data.filters.length) {
                this.reportService.addFilters(this.data.filters);
            }
        }

        showFilter(filter: any) {
            return filter && this.data.filterCodes && this.data.filterCodes.some((filterCode) => filter.filterCode === filterCode);
        }

        cancel() {
            this.$uibModalInstance.dismiss();
        }

        private validateFields() {
            this.uiAlertsService.clearAlerts();
            var activeForm = this.$scope.launchReportForm;
            if (activeForm.$invalid) {
                var alert = {} as any;
                alert.type = 'danger';
                if (this.outcomeScenarioNotSelected) {                    
                    alert.message = 'Missing OUTCOME SCENARIO. Please select an OUTCOME SCENARIO and Run the report again.';
                }
                else {                    
                    alert.message = 'There are missing fields required for save. See the tabs and fields indicated below.';
                }
                this.uiAlertsService.addNewAlert(alert);
                this.validationService.setFormDirty(this.$scope.launchReportForm);
                return false;
            }
            return true;
        }

        getIconClass(type) {
            switch (type) {
                case 'warning':
                case 'danger':
                    return 'exclamation-triangle';
                case 'success':
                    return 'check';
                case 'info':
                    return 'spinner fa-spin';
            }
        }

        public isFieldRequired(filter: any): boolean {        
            if ((this.reportService.reportCode == "Personal_Outcome_Analysis") && (filter.filterCode === "OutcomeScenario")) {
                if (filter.selectedFilterItems.length == 0) {
                    var activeForm = this.$scope.launchReportForm;
                    this.outcomeScenarioNotSelected = true;
                    activeForm.$invalid = true;
                    return true;
                }                
            }
            return false;
        }

        dropDownSelectChange(filterName, selectedValue) {
            var isFieldValid = true;            
            // TODO - need to process an issuance (SAFE or Convertible Debt) where there is no Conversion Price Per Share
            if (filterName === "INCLUDE SEED CAPITAL ISSUANCES") {
                if (selectedValue.value === "SAFE" || selectedValue.value === "Convertible Debt") {
                    isFieldValid = true;
                }
                this.$scope.launchReportForm.$valid = isFieldValid;
                this.$scope.launchReportForm["INCLUDE SEED CAPITAL ISSUANCES"].$setValidity('custom-error', isFieldValid);
            }

            if (filterName === "Include Profit Interest Units") {
                if (selectedValue.value != "None") {
                    this.isInvestorBuyInDisabled = false;
                }
                else {
                    this.isInvestorBuyInDisabled = true;
                }
                
            }
        }

        public isInvestorBuyInFieldDisabled(filter: any): boolean {
            if (filter.filterCode === "ApplyInvestorBuyInValue") {
                if (this.isInvestorBuyInDisabled) {
                    filter.selectedFilterItems = "";
                }
                else if (filter.selectedFilterItems == undefined) {
                    filter.selectedFilterItems = "";
                }
                return this.isInvestorBuyInDisabled;
            }
            return false;
        }

        showDisabledSelector(filterCode: string) {
            return filterCode !== "IncProfitInterest" && filterCode !== "IncludeSeedCapitalIssuances";
        }
    }

    (function () {
        angular.module('admin.analytics')
            .controller('AdminAnalyticsReportModalController', AdminAnalyticsReportModalController);

    })();

}
