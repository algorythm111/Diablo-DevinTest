import IController = angular.IController;
import IControllerConstructor = angular.IControllerConstructor;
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
}

interface ListPageSpinnerStatus {
    active: boolean;
}

class NewLongShareTransactionController {
    private readonly $localStorage: LocalStorageService;
    private readonly $q: IQService;
    private readonly $state: IStateService;
    private readonly $timeout: ITimeoutService;
    private readonly transactionService: TransactionService;
    private readonly validationService: ValidationService;

    public readonly lotsListSpinnerStatus: ListPageSpinnerStatus;
    public readonly lotsTableColumnDefs: ListPageColumnDef[];
    public readonly lotTableName = "Long Share Lots";
    public readonly selectedLots: LongShareLot[] = [];

    public isLoadingLots: boolean;
    public isLoadingParticipantInfo: boolean;
    public isSearchingParticipants: boolean;
    public noMatchingParticipantFound: boolean;
    public participant: Participant;
    public participantLongShareLots: LongShareLot[];
    public participantSearchEnabled: boolean;
    public participantSearchHasFocus: boolean;
    public participantSearchName: string;
    public totalAvailableLots: number;

    private lastSearchedName: string;

    private _selectedEquityHolderId: undefined | number;
    private _transaction: LsTransaction;

    public static readonly $inject = ["$localStorage", "$q", "$state", "$timeout", "transactionSvc", "roleEnum", "validationService"];

    constructor($localStorage: LocalStorageService, $q: IQService, $state: IStateService,
        $timeout: ITimeoutService,  transactionSvc: TransactionService,
        roleEnum: RoleEnum, validationService: ValidationService) {
        this.$localStorage = $localStorage;
        this.$q = $q;
        this.$state = $state;
        this.$timeout = $timeout;
        this.transactionService = transactionSvc;
        this.validationService = validationService;

        if ($localStorage.userProfileLocal.roleId !== roleEnum.NewAdvisor || !$localStorage.userProfileLocal.enableLongShares) {
            $state.go("Transactions.LongShares");
        }

        this._transaction = {};

        this.isLoadingLots = false;
        this.isSearchingParticipants = false;
        this.lotsListSpinnerStatus = { active: false };
        this.noMatchingParticipantFound = false;
        this.participant = null;
        this.participantLongShareLots = [];
        this.participantSearchEnabled = true;
        this.participantSearchHasFocus = true;
        this.totalAvailableLots = 0;

        this.lotsTableColumnDefs = [
            { displayName: "LOT ID",           field: "lotid",             name: "lotId",             visible: false },
            { displayName: "SOURCE ID",        field: "sourceid",          name: "sourceId",          visible: false },
            { displayName: "TRANSACTION ID",   field: "transactionid",     name: "transactionId",     visible: false },
            { displayName: "TRANSACTION TYPE", field: "transactiontype",   name: "transactionType",   visible: true },
            { displayName: "SHARES SOLD",      field: "transactionshares", name: "transactionShares", visible: true, cellClass: "grid-align-number-right", headerCellClass: "grid-align-number-right-header", cellFilter: this.transactionService.formatShareNumber() },
            { displayName: "SALE DATE",        field: "transactiondate",   name: "transactionDate",   visible: true, cellClass: "grid-align-center",       headerCellClass: "grid-align-center",              cellFilter: "date:'MM/dd/yyyy'", type: "date" },
            { displayName: "SALE PRICE",       field: "marketprice",       name: "marketPrice",       visible: true, cellClass: "grid-align-number-right", headerCellClass: "grid-align-number-right-header", cellFilter: "customCurrency" }
        ];

        this.transactionService.isInitialized.initialized = true;

        //this.lotsDataPager = this.lotsDataPager.bind(this);
    }

    public get selectedEquityHolderId(): undefined | number {
        return this._selectedEquityHolderId;
    }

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

