import IAngularEvent = angular.IAngularEvent;
import IController = angular.IController;
import IControllerConstructor = angular.IControllerConstructor;
import IFormController = angular.IFormController;
import IPromise = angular.IPromise;
import IQProvider = angular.IQProvider;
import IQService = angular.IQService;
import IStateService = angular.ui.IStateService;
import ITimeoutService = angular.ITimeoutService;

interface EquityHolderCompanyInfo {
    status: string;
    terminationDate: Date | string;
}

interface Participant {
    displayName: string;
    equityHolderCode: string;
    equityHolderCompanyInfo: EquityHolderCompanyInfo;
    id: number;
    firstName: string;
    lastName: string;
}

interface ManualLongShareTransaction {
    equityHolderId?: number;
    lotId?: number;
    saleDate?: Date;
    salePrice?: number;
    sharesSold?: number;
}

interface LotSaleRequest {
    lotId: number;
    numOfShares: number;
    salePriceOverride?: number;
}

interface ManualLotSaleRequest {
    equityHolderId: number;
    limitPrice?: number;
    lotShareSales: LotSaleRequest[];
    orderType: SaleOrderType;
    saleDateOverride?: Date | string;
}

interface IScope extends angular.IScope {
    newLongShareTransactionForm: IFormController;
}

class NewLongShareTransactionController {
    private readonly transactionService: TransactionService;

    private lastSearchedName: string;
    private selectedLot: LongShareLot

    public readonly lotTableName = "Long Share Lots";
    public readonly transaction: ManualLongShareTransaction;

    public isLoadingLots: boolean;
    public isLoadingParticipantInfo: boolean;
    public isSearchingParticipants: boolean;
    public noMatchingParticipantFound: boolean;
    public participant: Participant;
    public participantLongShareLots: LongShareLot[];
    public participantSearchEnabled: boolean;
    public participantSearchHasFocus: boolean;
    public participantSearchName: string;
    public selectedLotId: string;

    public static readonly $inject = [
        "$localStorage", "$q", "$scope", "$state", "$timeout", "uiAlertsService",
        "validationService", "roleEnum", "transactionSvc"
    ];

    constructor(private readonly $localStorage: LocalStorageService, private readonly $q: IQService,
        private readonly $scope: IScope, private readonly $state: IStateService,
        private readonly $timeout: ITimeoutService, private readonly uiAlertsService: IUiAlertsService,
        private readonly validationService: ValidationService, roleEnum: RoleEnum, transactionSvc: TransactionService) {

        if ($localStorage.userProfileLocal.roleId !== roleEnum.NewAdvisor || !$localStorage.userProfileLocal.enableLongShares) {
            $state.go("Transactions.LongShares");
        }

        this.transactionService = transactionSvc;

        this.isLoadingLots = false;
        this.isSearchingParticipants = false;
        this.noMatchingParticipantFound = false;
        this.participant = null;
        this.participantLongShareLots = [];
        this.participantSearchEnabled = true;
        this.participantSearchHasFocus = true;
        this.transaction = {};

        $scope.$watch("newLongShareTransactionForm.$valid", this.onTransactionFormValidityChange.bind(this));
        $scope.$on("manualValidation", this.onManualValidation.bind(this));

        this.transactionService.isInitialized.initialized = true;
    }

    //#region properties

    public get createTransactionButtonDisabled(): boolean {
        const result = this.isSearchingParticipants || this.isLoadingLots ||
            !this.isEquityHolderSelected || !this.isLotSelected;
        return result;
    }

    public get isEquityHolderSelected(): boolean {
        return typeof this.transaction.equityHolderId !== "undefined" && this.transaction.equityHolderId !== null;
    }

    public get isLotSelected(): boolean {
        return typeof this.selectedLot !== "undefined" && this.selectedLot !== null;
    }

    public get isTransactionFormValid(): boolean {
        return this.$scope.newLongShareTransactionForm.$valid &&
            this.isEquityHolderSelected &&
            this.isLotSelected;
    }

    public get maxExercisableShares(): number {
        return typeof this.selectedLot === "undefined" || this.selectedLot === null
            ? Number.MAX_VALUE
            : this.selectedLot.availableshares;
    }

    public get selectedEquityHolderId(): undefined | number {
        return this.transaction.equityHolderId;
    }

    //#endregion

    //#region public methods

    public createNewTransaction(): void {
        this.uiAlertsService.clearAlerts();

        if (!this.isTransactionFormValid) {
            this.uiAlertsService.addNewAlert({ message: "One or more required fields are missing or invalid", type: "danger"});
            this.$scope.$broadcast("manualValidation");
            return;
        }

        this.uiAlertsService.createSavingAlert();
        const lotSaleRequest = this.createLotSaleRequest(this.transaction);

        this.transactionService.createManualLsTransaction(lotSaleRequest)
            .then((result: ILotSaleSubmittedResult) => {
                this.getLotsForParticipant(this.participant.id);
                this.uiAlertsService.clearAlerts();
                this.uiAlertsService.createSavedAlert();
            })
            .catch((reason: any) => {
                this.uiAlertsService.clearAlerts();
                this.uiAlertsService.createErrorAlert(reason);
            });
    }

    public enableParticipantSearch(): void {
        this.participantSearchEnabled = true;
    }

    public exitWithoutSaving(): void {
        this.$state.go("Transactions.LongShares");
    }

    public getParticpantName(participant: Participant): string {
        if (typeof participant === "undefined" || participant === null) { return ""; }
        return `${participant.firstName} ${participant.lastName} (${participant.equityHolderCode})`;
    }

    public onParticipantSearchBlur(): void {
        this.participantSearchName = this.lastSearchedName;
        this.participantSearchHasFocus = false;
        this.isLoadingParticipantInfo = false;
        this.noMatchingParticipantFound = false;

        // TODO verify this timeout is needed
        //const self = this;
        //return this.$timeout(() => {
        //    self.isLoadingParticipantInfo = false;
        //    self.noMatchingParticipantFound = false;
        //}, 500);
    }

    public onParticipantSearchFocus(event: Event): void {
        this.participantSearchHasFocus = true;
    }

    public onSelectLot(lot: LongShareLot): void {
        this.transaction.lotId = lot.lotid;
        this.selectedLot = lot;
    }

    public onSelectParticipant(participant: Participant, equityHolderId: number, participantName: string, event: Event): void {
        this.clearParticipantData();
        this.clearTransactionData();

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

    public searchParticipants(value: string): IPromise<Participant[]> {
        const defered = this.$q.defer<Participant[]>();

        this.transactionService.getparticipantList(value)
            .then((result: Participant[]) => {
                if (result.length === 0) {
                    this.clearParticipantData();
                    this.clearTransactionData();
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
    }

    private createLotSaleRequest(transaction: ManualLongShareTransaction): ManualLotSaleRequest {
        return {
            equityHolderId: transaction.equityHolderId,
            lotShareSales: [{
                lotId: transaction.lotId,
                numOfShares: transaction.sharesSold,
                salePriceOverride: transaction.salePrice
            }],
            orderType: "NA",
            saleDateOverride: transaction.saleDate
        };
    }

    private getLotsForParticipant(equityHolderId: number): void {
        if (typeof equityHolderId !== "number") {
            this.isLoadingLots = false;
            this.clearParticipantData();
            return;
        }

        this.isLoadingLots = true;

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
