(function () {
    'use strict';
    angular.module('admin.transactions').service('transactionsGatewaySvc', svcFn);

    svcFn.$inject = ["$resource", "gatewaySvc", "$q"];

    function svcFn($resource, gatewaySvc, $q) {
        var vm = this;

        vm.getparticipantsPromise = function(searchTerm) {
            var filters = {};
            filters["searchEquityholder"] = [searchTerm];
            var participantResource = gatewaySvc
                .createResourceWithParams('/EM/api/equityholders',
                {
                    page: 1,
                    pageSize: 10,
                    asOfDate: new Date(),
                    filters: JSON.stringify(filters)

                });
            var defer = $q.defer();
            var promise = participantResource.query().$promise;
            promise.then(function(resp) {
                defer.resolve(resp.data);
            });
            promise.catch(function(resp) {
                defer.reject(resp);
            });
            return defer.promise;
        };

        vm.getSecurityOwners = function (pageNum, pageSize, asOfDate, filters, sort) {
            var participantListResource = gatewaySvc
                .createResourceWithParams('/em/api/equityholders',
                { asOfDate: new Date, page: pageNum, pageSize: pageSize, filters: filters, sort: sort });
            return participantListResource.query().$promise;
        };

        vm.getParticipant = function (equityHolderId) {
            var asOfDate = new Date();
            var parsedDate = asOfDate.toJSON().slice(0, 10);
            var getParticipantResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id', { id: equityHolderId, asOfDate: parsedDate }, false);
            return getParticipantResource.query().$promise;
        };

        vm.getExercisableGrantsPromise = function(equityHolderId) {
            var grantsResource = gatewaySvc
                .createResourceWithParams("/em/api/equityholder/:id/exercisableoptions", { id: equityHolderId });
            return grantsResource.query().$promise;
        };

        vm.getExercisableShares = function(grantId, asOfDate) {
            var grantsResource = gatewaySvc
                .createResourceWithParams("/em/api/award/:id/sharesExercisable", { id: grantId, asOfDate: asOfDate });
            return grantsResource.query().$promise;
        };

        vm.getTransactionsList = function (pageSize, pageNum, filters, sort) {
            if (sort == null) {
                sort = {
                    sortColumn: "EXERCISEDATE",
                    sortDescending: true
                };
            }
            var transactionListResource = gatewaySvc
                .createResourceWithParams('/em/api/transaction/exercise', { page: pageNum, pageSize: pageSize, filters: filters, sort: sort });
            return transactionListResource.query().$promise;
        };

        vm.getExercisesAndEvents = function(pageSize, pageNum, filters, sort) {
            var resource = gatewaySvc
                .createResourceWithParams("/em/api/transaction/exercisesAndEvents",
                { page: pageNum, pageSize: pageSize, filters: filters, sort: sort });
            return resource.query().$promise;
        };

        vm.getTransactionDetail = function (transactionId) {
            
            var transactionDetailResource = gatewaySvc
                .createResourceWithParams('/em/api/transaction/exercise/:id', { id: transactionId });
            return transactionDetailResource.query().$promise;
        };
        vm.getTransferDetail = function (transactionId) {
            var transferDetailResource = gatewaySvc
                .createResourceWithParams('/em/api/transaction/TransferDetails/:id', { id: transactionId });
            return transferDetailResource.query().$promise;
        };

        vm.getTransfersList = function (pageSize, pageNum, filters, sort) {
            if (sort == null) {
                sort = {
                    sortColumn: "TRANSFERID",
                    sortDescending: true
                };
            }
            var transfersListResource = gatewaySvc
                .createResourceWithParams('/em/api/transaction/TransfersList', { page: pageNum, pageSize: pageSize, filters: filters, sort: sort });
            return transfersListResource.query().$promise;
        };

        vm.deleteTransferGrant = function(transactionId) {
            const apiResource = gatewaySvc.createResourceWithParams('/em/api/award/:id/transferGrants', { id: transactionId });
            return apiResource.delete().$promise;
        }

        // custom update status
        vm.updateExerciseStatus = function(exerciseId, status) {
            var updatePromise = gatewaySvc
                .createResourceWithParams("/em/api/transaction/exercise/:id/status", { id: exerciseId });
            return updatePromise.update([status]).$promise;
        };

        vm.saveExercise = function(exercise) {
            var savePromise = gatewaySvc.createResource("/em/api/transaction/exercise");
            return savePromise.set(exercise).$promise;
        };

        vm.updateExercise = function(exerciseId, exercise) {
            var updatePromise = gatewaySvc
                .createResourceWithParams("/em/api/transaction/exercise/:id", { id: exerciseId });
            return updatePromise.update(exercise).$promise;
        };

        vm.recalculateAndSavePromise = function (exerciseId, exercise) {
            var recalculatePromise = gatewaySvc.createResourceWithParams("/em/api/transaction/exercise/:id/recalculateandsave", { id: exerciseId });
            return recalculatePromise.update(exercise).$promise;
        };

        vm.deleteExercise = function(exerciseId) {
            var deletePromise = gatewaySvc
                .createResourceWithParams("/em/api/transaction/exercise/:id", { id: exerciseId });
            return deletePromise.delete().$promise;
        };

        vm.getPaymentOptions = function(planId) {
            var paymentOptionsResource = gatewaySvc
                .createResourceWithParams("/em/api/plan/detail/:id/ExercisePaymentShareElections", { id: planId });
            return paymentOptionsResource.query().$promise;
        };

        vm.getEquityholderDetails = function(equityholderId) {
            var equityholderResource = gatewaySvc
                .createResourceWithParams("/em/api/equityholder/:id", { id: equityholderId, asOfDate: new Date() });
            return equityholderResource.query().$promise;
        };

        vm.getGrantDetails = function(awardId) {
            var grantPromise = gatewaySvc.createResourceWithParams("/em/api/award/options/:id", { id: awardId });
            return grantPromise.query().$promise;
        };

        vm.getBrokerSettingDetails = function (brokerId) {
            var brokerPromise = gatewaySvc.createResourceWithParams("/em/api/broker/companybroker/:id", { id: brokerId });
            return brokerPromise.query().$promise;
        };

        vm.getBrokerDetails = function (brokerId) {
            var brokerPromise = gatewaySvc.createResourceWithParams("/em/api/broker/:id", { id: brokerId });
            return brokerPromise.query().$promise;
        };

        vm.createTaxItemPromise = function(exerciseId, taxItem) {
            var createTaxItemPromise = gatewaySvc
                .createResourceWithParams("/em/api/transaction/exercise/:id/tax", { id: exerciseId });
            return createTaxItemPromise.set(taxItem).$promise;
        };

        vm.deleteTaxItemPromise = function(exerciseId, taxItemSeqNo) {
            var deleteTaxItemPromise = gatewaySvc
                .createResourceWithParams("/em/api/transaction/exercise/:id/tax/:seqno",
                {
                    id: exerciseId,
                    seqno: taxItemSeqNo
                });
            return deleteTaxItemPromise.delete().$promise;
        };

        vm.relaodTaxItemsPromise = function(exerciseId) {
            var taxItemsPromise = gatewaySvc
                .createResourceWithParams("/em/api/transaction/exercise/:id/tax", { id: exerciseId });
            return taxItemsPromise.query().$promise;
        };

        vm.getSecurityTransactionsList = function (pageSize, pageNum, filters, sort) {
            var transactionListResource = gatewaySvc
                .createResourceWithParams("/em/api/transaction/securitytransactions",
                { page: pageNum, pageSize: pageSize, filters: filters, sort: sort });
            return transactionListResource.query().$promise;
        };

        vm.getsecurityTransactionDetails = function(transactionId) {
            var detailsResource = gatewaySvc
                .createResourceWithParams("/em/api/transaction/securitytransactions/:id", { id: transactionId });
            return detailsResource.query().$promise;
        };

        vm.saveSecurityTransaction = function(transaction, transactionId) {
            var saveResource = gatewaySvc
                .createResourceWithParams("/em/api/transaction/securitytransactions/:id", { id: transactionId });
            return saveResource.update(transaction).$promise;
        };

        vm.createSecurityTransaction = function(transaction) {
            var createResource = gatewaySvc.createResource("/em/api/transaction/securitytransactions");
            return createResource.set(transaction).$promise;
        };

        vm.deleteSecurityTransaction = function(transactionIds) {
            var deleteResource = gatewaySvc.createResourceWithParams("/em/api/transaction/securitytransactions", {deletionIds: transactionIds});
            return deleteResource.delete().$promise;
        };

        vm.cancelSecurityTransaction = function(transactionIds, cancellationDate) {
            var cancelResource = gatewaySvc.createResourceWithParams("/em/api/transaction/securitytransactions/cancel", { cancelIds: transactionIds, cancellationDate: cancellationDate });
            return cancelResource.delete().$promise;
        };
        
        vm.uncancelSecurityTransaction = function(transactionIds) {
            var uncancelResource = gatewaySvc.createResourceWithParams("/em/api/transaction/securitytransactions/uncancel", { uncancelIds: transactionIds });
            return uncancelResource.update().$promise;
        };

        vm.repurchaseShares = function(transactionId, repurchaseDetails) {
            var repurchaseResource = gatewaySvc
                .createResourceWithParams("/em/api/transaction/securitytransactions/:id/repurchase",
                { id: transactionId });
            return repurchaseResource.set(repurchaseDetails).$promise;
        };

        vm.transferShares = function(transactionId, transfer) {
            var transferResource = gatewaySvc
                .createResourceWithParams("/em/api/transaction/securitytransactions/:id/transfer",
                { id: transactionId });
            return transferResource.set(transfer).$promise;
        };

        vm.getFilteredSecurityTransaction = function (pageSize, filters) {
            var transactionsResource = gatewaySvc.createResourceWithParams("/em/api/transaction/securitytransactions",
            { page: 1, pageSize: pageSize, filters: JSON.stringify(filters) });
            return transactionsResource.query().$promise;
        };

        vm.getSecurities = function() {
            var securityResource = gatewaySvc.createResource("/em/api/securities");
            return securityResource.query().$promise;
        };

        // RS event list and detail
        vm.getRSAward = function (grantId) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/award/rs/:id', { id: grantId });
            var grantPromise = apiResource.query().$promise;
            return grantPromise;
        };

        vm.getRestrictedAwardEvents = function (pageSize, page, filters, sort) {
            if (sort == null) {
                sort = {
                    sortColumn: "EXERCISEDATE",
                    sortDescending: true
                };
            }
            var getResource = gatewaySvc.createResourceWithParams("/em/api/transaction/rsevents", { pageSize: pageSize, page: page, filters: filters, sort: sort });
            return getResource.query().$promise;
        };

        vm.getRestrictedAwardEvent = function(id) {
            var getResource = gatewaySvc.createResourceWithParams("/em/api/transaction/rsevents/:id", { id: id });
            return getResource.query().$promise;
        };

        vm.getPiuRepurchaseEvent  = id => {
            const getResource = gatewaySvc.createResourceWithParams("/em/api/transaction/piurepurchases/:id", { id: id });
            return getResource.query().$promise;
        }

        vm.updateRestrictedAwardEvent = function(id, taxDto) {
            var updateResource = gatewaySvc.createResourceWithParams("/em/api/transaction/rsevents/:id", { id: id });
            return updateResource.update(taxDto).$promise;
        };

        vm.updatePiuRepurchaseEvent = (id, piuRepurchaseEventDto) => {
            const updateResource = gatewaySvc.createResourceWithParams("/em/api/transaction/piurepurchases/:id", { id: id });
            return updateResource.update(piuRepurchaseEventDto).$promise;
        }

        vm.addTaxItemToRSEvent = function(id, newTaxDto) {
            var postResource = gatewaySvc.createResourceWithParams("/em/api/transaction/rsevents/:id/tax", { id: id });
            return postResource.set(newTaxDto).$promise;
        };

        vm.reloadTaxesForRSEvent = function(id) {
            var getResource = gatewaySvc.createResourceWithParams("/em/api/transaction/rsevents/:id/tax", { id: id });
            return getResource.query().$promise;
        };

        vm.deleteTaxesForRSEvent = function(id, seqno) {
            var delResource = gatewaySvc.createResourceWithParams("/em/api/transaction/rsevents/:id/tax/:seqno", { id: id, seqno: seqno });
            return delResource.delete().$promise;
        };

        vm.deleteTaxableEvents = function(eventId) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/transaction/rsevents/delete/:id', { id: eventId });
            var deletePromise = apiResource.delete().$promise;
            return deletePromise;
        };

        vm.deletePiuRepurchase = function(eventId) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/transaction/piurepurchases/delete/:id', { id: eventId });
            var deletePromise = apiResource.delete().$promise;
            return deletePromise;
        };

        vm.getPerfAward = function (grantId) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/award/perfrs/:id', { id: grantId });
            var grantPromise = apiResource.query().$promise;
            return grantPromise;
        };

        vm.getWarrants = function () {
            var warrantsResource = gatewaySvc.createResource("/em/api/transaction/warrants");
            return warrantsResource.query().$promise;
        };

        vm.getWarrant = function (id) {
            var warrantResource = gatewaySvc.createResourceWithParams("/em/api/transaction/warrants/:id", { id: id });
            return warrantResource.query().$promise;
        };

        vm.deleteWarrant = function (id) {
            var deleteResource = gatewaySvc.createResourceWithParams("/em/api/transaction/warrants/:id", { id: id });
            return deleteResource.delete().$promise;
        };

        vm.createWarrant = function (warrant) {
            var createResource = gatewaySvc.createResource("/em/api/transaction/warrants");
            return createResource.set(warrant).$promise;
        };

        vm.saveWarrant = function (warrant, id) {
            var saveResource = gatewaySvc.createResourceWithParams("/em/api/transaction/warrants/:id", { id: id });
            return saveResource.update(warrant).$promise;
        };

        vm.exerciseWarrant = function(warrant, id) {
            var exerciseResource = gatewaySvc
                .createResourceWithParams("/em/api/transaction/warrants/:id/exercise", { id: id });
            return exerciseResource.set(warrant).$promise;
        };

        vm.getMarketPrice = function (asOfDate, stockOptionPlanId, grantType, priceType) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/securities/detail/marketprice', { asOfDate: asOfDate, stockOptionPlanId: stockOptionPlanId, grantType: grantType, priceType: priceType }, false);
            var promise = apiResource.query().$promise;
            return promise;
        };

        vm.getSecurityListPromise = function () {
            var securityListResource = gatewaySvc.createResource('/EM/api/securities');
            var deferredValue = $q.defer();
            var actualPromise = securityListResource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        };

        vm.getGrant = function (grantId) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/award/options/:id', { id: grantId });
            var grantPromise = apiResource.query().$promise;
            return grantPromise;
        };

        vm.getPerformanceGrant = function (grantId) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/award/perfoptions/:id', { id: grantId });
            var grantPromise = apiResource.query().$promise;
            return grantPromise;
        };

        vm.getPerformanceAward = function (grantId) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/award/perfrs/:id', { id: grantId });
            var grantPromise = apiResource.query().$promise;
            return grantPromise;
        };

        vm.getTaxItems = function() {
            var taxItemsPromise = gatewaySvc.createResource('/EM/api/tax/items');
            return taxItemsPromise.query().$promise;
        };

        vm.getSeedCapOptions = function () {
            var optionsResource = gatewaySvc.createResource("/em/api/seedcapital/options");
            return optionsResource.query().$promise;
        };

        vm.getLongSharesListPromise = function () {
            var longsharesResource = gatewaySvc.createResource("/em/api/transaction/longshares");
            return longsharesResource.query().$promise;
        };

        vm.getLongSharesLotDetails = function (id) {
            var longsharesResource = gatewaySvc.createResourceWithParams("/em/api/transaction/longshares/:id", { id: id });
            return longsharesResource.query().$promise;
        };

        vm.getLongSharesTransactions = function (id) {
            var longsharesResource = gatewaySvc.createResourceWithParams("/em/api/transaction/longsharestransactions", { id: id });
            return longsharesResource.query().$promise;
        };

        vm.getMaretCloseWithOffset = () => {
            const promise = gatewaySvc.createResource("/em/api/transaction/longshares/marketclosewithoffset");
            return promise.query().$promise;
        };

        vm.deleteLots = function (lotId) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/transaction/longshares/:id', { id: lotId });
            var deletePromise = apiResource.delete().$promise;
            return deletePromise;
        };

        vm.createSharesDepositRequest = function (lotIds) {
            var sharesDepositPromise = gatewaySvc.createResource('/em/api/transaction/longshares/sharesdeposit');
            return sharesDepositPromise.set(angular.toJson(lotIds)).$promise;
        };

        vm.createLot = function (equityHolderId, sourceId, sourceEvent) {
            var createLotPromise = gatewaySvc.createResourceWithParams("/em/api/longshares/lot", { equityholderId: equityHolderId, sourceId: sourceId, sourceEvent: sourceEvent });
            return createLotPromise.set().$promise;
        };

        this.getLongSharesForEquityHolderPromise = function (equityHolderId, statusFilter) {
            var params: {equityHolderId: number, statusFilters?: string} = {
                equityHolderId: equityHolderId
            };

            if (typeof statusFilter !== "undefined" || statusFilter !== null) {
                params.statusFilters = JSON.stringify(statusFilter);
            }

            var lsResource = gatewaySvc.createResourceWithParams("/em/api/transaction/equityholder/:equityHolderId/longshares", params);
            return lsResource.query().$promise;
        };

        this.createManualLsTransactionPromise = function (request) {
            var resource = gatewaySvc.createResource("/em/api/transaction/longshares/createsale");
            return resource.set(request).$promise;
        };
    }
})();