    //public lotsDataPager(): IPromise<LongShareLot[]> | Promise<LongShareLot[]> {
    //    console.log("NewLongShareTransactionController.lotsDataPager", arguments);
    //      return this.getLotsForParticipant(this.selectedEquityHolderId);
    //}

    public lotsDataTransformer(data: LongShareLot[]): void {
        console.log("NewLongShareTransactionController.lotsDataTransformer", arguments);
    }

    public onParticipantSearchFocus(event: Event): void {
        console.log("NewLongShareTransactionController.onParticipantSearchFocus", arguments);
        this.participantSearchHasFocus = true;
    }

    public onSelectParticipant(participant: Participant, equityHolderId: number, participantName: string, event: Event): void {
        console.log("NewLongShareTransactionController.onSelectParticipant", arguments);
        this.participant = participant;
        this.participantSearchEnabled = false;

        if (angular.isDefined(this.participant.equityHolderCompanyInfo.terminationDate)) {
            this.participant.equityHolderCompanyInfo.terminationDate =
                new Date(this.participant.equityHolderCompanyInfo.terminationDate);
        }

        this.participantSearchName = this.getParticpantName(participant);
        this.lastSearchedName = this.participantSearchName;
        this._selectedEquityHolderId = participant.id;
        this._transaction.equityHolderId = participant.id;

        this.getLotsForParticipant(this.participant.id);
    }

    public participantSearchInputFormatter(value: string): string {
        console.log("NewLongShareTransactionController.participantSearchInputFormatter", value);
        if (typeof this.participant !== "undefined" && this.participant !== null && angular.isArray(this.participant)) {
            return this.getParticpantName(this.participant);
        }
        return value;
    }

    public resetToSuccessfulSearch(): IPromise<void> {
        const self = this;
        this.participantSearchName = this.lastSearchedName;
        this.participantSearchHasFocus = false;

        return this.$timeout(() => {
            self.isLoadingParticipantInfo = false;
            self.noMatchingParticipantFound = false;
        }, 500);
    }

    public searchParticipants(value: string): IPromise<any> {
        console.log("NewLongShareTransactionController.searchParticipants", value);
        const defered = this.$q.defer<any>();

        this.transactionService.getparticipantList(value)
            .then((result: any) => {
                console.log("NewLongShareTransactionController.searchParticipants.then", result);
                defered.resolve(result);
            })
            .catch((reason: any) => {
                console.error("NewLongShareTransactionController.searchParticipants.catch", reason);
                defered.reject(reason);
            });

        return defered.promise;
    }

    //#endregion

    //#region private methods

    private getLotsForParticipant(equityHolderId: number): IPromise<LongShareLot[]> | Promise<LongShareLot[]> {
        console.log("NewLongShareTransactionController.getLotsForParticipant", arguments);

        if (typeof equityHolderId !== "number") {
            this.isLoadingLots = false;
            this.lotsListSpinnerStatus.active = false;
            this.totalAvailableLots = 0;
            this.participantLongShareLots = [];

            return this.$q.resolve(this.participantLongShareLots);
        }

        this.isLoadingLots = true;
        this.lotsListSpinnerStatus.active = true;

        const self = this;

        return this.transactionService.getLongSharesForEquityHolder(equityHolderId)
            .then((result: PaginatedDataResponse<LongShareLot>) => {
                self.totalAvailableLots = result.totalResults;
                //self.participantLongShareLots = result;
                self.participantLongShareLots = result.data;

                //self.participantLongShareLots.splice(0, self.participantLongShareLots.length, ...result.data);
                return self.participantLongShareLots;
            })
            .catch((reason: any) => {
                self.totalAvailableLots = 0
                //self.participantLongShareLots = null;
                self.participantLongShareLots = [];
                //self.participantLongShareLots.splice(0, self.participantLongShareLots.length);
                return self.participantLongShareLots;
            })
            .finally(() => {
                self.isLoadingLots = false;
                self.lotsListSpinnerStatus.active = false;
            });
    }

    //#endregion
}

angular.module("admin.transactions").controller("newLongShareTransactionController", NewLongShareTransactionController);
