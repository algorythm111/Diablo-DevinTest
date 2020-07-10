"use strict";
var ParticipantLotsListController = /** @class */ (function () {
    function ParticipantLotsListController(transactionSvc) {
        this.pageName = "Long Share Lots";
        this.selectedLots = [];
        this.spinnerStatus = { active: false };
        this.transactionService = transactionSvc;
        this.lotsColumnDefs = [
            { displayName: "LOT ID", field: "lotid", name: "lotId", visible: false },
            { displayName: "SOURCE ID", field: "sourceId", name: "sourceId", visible: false },
            { displayName: "TRANSACTION ID", field: "transactionid", name: "transactionId", visible: false },
            { displayName: "TRANSACTION TYPE", field: "transactiontype", name: "transactionType", visible: true },
            { displayName: "SHARES SOLD", field: "transactionshares", name: "transactionShares", visible: true, cellClass: "grid-align-number-right", headerCellClass: "grid-align-number-right-header", cellFilter: this.transactionService.formatShareNumber() },
            { displayName: "SALE DATE", field: "transactiondate", name: "transactionDate", visible: true, cellClass: "grid-align-center", headerCellClass: "grid-align-center", cellFilter: "date:'MM/dd/yyyy'", type: "date" },
            { displayName: "SALE PRICE", field: "marketprice", name: "marketPrice", visible: true, cellClass: "grid-align-number-right", headerCellClass: "grid-align-number-right-header", cellFilter: "customCurrency" }
        ];
    }
    ParticipantLotsListController.prototype.$onInit = function () {
        console.log("ParticipantLotsListController.$onInit");
    };
    ParticipantLotsListController.$inject = ["transactionSvc"];
    return ParticipantLotsListController;
}());
angular.module("admin.transactions").controller("participantLotsListController", ParticipantLotsListController);
//# sourceMappingURL=admin.transactions.ctrl.participantLotsController.js.map