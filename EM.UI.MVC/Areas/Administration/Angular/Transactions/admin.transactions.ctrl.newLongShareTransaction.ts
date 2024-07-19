import IFormController = angular.IFormController;
import IPromise = angular.IPromise;
import IQService = angular.IQService;
import IStateService = angular.ui.IStateService;

/**
 * Incomplete definition - find a better home for this in a .d.ts file somewhere
 */
interface EquityHolderCompanyInfo {
    status: string;
    terminationDate: Date | string;
}

/**
 * Incomplete definition - find a better home for this in a .d.ts file somewhere
 */
interface EquityHolder {
    displayName: string;
    equityHolderCode: string;
    equityHolderCompanyInfo: EquityHolderCompanyInfo;
    id: number;
    firstName: string;
    lastName: string;
}

/**
 * A model type used by the NewLongShareTransactionController representing an
 * historical long share lot sale/transaction manually entered by an
 * Advisor.
 */
interface HistoricalLongShareTransaction {
    equityHolderId?: number;
    lotId?: number;
    saleDate?: Date;
    salePrice?: number;
    sharesSold?: number;
}

/**
 * Scope definition specific to the NewLongShareTransactionController and view
 */
interface IScope extends angular.IScope {
    newLongShareTransactionForm: IFormController;
}

