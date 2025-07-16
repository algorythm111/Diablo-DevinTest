namespace admin.grants {
    class AdminGrantTransferDetailsController {
        static readonly $inject = [
            "transferService", "$sessionStorage", '$scope', '$timeout', 'grantService', 'grantConstants', 'uiAlertsService', "$localStorage"
        ];
        toggleAllText: string;
        openTransferInfo: boolean;
        openTransferFrom: boolean;
        transferorDetails: TransferorDetails;
        grantDetailsTitle: string;
        grantType: string;
        selectedGrants: Array<TransferorGrantsDetail>;
        transferDetails: TransferDetails;
        constants: IGrantConstants;
        cancellation: any;
        originalCancellations: any;
        expenseTreatments: any;
        isUseAlternateOutstandingEnabled: boolean;

        constructor(
            private readonly transferService: TransferService,
            private readonly $sessionStorage: Storage,
            private $scope,
            private readonly $timeout: ng.ITimeoutService,
            private readonly grantService,
            private readonly IGrantConstants,
            private readonly uiAlertsService: uic.UiAlertsService,
            private readonly $localStorage: LocalStorageService,
        ) {
            this.constants = IGrantConstants;
            this.init();
        }

        private async init() {
            this.toggleAllText = "Collapse All";
            this.openTransferInfo = this.openTransferFrom = true;
            this.transferorDetails = this.$sessionStorage["transferor_details"];
            this.grantDetailsTitle = "Grant Details";
            this.grantType = "ISO";
            this.transferService.transferDetails.transferorDetails = this.transferorDetails;
            this.transferService.initializeTransferAccordians().then(() => {
                this.$timeout(() => {
                    this.transferService.selectedGrants.forEach(grant => {
                        this.initPartialCancellationData(grant);
                        this.populateVestingRecordsForCancellation(true, grant);
                    });
                    this.warningForDisabledGrants(this.transferService.selectedGrants);
                }, 1000);
            });
            this.transferService.selectedGrants.forEach(g => {
                g.isAccordianOpen = true;
            });
            this.transferService.transferGrantDetails = this.transferService.selectedGrants;
            this.isUseAlternateOutstandingEnabled = this.$localStorage.userProfileLocal.enableUseAlternateOutstandingForTransfers;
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
            if ((this.transferService.transferDetails.fullGrantTransfer && total == vestingSegment.availableShares) || (!this.transferService.transferDetails.fullGrantTransfer && total <= vestingSegment.availableShares)) {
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
            if ((this.transferService.transferDetails.fullGrantTransfer && total == vestingSegment.availableDividends) || (!this.transferService.transferDetails.fullGrantTransfer && total <= vestingSegment.availableDividends)) {
                for (let index = 0; index < vestingSegment.transferees.length; index++) {
                    const transferdividends = this.$scope.transferDetailsForm['ppt_dividendsToTransfer_' + grant.grantNumber + '_' + vestingSegment.segmentNumber + '_' + index];
                    transferdividends.$setValidity(this.transferService.validationErrorKeyDividends, true);
                }
            } else {
                for (let index = 0; index < vestingSegment.transferees.length; index++) {
                    const transferdividends = this.$scope.transferDetailsForm['ppt_dividendsToTransfer_' + grant.grantNumber + '_' + vestingSegment.segmentNumber + '_' + index];
                    transferdividends.$setValidity(this.transferService.validationErrorKeyDividends, false);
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

        baseType = (grant) => {
            const optionTypes = [
                this.constants.awardOrSecurityType.iso,
                this.constants.awardOrSecurityType.nqso,
                this.constants.awardOrSecurityType.ssar,
                this.constants.awardOrSecurityType.csar
            ];

            const awardTypes = [
                this.constants.awardOrSecurityType.rsa,
                this.constants.awardOrSecurityType.rsp,
                this.constants.awardOrSecurityType.rsu,
                this.constants.awardOrSecurityType.crsu
            ];

            const perfAwardTypes = [
                this.constants.awardOrSecurityType.pssb,
                this.constants.awardOrSecurityType.psub,
                this.constants.awardOrSecurityType.cpsub,
                this.constants.awardOrSecurityType.pssm,
                this.constants.awardOrSecurityType.psum,
                this.constants.awardOrSecurityType.cpsum
            ];

            const isTimeBasedPiu = (grant: any): boolean => {
                return grant.awardType === 'PIU' && grant.piuVestingType === 'Time Based';
            }

            const isPerformanceBasedPiu = (grant: any): boolean => {
                return grant.awardType === 'PIU' && grant.piuVestingType === 'Performance Based';
            }

            if (optionTypes.indexOf(grant.awardType) >= 0) {
                return this.constants.baseGrantType.option;
            } else if (awardTypes.indexOf(grant.awardType) >= 0 || isTimeBasedPiu(grant)) {
                return this.constants.baseGrantType.award;
            } else if (perfAwardTypes.indexOf(grant.awardType) >= 0 || isPerformanceBasedPiu(grant)) {
                return this.constants.baseGrantType.perfAward;
            } else {
                return this.constants.baseGrantType.perfOption;
            }
        };

        //modify vesting segments with new column
        private populateVestingRecordsForCancellation(cancel, grant) {
            const isOption = this.baseType(grant) === this.constants.baseGrantType.option || this.baseType(grant) === this.constants.baseGrantType.perfOption;
            const alternateTypes = ['RSU', 'RSP', 'RSA', 'CRSU', 'PSS', 'PSU', 'CPSU'];
            const isAlternateOutstandingApplicable = alternateTypes.includes(grant.awardType);
            const hasReleasedShares = grant.sharesReleased > 0;

            grant.shareBalance = 0;
            this.cancellation.vestingSegments.forEach(item => {

                item.exercised = item.exercised || 0;
                item.cancelShares = item.cancelShares || 0;
                const hasVestEventApplied = !!item.datePerformanceFactorApplied;

                let availableShares = item.shares - item.cancelledShares;
                if (isOption) {
                    availableShares = availableShares - item.exercised;
                }

                let availableDividends = item.totalDividends - item.deUsCancelled;

                // Determine if the segment has already been processed or if the grant date is after the transfer date.
                const isProcessedOrInvalidGrantDate =
                    item.processed || new Date(grant.grantDate) > this.cancellation.transferDate;

                if (isOption || grant.awardType === 'PIU') {
                    item.disabled = availableShares <= 0 || new Date(grant.grantDate) > this.cancellation.transferDate;
                } else {
                    if (this.isUseAlternateOutstandingEnabled && isAlternateOutstandingApplicable) {
                        // If the feature flag is enabled and the grant type is eligible
                        item.disabled =
                            isProcessedOrInvalidGrantDate ||
                            (item.vestDate < this.cancellation.transferDate && hasReleasedShares && hasVestEventApplied);
                    } else {
                        // Default behavior when the flag is not enabled or the award type is not eligible:
                        item.disabled =
                            isProcessedOrInvalidGrantDate ||
                            item.vestDate < this.cancellation.transferDate;
                    }
                }

                if (item.disabled) {
                    item.cancelShares = 0;
                    item.continueToVest = 0;
                    item.availableDividends = 0;
                } else {
                    if (!cancel) {
                        item.cancelShares = 0;
                        item.continueToVest = availableShares;
                        item.availableDividends = availableDividends;
                    } else if (cancel) {
                        item.continueToVest = availableShares - item.cancelShares;
                        item.availableDividends = availableDividends;
                    }
                }

                if (item.vestDate < this.cancellation.transferDate) {
                    item.vested = item.shares - item.cancelledShares;
                    item.unvested = 0;
                }
                else {
                    item.vested = 0;
                    item.unvested = item.shares - item.cancelledShares;
                }

                if (item.unvested < 0 || item.unvested + item.continueToVest === 0) {
                    item.disabled = true;
                }

                grant.vestingSchedules[grant.vestingSchedules.length - 1].vestingSegments.find(x => x.vestDate == item.vestDate.toLocaleDateString('en-US')).availableShares = item.continueToVest;
                grant.vestingSchedules[grant.vestingSchedules.length - 1].vestingSegments.find(x => x.vestDate == item.vestDate.toLocaleDateString('en-US')).availableDividends = item.availableDividends;
                grant.shareBalance += item.continueToVest + item.availableDividends;
            });
        };

        private warningForDisabledGrants(selectedGrants) {
            this.uiAlertsService.clearAlerts();
            let disabledGrants = [];
            selectedGrants.forEach(grant => {
                if (new Date(grant.grantDate) > this.cancellation.transferDate)
                    disabledGrants.push('#' + grant.grantNumber);
            })

            if (disabledGrants.length > 0)
                this.uiAlertsService.warning(`No share can be transferred for Grant: \n${disabledGrants}, as Transfer Date is before Grant Date`);
        }

        //get cancellation data
        private initPartialCancellationData(grant: any) {

            this.cancellation = {};
            this.originalCancellations = [];
            this.cancellation.transferDate = this.transferService.transferDetails.transferDate;

            if (grant.cancellations.length > 0) {
                this.originalCancellations = angular.copy(grant.cancellations);

                this.originalCancellations = this.originalCancellations.map(item => ({
                    id: item.id,
                    vestDate: new Date(item.vestDateForCancelledShares),
                    sharesCancelled: item.sharesCancelled,
                    deUsCancelled: item.deUsCancelled ?? 0
                }));

                this.originalCancellations.sort((a, b) => a.vestDate - b.vestDate);
            }

            this.cancellation.vestingSegments =
                angular.copy(grant.vestingSchedules[grant.vestingSchedules.length - 1].vestingSegments);

            this.cancellation.vestingSegments.forEach(item => {
                item.vestDate = new Date(item.vestDate);
                item.cancelledShares = 0;
                item.deUsCancelled = 0;
            });

            if (this.originalCancellations.length > 0) {
                let cancelled = 0;
                let deUsCancelled = 0;
                if (this.cancellation.vestingSegments.length === 1) {
                    cancelled = this.originalCancellations.reduce((a, b) => a + b.sharesCancelled, 0);
                    this.cancellation.vestingSegments[0].cancelledShares = cancelled;

                    if (grant.awardType == "RSU" || grant.awardType == "CRSU" || grant.awardType == "PSUM" || grant.awardType == "PSUB") {
                        deUsCancelled = this.originalCancellations.reduce((a, b) => a + b.deUsCancelled, 0);
                        this.cancellation.vestingSegments[0].deUsCancelled = deUsCancelled;
                    }
                } else {
                    for (let i = 0; i < this.cancellation.vestingSegments.length; i++) {
                        let arr: any[] = [];
                        if (i === 0 && i + 1 <= this.cancellation.vestingSegments.length) {
                            arr = this.originalCancellations.filter(item => item.vestDate < this.cancellation.vestingSegments[i + 1].vestDate);
                        } else if (i > 0 && i + 1 < this.cancellation.vestingSegments.length) {
                            arr = this.originalCancellations.filter(item => this.cancellation.vestingSegments[i].vestDate <= item.vestDate &&
                                item.vestDate < this.cancellation.vestingSegments[i + 1].vestDate);
                        } else {
                            arr = this.originalCancellations.filter(item => this.cancellation.vestingSegments[i].vestDate <= item.vestDate);
                        }

                        if (arr.length > 0) {
                            cancelled = arr.reduce((a, b) => a + b.sharesCancelled, 0);
                            this.cancellation.vestingSegments[i].cancelledShares = cancelled;

                            if (grant.awardType == "RSU" || grant.awardType == "CRSU" || grant.awardType == "PSUM" || grant.awardType == "PSUB") {
                                deUsCancelled = arr.reduce((a, b) => a + b.deUsCancelled, 0);
                                this.cancellation.vestingSegments[i].deUsCancelled = deUsCancelled;
                            }
                        } else {
                            this.cancellation.vestingSegments[i].cancelledShares = 0;
                            this.cancellation.vestingSegments[i].deUsCancelled = 0;
                        }
                    }
                }
            }

            if ([this.constants.baseGrantType.option, this.constants.baseGrantType.perfOption].indexOf(this.baseType(grant)) >= 0) {
                let exercised = angular.copy(grant.exercisedShares);
                exercised = exercised || 0;
                this.cancellation.vestingSegments.forEach(item => {
                    item.vestDate = new Date(item.vestDate);
                    const shares = item.shares || 0;
                    const optionCancelled = item.cancelled || 0;
                    const available = shares - optionCancelled;
                    item.exercised = available <= exercised ? available : exercised;
                    exercised = exercised - item.exercised;
                });
            }

            this.cancellation.vestingAsOfdate = new Date(grant.vestingSchedules[grant.vestingSchedules.length - 1].vestingStart);
        }

        private resetTransferDetails(grant) {
            grant.vestingSchedules.forEach(schedule => {
                schedule.vestingSegments.forEach(segment => {
                    console.log("entered");
                    // Reset amount of transfer
                    segment.transferees.forEach(transferee => {
                        transferee.sharesToTransfer = 0;
                        transferee.dividendsToTransfer = 0;
                    })
                    segment.vsSharesToTransfer = 0;
                    segment.vsDividendTotal = 0;
                    grant.sharesToTransfer = 0;
                    grant.dividendsToTransfer = 0;

                    for (let index = 0; index < segment.transferees.length; index++) {
                        console.log(grant.grantNumber + ' ' + segment.segmentNumber);
                        // Reset dirty validations
                        const transferShares = this.$scope.transferDetailsForm['ppt_sharesToTransfer_' + grant.grantNumber + '_' + segment.segmentNumber + '_' + index];
                        transferShares.$setValidity(this.transferService.validationErrorKey, true);
                        const transferdividends = this.$scope.transferDetailsForm['ppt_dividendsToTransfer_' + grant.grantNumber + '_' + segment.segmentNumber + '_' + index];
                        transferdividends.$setValidity(this.transferService.validationErrorKeyDividends, true);
                    }
                })
            });
        }
 

        //on change of Transfer date when focus out
        private onChangeTransferDate() {
            this.$timeout(() => {
                this.transferService.selectedGrants.forEach(grant => {
                    this.initPartialCancellationData(grant);
                    this.populateVestingRecordsForCancellation(true, grant);
                    this.resetTransferDetails(grant);
                });
                this.warningForDisabledGrants(this.transferService.selectedGrants);
            }, 0);
        }
    }

    (function () {
        angular.module('admin.grants')
            .controller('adminGrantTransferDetailsController', AdminGrantTransferDetailsController);
    })();
}