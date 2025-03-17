namespace settings.bulkAccountingUpdate {
    class ForfeitureRateOverrideUpdateController {

        public static readonly $inject = [
            "bulkAccountingService",
            "$sessionStorage",
            "$uibModalInstance",
            "rowData",
            "action"
        ];
        public selectedRowData: any[];// This will hold the selected grant data
        private readonly pageName: string = '';
        public newForfeitureRateOverride = this.getNewForfeitureRateOverride(); // This will hold the form data
        public isLoading: boolean = false;
        constructor(
            private readonly bulkAccountingService: BulkAccountingService,
            private readonly $sessionStorage: ngStorage.StorageService,
            private readonly $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
            private readonly rowData: any[],
            private readonly action: string
        ) {
            this.selectedRowData = rowData;
            if (action === "New") {
                this.pageName = "Forfeiture Rate Overrides (New)";
            }
            else {
                this.pageName = "Forfeiture Rate Overrides (Update)";
            }
            
        }

        public validatMetricKeyPress(event) {
            // Allow backspace (8), null (0), and enter (13) characters
            if (event.charCode === 8 || event.charCode === 0 || event.charCode === 13) {
                return true;
            }
            // Allow numeric characters (0-9)
            if (event.charCode >= 48 && event.charCode <= 57) {
                return true;
            }
            // Prevent any other keypress
            event.preventDefault();
        }

        private getNewForfeitureRateOverride() {
            return {
                asOfDate: null as Date,
                forFeiturePercentage: null as Number,
                vestingDate: null as Date,
                metricNumber: null as Number
            };
        }

        cancel = () => {
            this.$uibModalInstance.dismiss('cancel');
        }

        saveAndClose = () => {
            if (this.action == "New") {
                this.processNewForfeitureRateOverrideSave();
            }
            else {
               // this.processUpdateForfeitureRateOverrideSave();
            }
        }

        processNewForfeitureRateOverrideSave = () => {
            this.isLoading = true;
            let forfeitureRateOverrides = [];
            for (let data of this.selectedRowData) {
                let forfeitureRateOverride = {
                    optionId: data.optionId,
                    awardId: data.awardId,
                    asOfDate: this.newForfeitureRateOverride.asOfDate,
                    forFeiturePercentage: this.newForfeitureRateOverride.forFeiturePercentage,
                    vestingDate: this.newForfeitureRateOverride.vestingDate,
                    unamortizedEmetricNumberxpense: this.newForfeitureRateOverride.metricNumber
                };
                forfeitureRateOverrides.push(forfeitureRateOverride);
            }

            this.createForfeitureRateOverrides(forfeitureRateOverrides);
            
        }

        createForfeitureRateOverrides = (forfeitureRateOverrides) => {
            console.log("Service call");
            /*
            this.bulkAccountingService.createForfeitureRateOverrides(forfeitureRateOverrides).then(res => {
                if (res.successful) {
                    this.newForfeitureRateOverride = this.getNewForfeitureRateOverride();
                    this.$uibModalInstance.close('saved');
                }
            }).catch((ex) => {
                this.$uibModalInstance.close((ex.data.errors.filter((item, index) => ex.data.errors.indexOf(item) === index)).join('|'));
            }).finally(() => {
                this.isLoading = false;
            });
            */
        }
    }

    angular.module("settings.bulkAccountingUpdate")
        .controller("forfeitureRateOverrideUpdateController", ForfeitureRateOverrideUpdateController);
}