namespace admin.grants {
    class AdminGrantConfirmTransferController {
        public static $inject = [
            "transferService",
            "uiAlertsService"
        ];
        transferDetails: TransferDetails;
        toggleAllText: string;
        openTransferInfo: boolean;
        openTransferFrom: boolean;
        selectedGrants: Array<TransferorGrantsDetail>;
        transferType: string;
        txtCollapseAll: string = "Collapse All";
        txtExpandAll: string = "Expand All";
        constructor(
            private readonly transferService: TransferService,
            private readonly uiAlertsService: uic.UiAlertsService
        ) {
            this.init();
        }

        private init(): void {
            this.uiAlertsService.clearAlerts();
            this.toggleAllText = this.txtCollapseAll;
            this.openTransferInfo = this.openTransferFrom = true;
            this.selectedGrants = this.transferService.transferGrantDetails;
            this.selectedGrants.forEach(grant => {
                grant.isAccordianOpen = true;
                grant.vestingSchedules[0].vestingSegments.forEach(vestingSchedule => {
                    vestingSchedule.isAccordianOpen = true;
                });
            });
            this.transferDetails = {
                transferDate: null,
                transferReason: '',
                fullGrantTransfer: false,
                transferorDetails: null
            }
            this.transferDetails.transferDate = this.transferService.transferDetails.transferDate;
            this.transferDetails.transferReason = this.transferService.transferDetails.transferReason;
            this.transferType = this.transferService.transferDetails.fullGrantTransfer ? TransferType.FullGrantTransfer : TransferType.PartialGrantTransfer;
            this.transferDetails.transferorDetails = this.transferService.transferDetails.transferorDetails;

        }

        private toggleAll(): void {
            if (this.toggleAllText === this.txtCollapseAll) {
                this.openTransferInfo = this.openTransferFrom = false;
                this.selectedGrants.forEach(grant => {
                    grant.isAccordianOpen = false;
                    grant.vestingSchedules[0].vestingSegments.forEach(vestingSchedule => {
                        vestingSchedule.isAccordianOpen = false;
                    });
                });
                this.toggleAllText = this.txtExpandAll;
            } else {
                this.openTransferInfo = this.openTransferFrom = true;
                this.selectedGrants.forEach(grant => {
                    grant.isAccordianOpen = true;
                    grant.vestingSchedules[0].vestingSegments.forEach(vestingSchedule => {
                        vestingSchedule.isAccordianOpen = true;
                    });
                });;
                this.toggleAllText = this.txtCollapseAll;
            }
        }
    }

    (function () {
        angular.module('admin.grants')
            .controller('adminGrantConfirmTransferController', AdminGrantConfirmTransferController);
    })();
}