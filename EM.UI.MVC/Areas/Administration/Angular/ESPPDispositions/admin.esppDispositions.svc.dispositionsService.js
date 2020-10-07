(function () {
    angular.module("admin.esppDispositions").service("adminEsppDispositionsService", svcFn);

    svcFn.$inject = ["adminEsppDispositionsGateway", "$q"];

    function svcFn(adminEsppDispositionsGateway, $q) {
        var me = this;
        me.gateway = adminEsppDispositionsGateway;
        me.esppDispositionDetail = {};
        me.esppDispositionDetail.dispositionPurchaseLots = [];
        me.validationContext = {};
        me.isLoading = true; // spinner
        me.eqhCodeVisible = true;
        me.responseAsByteArray = true;
        
        me.validationContext.isValid = function () {
            return me.validationContext.dispositionDetailForm;
        }

        me.getDispositionDetail = function (id) {
            return me.gateway.getDispositionDetailPromise(id);
            
        }

        me.getDispositionLots = function (eqhId, dispositionDt, dispositionId) {
            return me.gateway.getDispositionLotsPromise(eqhId, dispositionDt, dispositionId);
        }
        
        me.getEsppDispositions = function (pageSize, pageNum, filters, sort) {
            return me.gateway.getEsppDispositionsPromise(pageSize, pageNum, filters, sort);
        }

        me.getparticipantList = function (searchTerm) {
            if (searchTerm === undefined) {
                searchTerm = "";
            }
            var participantListPromise = me.gateway.getparticipantsPromise(searchTerm);
            return participantListPromise;
        }

        me.getParticipant = function (equityHolderId, asOfDate) {
            var getParticipantPromise = me.gateway.getParticipant(equityHolderId, asOfDate);
            return getParticipantPromise;
        }

        me.createEsppDisposition = function (disposition) {
            var createPromise = me.gateway.createDisposition(disposition);
            return createPromise;
        }

        me.updateEsppDisposition = function (disposition, dispositionId) {
            var updatePromise = me.gateway.updateDisposition(disposition, dispositionId);
            return updatePromise;
        }

        me.deleteDisposition = function (dispositionId) {
            var deletePromise = me.gateway.deleteDisposition(dispositionId);
            return deletePromise;
        }

        me.initDispositionDetail = function (dispositionId) { 
            var promises = {};
            promises.dispositionDetail = me.getDispositionDetail(dispositionId);
            $q.all(promises)
                .then(function (results) {
                    
                    me.esppDispositionDetail = results.dispositionDetail.data;
                    me.esppDispositionDetail.dispositionPurchaseLots.forEach(function (lot) {
                        lot.isSharesSoldDisabled = lot.sharesAvailableToSell === 0 && !lot.lotShares;
                    });
                    me.esppDispositionDetail.dispositionDate = new Date(me.esppDispositionDetail.dispositionDate);
                    me.esppDispositionDetail.totalFees = me.esppDispositionDetail.brokerFees +
                        me.esppDispositionDetail.commission +
                        me.esppDispositionDetail.secFee +
                        me.esppDispositionDetail.shippingAndHandling +
                        me.esppDispositionDetail.transactionFees;

                    me.calculateTotals();
                    me.latestEqhCodeBuffer = angular.isDefined(me.esppDispositionDetail.equityHolder.equityHolderCode) ? me.esppDispositionDetail.equityHolder.equityHolderCode : "";
                    me.concealEqhCode();
                });
        };

        me.concealEqhCode = function () {
            me.eqhCodeBuffer = "**********";
            if (angular.isDefined(me.latestEqhCodeBuffer)) {
                me.esppDispositionDetail.equityHolder.equityHolderCode = me.latestEqhCodeBuffer;
            }
            if (!me.eqhCodeVisible) {
                me.latestEqhCodeBuffer = me.eqhCodeBuffer;
            }
        }

        me.revealEqhCode = function () {
            me.latestEqhCodeBuffer = !me.eqhCodeVisible ? me.esppDispositionDetail.equityHolder.equityHolderCode : me.eqhCodeBuffer;
            me.eqhCodeVisible = !me.eqhCodeVisible;
        }

        me.calculateTotals = function () {
            var sumLotShares = 0;
            var sumOI = 0;
            var sumCG = 0;
            var dec = 0;
            var num = 0;
            for (var i = 0; i < me.esppDispositionDetail.dispositionPurchaseLots.length; i++) {
                var lot = me.esppDispositionDetail.dispositionPurchaseLots[i];
                if (!isNaN(lot.lotShares) && lot.lotShares != "") {
                    if (sumLotShares > 0) {
                        num = sumLotShares;
                    }
                    else {
                        num =  lot.lotShares;
                    }
                    dec = me.getdecimalplaces(num);
                    dec = Math.max(dec, lot.sharePrecision);
                    sumLotShares += lot.lotShares;
                    sumLotShares = round(sumLotShares, dec);
                    sumLotShares = Number(sumLotShares);
                }
                if (!isNaN(lot.ordinaryIncome)) { sumOI += lot.ordinaryIncome; }
                if (!isNaN(lot.capitalGain)) { sumCG += lot.capitalGain; }
            }
            me.esppDispositionDetail.totalLotShares = sumLotShares;
            me.esppDispositionDetail.totalOrdinaryIncome = sumOI;
            me.esppDispositionDetail.totalCapitalGain = sumCG;
        }
        me.getdecimalplaces = function (a) {
            return (a != Math.floor(a)) ? (a.toString()).split('.')[1].length : 0;
        }
        //round a number to fixed decimal places
        function round(value, decimals) {
            return Number(Math.round(value + 'e' + decimals) + 'e-' + decimals).toFixed(decimals);
        }        
    }
})();