
class ParticipantLotsListController implements angular.IController {
    private readonly transactionService: TransactionService;

    public static readonly $inject = ["transactionSvc"];

    public readonly lotsColumnDefs: ListPageColumnDef[];
    public readonly pageName = "Long Share Lots";
    public readonly selectedLots: LongShareLot[] = [];
    public readonly spinnerStatus = { active: false };

    constructor(transactionSvc: TransactionService) {
        this.transactionService = transactionSvc;

        this.lotsColumnDefs = [
            { displayName: "LOT ID",           field: "lotid",             name: "lotId",             visible: false },
            { displayName: "SOURCE ID",        field: "sourceId",          name: "sourceId",          visible: false },
            { displayName: "TRANSACTION ID",   field: "transactionid",     name: "transactionId",     visible: false },
            { displayName: "TRANSACTION TYPE", field: "transactiontype",   name: "transactionType",   visible: true },
            { displayName: "SHARES SOLD",      field: "transactionshares", name: "transactionShares", visible: true, cellClass: "grid-align-number-right", headerCellClass: "grid-align-number-right-header", cellFilter: this.transactionService.formatShareNumber() },
            { displayName: "SALE DATE",        field: "transactiondate",   name: "transactionDate",   visible: true, cellClass: "grid-align-center",       headerCellClass: "grid-align-center",              cellFilter: "date:'MM/dd/yyyy'", type: "date" },
            { displayName: "SALE PRICE",       field: "marketprice",       name: "marketPrice",       visible: true, cellClass: "grid-align-number-right", headerCellClass: "grid-align-number-right-header", cellFilter: "customCurrency" }
        ];
    }

    public $onInit(): void {
        console.log("ParticipantLotsListController.$onInit");

    }
}

angular.module("admin.transactions").controller("participantLotsListController", ParticipantLotsListController);