(() => {
    class NewLongShareTransactionController {
        private readonly transactionService: TransactionService;

        private isProcessingTransaction: boolean;
        private lastSearchedName: string;
        private selectedLot: LongShareLot

        public readonly lotTableName = "Long Share Lots";
        public readonly transaction: HistoricalLongShareTransaction;
        public readonly minSharesToSell = Number.MIN_VALUE;

        public isLoadingLots: boolean;
        public isLoadingParticipantInfo: boolean;
        public isSearchingParticipants: boolean;
        public noMatchingParticipantFound: boolean;
        public participant: EquityHolder;
        public participantLongShareLots: LongShareLot[];
        public participantSearchEnabled: boolean;
        public participantSearchHasFocus: boolean;
        public participantSearchName: string;
        public selectedLotId: string;
        public maxSaleDate: Date;
        public minSaleDate: Date | undefined;

        public static readonly $inject = [
            "$localStorage", "$q", "$scope", "$state", "uiAlertsService",
            "validationService", "roleEnum", "transactionSvc"
        ];

        constructor(private readonly $localStorage: LocalStorageService,
            private readonly $q: IQService,
            private readonly $scope: IScope,
            private readonly $state: IStateService,
            private readonly uiAlertsService: uic.UiAlertsService,
            private readonly validationService: ValidationService,
            roleEnum: RoleEnum, transactionSvc: TransactionService) {

            if ($localStorage.userProfileLocal.roleId !== roleEnum.NewAdvisor || !$localStorage.userProfileLocal.enableLongShares) {
                $state.go("Transactions.LongShares");
            }

            this.transactionService = transactionSvc;

            this.isLoadingLots = false;
            this.isProcessingTransaction = false;
            this.isSearchingParticipants = false;
            this.noMatchingParticipantFound = false;
            this.participant = null;
            this.participantLongShareLots = [];
            this.participantSearchEnabled = true;
            this.participantSearchHasFocus = true;
            this.transaction = {};
            this.maxSaleDate = new Date();

            $scope.$watch("newLongShareTransactionForm.$valid", this.onTransactionFormValidityChange.bind(this));
            $scope.$on("manualValidation", this.onManualValidation.bind(this));

            this.transactionService.isInitialized.initialized = true;
        }

        //#region properties

        public get createTransactionButtonDisabled(): boolean {
            return this.isSearchingParticipants || this.isLoadingLots ||
                !this.isEquityHolderSelected || !this.isLotSelected;
        }

        public get isEquityHolderSelected(): boolean {
            return typeof this.transaction.equityHolderId !== "undefined" &&
                this.transaction.equityHolderId !== null;
        }

        public get isLotSelected(): boolean {
            return typeof this.selectedLot !== "undefined" && this.selectedLot !== null;
        }

        public get isTransactionFormValid(): boolean {
            return this.$scope.newLongShareTransactionForm.$valid &&
                this.isEquityHolderSelected &&
                this.isLotSelected;
        }

        public get maxSharesToSell(): number {
            return typeof this.selectedLot === "undefined" || this.selectedLot === null
                ? Number.MAX_VALUE
                : this.selectedLot.availableshares;
        }

        public get processingTransaction(): boolean {
            return this.isProcessingTransaction;
        }

        public get selectedEquityHolderId(): undefined | number {
            return this.transaction.equityHolderId;
        }
        //#endregion

        //#region public methods
        public createNewTransaction(): void {
            this.uiAlertsService.clearAlerts();

            if (!this.isTransactionFormValid) {
                this.uiAlertsService.addNewAlert({
                    message: "One or more required fields are missing or invalid",
                    type: "danger"
                });
                this.$scope.$broadcast("manualValidation");
                return;
            }

            this.isProcessingTransaction = true;
            this.uiAlertsService.createSavingAlert();
            const equityHolderId = this.participant.id;
            const lotSaleRequest = this.createLotSaleRequest(this.transaction);

            this.transactionService.createManualLsTransaction(lotSaleRequest)
                .then((result: ILotSaleSubmittedResult) => {
                    this.isProcessingTransaction = false;
                    this.uiAlertsService.clearAlerts();
                    if (result.successful) {
                        this.clearAndSetFormPristine();
                        this.getLotsForParticipant(equityHolderId);
                        this.uiAlertsService.createSavedAlert();
                    } else {
                        const errors = (result?.errors || [])
                            .map(err => {
                                switch (err) {
                                    case "LotSaleInBlackout":
                                        return "Unable to create a new Long Shares transaction. Selected lot is currently subject to blackout restrictions."

                                    case "LotSaleInvalidDtoError":
                                        return "Unable to create a new Long Shares transaction. Encountered unrecoverable error."

                                    default:
                                        return err;
                                };
                            });
                        this.uiAlertsService.createErrorAlert({ data: { errors: errors } } as ng.IHttpResponse<ISaveResult>);
                        this.$scope.$broadcast("manualValidation");
                    }
                })
                .catch((reason: any) => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(reason);
                })
                .finally(() => {
                    this.isProcessingTransaction = false;
                });
        }

        public enableParticipantSearch(): void {
            this.participantSearchEnabled = true;
        }

        public exitWithoutSaving(): void {
            this.uiAlertsService.clearAlerts();
            this.$state.go("Transactions.LongShares");
        }

        public getParticpantName(participant: EquityHolder): string {
            if (typeof participant === "undefined" || participant === null) { return ""; }
            return `${participant.firstName} ${participant.lastName} (${participant.equityHolderCode})`;
        }

        public onParticipantSearchBlur(): void {
            this.participantSearchName = this.lastSearchedName;
            this.participantSearchHasFocus = false;
            this.isLoadingParticipantInfo = false;
            this.noMatchingParticipantFound = false;
        }

        public onParticipantSearchFocus(event: Event): void {
            this.participantSearchHasFocus = true;
        }

        public onSelectLot(lot: LongShareLot): void {
            this.transaction.lotId = lot.lotid;
            this.selectedLot = lot;

            if (typeof this.selectedLot.lotdate === "string") {
                this.minSaleDate = new Date(this.selectedLot.lotdate);
            } else {
                this.minSaleDate = this.selectedLot.lotdate;
            }
            this.maxSaleDate = new Date();
        }

        public onSelectParticipant(participant: EquityHolder, equityHolderId: number, participantName: string, event: Event): void {
            this.uiAlertsService.clearAlerts();
            this.clearAndSetFormPristine();

            this.participant = participant;
            this.participantSearchEnabled = false;

            if (angular.isDefined(this.participant.equityHolderCompanyInfo.terminationDate)) {
                this.participant.equityHolderCompanyInfo.terminationDate =
                    new Date(this.participant.equityHolderCompanyInfo.terminationDate);
            }

            this.participantSearchName = this.getParticpantName(participant);
            this.lastSearchedName = this.participantSearchName;
            this.transaction.equityHolderId = participant.id;

            this.getLotsForParticipant(this.participant.id);
        }

        public participantSearchInputFormatter(value: string): string {
            if (typeof this.participant !== "undefined" && this.participant !== null && angular.isArray(this.participant)) {
                return this.getParticpantName(this.participant);
            }
            return value;
        }

        public searchParticipants(value: string): IPromise<EquityHolder[]> {
            const defered = this.$q.defer<EquityHolder[]>();

            this.transactionService.getparticipantList(value)
                .then((result: EquityHolder[]) => {
                    if (result.length === 0) {
                        this.clearAndSetFormPristine();
                    }

                    defered.resolve(result);
                })
                .catch((reason: any) => {
                    defered.reject(reason);
                });

            return defered.promise;
        }

        //#endregion

        //#region private methods

        private clearAndSetFormPristine(): void {
            this.clearTransactionData();
            this.$scope.newLongShareTransactionForm.$setUntouched();
            this.$scope.newLongShareTransactionForm.$setPristine();
        }

        private clearParticipantData(): void {
            this.participant = null;
            this.participantLongShareLots = [];
        }

        private clearTransactionData(): void {
            this.transaction.equityHolderId = null;
            this.transaction.lotId = null;
            this.transaction.saleDate = null;
            this.transaction.salePrice = null;
            this.transaction.sharesSold = null;
            this.selectedLot = null;
            this.selectedLotId = "";
            this.minSaleDate = null;
        }

        private createLotSaleRequest(transaction: HistoricalLongShareTransaction): HistoricalLotSaleRequest {
            return {
                equityHolderId: transaction.equityHolderId,
                lotShareSales: [{
                    lotId: transaction.lotId,
                    numOfShares: transaction.sharesSold,
                }],
                orderType: "NA",
                saleDateOverride: transaction.saleDate,
                salePriceOverride: transaction.salePrice
            };
        }

        private getLotsForParticipant(equityHolderId: number, useLoadingSpinner: boolean = true): void {
            if (typeof equityHolderId !== "number") {
                this.isLoadingLots = false;
                this.clearParticipantData();
                return;
            }

            this.isLoadingLots = useLoadingSpinner;

            this.transactionService.getLongSharesForEquityHolder(equityHolderId, ["Active"])
                .then((result: PaginatedDataResponse<LongShareLot>) => {
                    this.participantLongShareLots = result.data;
                })
                .catch((reason: any) => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.addNewAlert({
                        message: "Unable to retrieve participant lot information",
                        type: "danger"
                    });
                    this.participantLongShareLots = [];
                })
                .finally(() => {
                    this.isLoadingLots = false;
                });
        }

        private onManualValidation(): void {
            this.validationService.setFormDirty(this.$scope.newLongShareTransactionForm);
        }

        private onTransactionFormValidityChange(newValue: boolean, oldValue: boolean, scope: IScope): void {
            if (typeof newValue !== "boolean" || newValue === oldValue || !this.isEquityHolderSelected || !this.isLotSelected) {
                return;
            }

            this.validationService.setFormDirty(scope.newLongShareTransactionForm);
        }

        //#endregion
    }

    angular.module("admin.transactions").controller("newLongShareTransactionController", NewLongShareTransactionController);
})();
