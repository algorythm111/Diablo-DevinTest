"use strict";
var NewLongShareTransactionController = /** @class */ (function () {
    function NewLongShareTransactionController($localStorage, $q, $state, $timeout, transactionSvc, roleEnum, validationService) {
        this.lotTableName = "Long Share Lots";
        this.selectedLots = [];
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
            { displayName: "LOT ID", field: "lotid", name: "lotId", visible: false },
            { displayName: "SOURCE ID", field: "sourceid", name: "sourceId", visible: false },
            { displayName: "TRANSACTION ID", field: "transactionid", name: "transactionId", visible: false },
            { displayName: "TRANSACTION TYPE", field: "transactiontype", name: "transactionType", visible: true },
            { displayName: "SHARES SOLD", field: "transactionshares", name: "transactionShares", visible: true, cellClass: "grid-align-number-right", headerCellClass: "grid-align-number-right-header", cellFilter: this.transactionService.formatShareNumber() },
            { displayName: "SALE DATE", field: "transactiondate", name: "transactionDate", visible: true, cellClass: "grid-align-center", headerCellClass: "grid-align-center", cellFilter: "date:'MM/dd/yyyy'", type: "date" },
            { displayName: "SALE PRICE", field: "marketprice", name: "marketPrice", visible: true, cellClass: "grid-align-number-right", headerCellClass: "grid-align-number-right-header", cellFilter: "customCurrency" }
        ];
        this.transactionService.isInitialized.initialized = true;
        //this.lotsDataPager = this.lotsDataPager.bind(this);
    }
    Object.defineProperty(NewLongShareTransactionController.prototype, "selectedEquityHolderId", {
        get: function () {
            return this._selectedEquityHolderId;
        },
        enumerable: true,
        configurable: true
    });
    //#region public methods
    NewLongShareTransactionController.prototype.createNewTransaction = function () {
        console.log("NewLongShareTransactionController.createNewTransaction");
    };
    NewLongShareTransactionController.prototype.enableParticipantSearch = function () {
        this.participantSearchEnabled = true;
    };
    NewLongShareTransactionController.prototype.exitWithoutSaving = function () {
        this.$state.go("Transactions.LongShares");
    };
    NewLongShareTransactionController.prototype.getParticpantName = function (participant) {
        if (typeof participant === "undefined" || participant === null) {
            return "";
        }
        return participant.firstName + " " + participant.lastName + " (" + participant.equityHolderCode + ")";
    };
    //public lotsDataPager(): IPromise<LongShareLot[]> | Promise<LongShareLot[]> {
    //    console.log("NewLongShareTransactionController.lotsDataPager", arguments);
    //      return this.getLotsForParticipant(this.selectedEquityHolderId);
    //}
    NewLongShareTransactionController.prototype.lotsDataTransformer = function (data) {
        console.log("NewLongShareTransactionController.lotsDataTransformer", arguments);
    };
    NewLongShareTransactionController.prototype.onParticipantSearchFocus = function (event) {
        console.log("NewLongShareTransactionController.onParticipantSearchFocus", arguments);
        this.participantSearchHasFocus = true;
    };
    NewLongShareTransactionController.prototype.onSelectParticipant = function (participant, equityHolderId, participantName, event) {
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
    };
    NewLongShareTransactionController.prototype.participantSearchInputFormatter = function (value) {
        console.log("NewLongShareTransactionController.participantSearchInputFormatter", value);
        if (typeof this.participant !== "undefined" && this.participant !== null && angular.isArray(this.participant)) {
            return this.getParticpantName(this.participant);
        }
        return value;
    };
    NewLongShareTransactionController.prototype.resetToSuccessfulSearch = function () {
        var self = this;
        this.participantSearchName = this.lastSearchedName;
        this.participantSearchHasFocus = false;
        return this.$timeout(function () {
            self.isLoadingParticipantInfo = false;
            self.noMatchingParticipantFound = false;
        }, 500);
    };
    NewLongShareTransactionController.prototype.searchParticipants = function (value) {
        console.log("NewLongShareTransactionController.searchParticipants", value);
        var defered = this.$q.defer();
        this.transactionService.getparticipantList(value)
            .then(function (result) {
            console.log("NewLongShareTransactionController.searchParticipants.then", result);
            defered.resolve(result);
        })
            .catch(function (reason) {
            console.error("NewLongShareTransactionController.searchParticipants.catch", reason);
            defered.reject(reason);
        });
        return defered.promise;
    };
    //#endregion
    //#region private methods
    NewLongShareTransactionController.prototype.getLotsForParticipant = function (equityHolderId) {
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
        var self = this;
        return this.transactionService.getLongSharesForEquityHolder(equityHolderId)
            .then(function (result) {
            self.totalAvailableLots = result.totalResults;
            //self.participantLongShareLots = result;
            self.participantLongShareLots = result.data;
            //self.participantLongShareLots.splice(0, self.participantLongShareLots.length, ...result.data);
            return self.participantLongShareLots;
        })
            .catch(function (reason) {
            self.totalAvailableLots = 0;
            //self.participantLongShareLots = null;
            self.participantLongShareLots = [];
            //self.participantLongShareLots.splice(0, self.participantLongShareLots.length);
            return self.participantLongShareLots;
        })
            .finally(function () {
            self.isLoadingLots = false;
            self.lotsListSpinnerStatus.active = false;
        });
    };
    NewLongShareTransactionController.$inject = ["$localStorage", "$q", "$state", "$timeout", "transactionSvc", "roleEnum", "validationService"];
    return NewLongShareTransactionController;
}());
angular.module("admin.transactions").controller("newLongShareTransactionController", NewLongShareTransactionController);
//# sourceMappingURL=admin.transactions.ctrl.newLongShareTransaction.js.map