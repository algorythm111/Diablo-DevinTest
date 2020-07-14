import IAngularEvent = angular.IAngularEvent;
import IController = angular.IController;
import IControllerConstructor = angular.IControllerConstructor;
import IFormController = angular.IFormController;
import ILocalStorageService = angular.local.storage.ILocalStorageService;
import IPromise = angular.IPromise;
import IQProvider = angular.IQProvider;
import IQService = angular.IQService;
import IStateService = angular.ui.IStateService;
import ITimeoutService = angular.ITimeoutService;

interface EquityHolderCompanyInfo {
    status: string;
    terminationDate: Date | string;
}

interface LocalStorageService extends ILocalStorageService {
    readonly userProfileLocal: UserProfileLocalStorage;
}

interface Participant {
    displayName: string;
    equityHolderCode: string;
    equityHolderCompanyInfo: EquityHolderCompanyInfo;
    id: number;
    firstName: string;
    lastName: string;
}

interface LsTransaction {
    equityHolderId?: number;
    saleDate?: Date | string;
    salePrice?: number;
    selectedLot?: LongShareLot;
    selectedLotId?: number;
    selectedParticipant?: Participant;
    sharesSold?: number | string;
}

interface IScope extends angular.IScope {
    newLongShareTransactionForm: IFormController;
}

class NewLongShareTransactionController {
    //private readonly $localStorage: LocalStorageService;
    //private readonly $q: IQService;
    //private readonly $scope: IScope;
    //private readonly $state: IStateService;
    //private readonly $timeout: ITimeoutService;
    private readonly transactionService: TransactionService;
    //private readonly validationService: ValidationService;

    private lastSearchedName: string;

    public readonly lotTableName = "Long Share Lots";
    public readonly transaction: LsTransaction;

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
        "$localStorage", "$q", "$scope", "$state", "$timeout", "transactionSvc",
        "validationService", "roleEnum"
    ];

    constructor(private readonly $localStorage: LocalStorageService, private readonly $q: IQService,
        private readonly $scope: IScope, private readonly $state: IStateService,
        private readonly $timeout: ITimeoutService, transactionSvc: TransactionService,
        private readonly validationService: ValidationService, roleEnum: RoleEnum) {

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
        this.selectedLotId = "";
        this.transaction = {};

        $scope.$watch("newLongShareTransactionForm.$valid", this.onTransactionFormValidityChange.bind(this));
        $scope.$on("manualValidation", this.onManualValidation.bind(this));

        this.transactionService.isInitialized.initialized = true;
    }

    //#region properties

    public get createTransactionButtonDisabled(): boolean {
        return this.isSearchingParticipants || this.isLoadingLots || !this.isTransactionFormValid;
    }

    public get isEquityHolderSelected(): boolean {
        return typeof this.transaction.equityHolderId !== "undefined" && this.transaction.equityHolderId !== null;
    }

    public get isLotSelected(): boolean {
        return typeof this.transaction.selectedLot !== "undefined" && this.transaction.selectedLot !== null;
    }

    public get isTransactionFormValid(): boolean {
        return this.$scope.newLongShareTransactionForm.$valid &&
            this.isEquityHolderSelected &&
            this.isLotSelected;
    }

    public get maxExercisableShares(): number {
        return typeof this.transaction.selectedLot === "undefined" || this.transaction.selectedLot === null
            ? Number.MAX_VALUE
            : this.transaction.selectedLot.availableshares;
    }

    public get selectedEquityHolderId(): undefined | number {
        return this.transaction.equityHolderId;
    }

    //#endregion

    //#region public methods

    public createNewTransaction(): void {
        console.log("NewLongShareTransactionController.createNewTransaction");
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

    public onParticipantSearchBlur(): IPromise<void> {
        console.log("NewLongShareTransactionController.onParticipantSearchBlur");
        const self = this;
        this.participantSearchName = this.lastSearchedName;
        this.participantSearchHasFocus = false;

        // TODO verify this timeout is needed
        return this.$timeout(() => {
            console.log("NewLongShareTransactionController.resetToSuccessfulSearch.$timeout");
            self.isLoadingParticipantInfo = false;
            self.noMatchingParticipantFound = false;
        }, 500);
    }

    public onParticipantSearchFocus(event: Event): void {
        this.participantSearchHasFocus = true;
    }

    public onSelectLot(lot: LongShareLot): void {
        this.transaction.selectedLotId = lot.lotid;
        this.transaction.selectedLot = lot;
    }

    public onSelectParticipant(participant: Participant, equityHolderId: number, participantName: string, event: Event): void {
        console.log("NewLongShareTransactionController.onSelectParticipant", arguments);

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
        this.transaction.saleDate = null;
        this.transaction.salePrice = null;
        this.transaction.selectedLot = null;
        this.transaction.selectedLotId = null;
        this.transaction.sharesSold = null;
    }

    private getLotsForParticipant(equityHolderId: number): void {
        if (typeof equityHolderId !== "number") {
            this.isLoadingLots = false;
            this.clearParticipantData();
            return;
        }

        this.isLoadingLots = true;
        const self = this;

        this.transactionService.getLongSharesForEquityHolder(equityHolderId, ["Active"])
            .then((result: PaginatedDataResponse<LongShareLot>) => {
                self.participantLongShareLots = result.data;
            })
            .catch((reason: any) => {
                self.participantLongShareLots = [];
            })
            .finally(() => {
                self.isLoadingLots = false;
            });
    }

    private onManualValidation(event: IAngularEvent, ...args: any[]): void {
        console.log("NewLongShareTransactionController.onManualValidation", event, args);
        this.validationService.setFormDirty(this.$scope.newLongShareTransactionForm);
    }

    private onTransactionFormValidityChange(newValue: boolean, oldValue: boolean, scope: IScope): void {
        console.log("NewLongShareTransactionController.onTransactionFormValidityChange", arguments);

        if (typeof newValue !== "boolean" || newValue === oldValue || !this.isEquityHolderSelected || !this.isLotSelected) {
            return;
        }

        this.validationService.setFormDirty(scope.newLongShareTransactionForm);
    }

    //#endregion
}

angular.module("admin.transactions").controller("newLongShareTransactionController", NewLongShareTransactionController);
