namespace admin.Transactions {
    class AdminTransactionTransferDetailsController {
        currentState: any;
        isNextButtonEnabled: boolean = false; // Track if Next button should be enabled
        transactionId: number;
        isGrantAccordianOpen: boolean = true;
        transferDetails: any;
        toggleAllText: string;
        openTransferInfo: boolean;
        openTransferFrom: boolean;
        selectedGrants: Array<VestingSegmentDetail>;
        transferType: string;
        txtCollapseAll: string = "Collapse All";
        txtExpandAll: string = "Expand All";
        public spinnerStatus = { active: false };

        public static $inject = [
            '$state', '$scope', '$stateParams', 'transactionSvc', 'uiAlertsService', "$confirm"
        ];

        constructor(
            private readonly $state,
            private readonly $stateParams,
            private readonly $scope: ng.IScope,
            private readonly transactionService: TransactionService,
            private readonly uiAlertsService: uic.UiAlertsService,
            private readonly $confirm,
        ) {
            this.init();
        }

        private init() {
            this.spinnerStatus.active = true;
            this.uiAlertsService.clearAlerts();
            this.toggleAllText = this.txtCollapseAll;
            this.openTransferInfo = this.openTransferFrom = true;
            var pathArray = window.location.hash.split('/');
            this.transactionId = Number(pathArray.pop());
            this.transactionService.getTransferDetail(this.transactionId)
                .then((result: any) => {
                    this.transferDetails = result.data;
                    this.selectedGrants = [];
                    this.transferDetails.childGrants
                        .forEach(c => {
                            c.sharesVestingSchedules[0].vestingSegments.forEach(v => {
                                if (this.selectedGrants.find(gr => gr.segmentNumber == v.segmentNumber) == undefined) {
                                    var dividendsInSegment = c.deuVestingSchedules[0].vestingSegments.find(d => d.segmentNumber == v.segmentNumber).shares;
                                    var vestingSegementDetail: VestingSegmentDetail = {
                                        vestFrequency: v.vestFrequency,
                                        vestDate: v.vestDate,
                                        segmentNumber: v.segmentNumber,
                                        totalShares: v.shares,
                                        totalDividends: dividendsInSegment,
                                        transferees: [],
                                        isAccordianOpen: true
                                    }
                                    var transfereeDetail: TransfereeDetails = {
                                        grantId: c.awardNumber,
                                        participantId: c.equityHolder.equityHolderCode,
                                        participantName: c.equityHolder.displayName,
                                        sharesTransferred: v.shares,
                                        dividendsTransferred: dividendsInSegment
                                    }
                                    vestingSegementDetail.transferees.push(transfereeDetail);
                                    this.selectedGrants.push(vestingSegementDetail);
                                }
                                else {
                                    var dividendsInSegment = c.deuVestingSchedules[0].vestingSegments.find(d => d.segmentNumber == v.segmentNumber).shares;
                                    var transfereeDetail: TransfereeDetails = {
                                        grantId: c.awardNumber,
                                        participantId: c.equityHolder.equityHolderCode,
                                        participantName: c.equityHolder.displayName,
                                        sharesTransferred: v.shares,
                                        dividendsTransferred: dividendsInSegment
                                    }
                                    this.selectedGrants.find(gr => gr.segmentNumber == v.segmentNumber).totalShares += v.shares;
                                    this.selectedGrants.find(gr => gr.segmentNumber == v.segmentNumber).totalDividends += dividendsInSegment;
                                    this.selectedGrants.find(gr => gr.segmentNumber == v.segmentNumber).transferees.push(transfereeDetail);
                                }
                            })
                        })
                    this.selectedGrants.sort((a, b) => (a.segmentNumber - b.segmentNumber));
                })
                .catch((reason: any) => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.addNewAlert({
                        message: "Unable to retrieve transfer details",
                        type: "danger"
                    });
                })
                .finally(() => {
                    this.spinnerStatus.active = false;
                });
        }

        private toggleAll(): void {
            if (this.toggleAllText === this.txtCollapseAll) {
                this.openTransferInfo = this.openTransferFrom = false;
                this.toggleAllText = this.txtExpandAll;
            } else {
                this.openTransferInfo = this.openTransferFrom = true;
                this.toggleAllText = this.txtCollapseAll;
            }
        }

        deleteTransferGrant = () => {
            this.uiAlertsService.clearAlerts();
            let confirmMessage = 'Deleting Transfer Grant. Continue?';

            this.$confirm({ text: confirmMessage }, { size: 'sm' }).then(() => {
                this.spinnerStatus.active = true;
                this.uiAlertsService.addInfo("Deleting...");

                let deletePromise = this.transactionService.deleteTransferGrant(this.transactionId.valueOf());

                deletePromise.then((result) => {
                    if (result.successful) {
                        this.uiAlertsService.success('Deleted the transfer grant.');
                    } else {
                        this.uiAlertsService.warning('Unable to delete the transfer grant.');
                    }
                    this.$state.go("Transactions.TransfersList");
                }, (err) => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(err);
                    this.spinnerStatus.active = false;
                }).finally(() => {
                });
            });
        };

        exit = () => {
            this.$state.go("Transactions.TransfersList");
        }

        public actionList = [
            {
                displayName: "Delete",
                action: this.deleteTransferGrant,
                safeForReadOnly: false
            },
            {
                displayName: "Exit",
                action: this.exit
            }
        ];
    }

    (function () {
        angular.module('admin.transactions')
            .controller('adminTransactionTransferDetailsController', AdminTransactionTransferDetailsController);
    })();
}
