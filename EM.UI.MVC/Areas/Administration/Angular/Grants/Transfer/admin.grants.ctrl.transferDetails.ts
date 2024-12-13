namespace admin.grants {
    class AdminGrantTransferDetailsController {
        static readonly $inject = [
            "transferService", "$sessionStorage", '$scope'
        ];
        toggleAllText: string;
        openTransferInfo: boolean;
        openTransferFrom: boolean;
        transferorDetails: TransferorDetails;
        grantDetailsTitle: string;
        grantType: string;
        selectedGrants: Array<TransferorGrantsDetail>;
        transferDetails: TransferDetails;

        constructor(
            private readonly transferService: TransferService,
            private readonly $sessionStorage: Storage,
            private $scope
        ) {
            this.init();
        }

        private init(): void {
            this.toggleAllText = "Collapse All";
            this.openTransferInfo = this.openTransferFrom = true;
            this.transferorDetails = this.$sessionStorage["transferor_details"];
            this.grantDetailsTitle = "Grant Details";
            this.grantType = "ISO";
            this.transferService.initializeTransferAccordians();
            this.transferService.selectedGrants.forEach(g => {
                g.isAccordianOpen = true;
            });
            this.transferService.transferDetails.transferorDetails = this.transferorDetails;
            this.transferService.transferGrantDetails = this.transferService.selectedGrants;
        }

        private toggleAll(): void {
            if (this.toggleAllText === "Collapse All") {
                this.openTransferInfo = this.openTransferFrom = false;
                this.transferService.selectedGrants.forEach(g => {
                    g.isAccordianOpen = false;
                    g.vestingSchedules[0].vestingSegments.forEach(vestingSchedule => {
                        vestingSchedule.isAccordianOpen = false;
                    });
                });
                this.toggleAllText = "Expand All";
            } else {
                this.openTransferInfo = this.openTransferFrom = true;
                this.transferService.selectedGrants.forEach(g => {
                    g.isAccordianOpen = true;
                    g.vestingSchedules[0].vestingSegments.forEach(vestingSchedule => {
                        vestingSchedule.isAccordianOpen = true;
                    });
                });
                this.toggleAllText = "Collapse All";
            }
        }

        private calculateSharesTransfered(grant, vestingSegment): void {
            let total = 0;
            vestingSegment.transferees.forEach(vs => {
                total += Number(vs.sharesToTransfer);
            });
            if ((this.transferService.transferDetails.fullGrantTransfer && total == vestingSegment.shares) || (!this.transferService.transferDetails.fullGrantTransfer && total <= vestingSegment.shares)) {
                for (let index = 0; index < vestingSegment.transferees.length; index++) {
                    const transferShares = this.$scope.transferDetailsForm['ppt_sharesToTransfer_' + grant.grantNumber + '_' + vestingSegment.segmentNumber + '_' + index];
                    transferShares.$setValidity(this.transferService.validationErrorKey, true);
                }
            } else {
                for (let index = 0; index < vestingSegment.transferees.length; index++) {
                    const transferShares = this.$scope.transferDetailsForm['ppt_sharesToTransfer_' + grant.grantNumber + '_' + vestingSegment.segmentNumber + '_' + index];
                    transferShares.$setValidity(this.transferService.validationErrorKey, false);
                }
            }
            vestingSegment.vsSharesToTransfer = isNaN(total) ? "" : total;
            this.calculateTotalsTransferred("SHARES");
            this.transferService.transferGrantDetails = this.transferService.selectedGrants;
        }
        private calculateDividendsTransfered(grant, vestingSegment): void {
            let total = 0;
            vestingSegment.transferees.forEach(vs => {
                total += Number(vs.dividendsToTransfer);
            });
            if ((this.transferService.transferDetails.fullGrantTransfer && total == vestingSegment.totalDividends) || (!this.transferService.transferDetails.fullGrantTransfer && total <= vestingSegment.totalDividends)) {
                for (let index = 0; index < vestingSegment.transferees.length; index++) {
                    const transferdividends = this.$scope.transferDetailsForm['ppt_dividendsToTransfer_' + grant.grantNumber + '_' + vestingSegment.segmentNumber + '_' + index];
                    transferdividends.$setValidity(this.transferService.validationErrorKey, true);
                }
            } else {
                for (let index = 0; index < vestingSegment.transferees.length; index++) {
                    const transferdividends = this.$scope.transferDetailsForm['ppt_dividendsToTransfer_' + grant.grantNumber + '_' + vestingSegment.segmentNumber + '_' + index];
                    transferdividends.$setValidity(this.transferService.validationErrorKey, false);
                }
            }
            vestingSegment.vsDividendTotal = isNaN(total) ? "" : total;
            this.calculateTotalsTransferred("DIVIDENDS");
            this.transferService.transferGrantDetails = this.transferService.selectedGrants;
        }
        private calculateTotalsTransferred(shareOrDividendflag: 'SHARES' | 'DIVIDENDS'): void {
            this.transferService.selectedGrants.forEach(grant => {
                const vestingSchedule = grant.vestingSchedules[0];
                const total = vestingSchedule?.vestingSegments.reduce((sum, segment) => {
                    return sum + Number(shareOrDividendflag === 'SHARES' ? segment.vsSharesToTransfer : segment.vsDividendTotal);
                }, 0);

                if (shareOrDividendflag === 'SHARES') {
                    grant.sharesToTransfer = isNaN(total) ? "" : total;
                } else {
                    grant.dividendsToTransfer = isNaN(total) ? "" : total;
                }
            });
        }

    }

    (function () {
        angular.module('admin.grants')
            .controller('adminGrantTransferDetailsController', AdminGrantTransferDetailsController);
    })();
}