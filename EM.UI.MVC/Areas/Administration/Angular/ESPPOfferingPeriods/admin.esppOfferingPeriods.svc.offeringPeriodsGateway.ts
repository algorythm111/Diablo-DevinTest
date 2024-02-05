(function() {
    angular.module("admin.esppOfferingPeriods").service("adminEsppOfferingPeriodsGateway", svcFn);

    svcFn.$inject = ["gatewaySvc", "$q"];

    function svcFn(gatewaySvc, $q) {
        var me = this;
        me.getEsppOfferingPeriods = function() {
            var resource = gatewaySvc.createResource("/em/api/espp/offeringperiods");
            return resource.query().$promise;
        }

        //Getting previous offering periods for the offering period selected.
        me.getPreviousOfferingPeriods = function (offeringPeriodId) {
            var resource = gatewaySvc.createResourceWithParams("/em/api/espp/offeringperiods/:offeringPeriodId/activate", { offeringPeriodId: offeringPeriodId });
            return resource.query().$promise;
        };

        me.generatePreviewActivationResults = function(inFromOpId, inActivateOpId, inRollFwdType, inInclude, inWithdraw) {
            var resource = gatewaySvc.createResourceWithParams("/em/api/espp/offeringperiods/activationresults",
                {
                    inFromOpId: inFromOpId, inActivateOpId: inActivateOpId, inRollFwdType: inRollFwdType,
                    inInclude: inInclude, inWithdraw: inWithdraw, pageSize: null, pageNum: null

                });
            return resource.query().$promise;
        }

        me.generateActivationRefundResults = function (inFromOpId, inActivateOpId, inRollFwdType, inInclude, inWithdraw) {
            var resource = gatewaySvc.createResourceWithParams("/em/api/espp/offeringperiods/activationrefundresult",
                {
                    inFromOpId: inFromOpId, inActivateOpId: inActivateOpId, inRollFwdType: inRollFwdType,
                    inInclude: inInclude, inWithdraw: inWithdraw, pageSize: null, pageNum: null

                });
            return resource.query().$promise;
        }


        me.saveActivationResults = function (inFromOpId, inActivateOpId, inRollFwdType, inInclude, inWithdraw) {
            var resource = gatewaySvc
                .createResourceWithParams("/em/api/espp/offeringperiods/activate",
                    {
                        inFromOpId: inFromOpId, inActivateOpId: inActivateOpId, inRollFwdType: inRollFwdType,
                        inInclude: inInclude, inWithdraw: inWithdraw

                    });
            return resource.set().$promise;
        }

        me.deleteActivation = function (offeringPeriodId) {
            var resource = gatewaySvc
                .createResourceWithParams("/em/api/espp/offeringperiods/:offeringPeriodId/activate", { offeringPeriodId: offeringPeriodId });
            return resource.delete().$promise;
        }

        me.setGrantDateMV = function (offeringPeriodId) {
            var resource = gatewaySvc
                .createResourceWithParams("/em/api/espp/offeringperiods/:offeringPeriodId/setGrantDateFMV", { offeringPeriodId: offeringPeriodId });
            return resource.update().$promise;
        }

        me.updateResidualSettingToPlan = function (offeringPeriodId) {
            var resource = gatewaySvc
                .createResourceWithParams("/em/api/espp/offeringperiods/:offeringPeriodId/updateResidualSettingToPlan", { offeringPeriodId: offeringPeriodId });
            return resource.update().$promise;
        }

        me.getOfferingPeriodDetail = function (id) {
            var resource = gatewaySvc
                .createResourceWithParams("/em/api/espp/offeringperiods/:offeringPeriodId", { offeringPeriodId: id });
            return resource.query().$promise;
        }

        me.createAnOfferingPeriod = function (model) {
            var resource = gatewaySvc.createResourceWithParams("/em/api/espp/offeringperiods");
            return resource.set(model).$promise;
        }

        me.saveOfferingPeriod = function (offeringPeriodId, model) {
            var resource = gatewaySvc
                .createResourceWithParams("/em/api/espp/offeringperiods/:offeringPeriodId", { offeringPeriodId: offeringPeriodId });
            return resource.update(model).$promise;
        }

        me.deleteOfferingPeriod = function (offeringPeriodId) {
            var resource = gatewaySvc
                .createResourceWithParams("/em/api/espp/offeringperiods/:offeringPeriodId", { offeringPeriodId: offeringPeriodId });
            return resource.delete().$promise;
        }

        me.getMarketPrice = function (asOfDate, esppPlanId, priceType) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/securities/detail/marketpriceforESPP', { asOfDate: asOfDate, esppPlanId: esppPlanId, priceType: priceType }, false);
            var marketPricePromise = apiResource.query().$promise;
            return marketPricePromise;
        };

        me.getMarketPriceAsForNonESPP = function (asOfDate, stockOptionPlanId, grantType, priceType) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/securities/detail/marketprice', { asOfDate: asOfDate, stockOptionPlanId: stockOptionPlanId, grantType: grantType, priceType: priceType }, false);
            var marketPricePromise = apiResource.query().$promise;
            return marketPricePromise;
        };


        //Getting all ESPP plans for the company and not by security. So securityID is passed as 0. Used to populate the plan level settings.
        me.getEsppPlans = function () {
            var resource = gatewaySvc.createResourceWithParams('/EM/api/espp/planslistbysecurity/:securityId', { securityId: 0 });
            return resource.query().$promise;
        };


        // enrollment periods
        me.getEnrollmentPeriods = function(id) {
            var resource = gatewaySvc
                .createResourceWithParams("/em/api/espp/offeringperiods/:offeringPeriodId/enrollmentperiods", { offeringPeriodId: id });
            return resource.query().$promise;
        }

        me.createEnrollmentPeriod = function(offeringPeriodId, model) {
            var resource = gatewaySvc
                .createResourceWithParams("/em/api/espp/offeringperiods/:offeringPeriodId/enrollmentperiods",
                    { offeringPeriodId: offeringPeriodId });
            return resource.set(model).$promise;
        }

        me.updateEnrollmentPeriod = function(offeringPeriodId, enrollmentPeriodId, model) {
            var resource = gatewaySvc
                .createResourceWithParams("/em/api/espp/offeringperiods/:offeringPeriodId/enrollmentperiods/:enrollmentPeriodId", { offeringPeriodId: offeringPeriodId, enrollmentPeriodId: enrollmentPeriodId });
            return resource.update(model).$promise;
        }

        me.getlookupListByCategoryId = function (lookupCategoryId) {
            var promise = gatewaySvc.createResourceWithParams("/em/api/lookup/esppcategory/:id", { id: lookupCategoryId });
            return promise.query().$promise;
        }

        me.deleteEnrollmentPeriod = function (offeringPeriodId, enrollmentPeriodId) {
            var resource = gatewaySvc
                .createResourceWithParams("/em/api/espp/offeringperiods/:offeringPeriodId/enrollmentperiods/:enrollmentPeriodId", {offeringPeriodId: offeringPeriodId, enrollmentPeriodId: enrollmentPeriodId});
            return resource.delete().$promise;
        }

        me.getEligibilityList = function (offeringPeriodId, pageSize, pageNum, filters, sort) {
            var resource = gatewaySvc
                .createResourceWithParams("/em/api/espp/offeringperiods/:offeringPeriodId/esppeligibility",
                    { offeringPeriodId: offeringPeriodId, pageNum: pageNum, pageSize: pageSize, filters: filters, sort: sort });
            return resource.query().$promise;
        }

        me.getEligiblity = function(eligibilityId) {
            var resource = gatewaySvc
                .createResourceWithParams("/em/api/espp/offeringperiods/esppeligibility/:eligibilityId",
                    { eligibilityId: eligibilityId });
            return resource.query().$promise;
        }
        me.getEligibilityOptions = function () {
            var resource = gatewaySvc.createResource("/em/api/espp/eligibilityoptions");
            var deferredValue = $q.defer();
            var actualPromise = resource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        }

        me.createEligiblity = function(model) {
            var resource = gatewaySvc.createResourceWithParams("/em/api/espp/offeringperiods/esppeligibility");
            return resource.set(model).$promise;
        }

        me.updateEligiblity = function (model, eligibilityId) {
            var resource = gatewaySvc.createResourceWithParams("/em/api/espp/offeringperiods/esppeligibility/:eligibilityId",
                { eligibilityId: eligibilityId });
            return resource.update(model).$promise;
        }

        me.deleteEligiblity = function (eligibilityId) {
            var resource = gatewaySvc.createResourceWithParams("/em/api/espp/offeringperiods/esppeligibility/:eligibilityId",
                { eligibilityId: eligibilityId });
            return resource.delete().$promise;
        }

        me.getparticipantsPromiseOld = function (searchTerm) {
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
            promise.then(function (resp) {
                defer.resolve(resp.data);
            });
            promise.catch(function (resp) {
                defer.reject(resp);
            });
            return defer.promise;
        }

        me.getparticipantsPromise = function (searchTerm, offeringPeriodId, enrollmentPeriodId) {
            var participantResource = gatewaySvc
                .createResourceWithParams("/em/api/espp/offeringperiods/:offeringPeriodId/enrollments/participantlist" ,
                    {
                        offeringPeriodId: offeringPeriodId,
                        enrollmentPeriodId: enrollmentPeriodId,
                        searchTerm: searchTerm
                    });
            var defer = $q.defer();
            var promise = participantResource.query().$promise;
            promise.then(function (resp) {
                defer.resolve(resp.data);
            });
            promise.catch(function (resp) {
                defer.reject(resp);
            });
            return defer.promise;
        }

        me.getEligibilityParticipantsPromise = function (searchTerm, enrollmentPeriodId) {
            var participantResource = gatewaySvc
                .createResourceWithParams("/em/api/espp/offeringperiods/:enrollmentPeriodId/esppeligibility/participantlist",
                    {
                        enrollmentPeriodId: enrollmentPeriodId,
                        searchTerm: searchTerm
                    });
            var defer = $q.defer();
            var promise = participantResource.query().$promise;
            promise.then(function (resp) {
                defer.resolve(resp.data);
            });
            promise.catch(function (resp) {
                defer.reject(resp);
            });
            return defer.promise;
        }


        me.getContributionsParticipantsPromise = function (searchTerm, offeringPeriodId, purchasePeriodId) {
            var participantResource = gatewaySvc
                .createResourceWithParams("/em/api/espp/offeringperiods/:offeringPeriodId/purchaseperiods/:purchasePeriodId/contributions/participantslist",
                    {
                        offeringPeriodId: offeringPeriodId,
                        purchasePeriodId: purchasePeriodId,
                        searchTerm: searchTerm,
                        pageNum: 1,
                        pageSize: 10
                    });
            var defer = $q.defer();
            var promise = participantResource.query().$promise;
            promise.then(function (resp) {
                defer.resolve(resp.data);
            });
            promise.catch(function (resp) {
                defer.reject(resp);
            });
            return defer.promise;
        }
        me.getParticipant = function (equityHolderId, asOfDate) {
            var getParticipantResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id', { id: equityHolderId, asOfDate: asOfDate }, false);
            return getParticipantResource.query().$promise;
        }

        me.getEnrollments = function (offeringPeriodId, pageSize, pageNum, filters, sort, enrollmentId) {
            var resource = gatewaySvc
                .createResourceWithParams('/em/api/espp/offeringperiods/:offeringPeriodId/enrollments',
                    { offeringPeriodId: offeringPeriodId, pageNum: pageNum, pageSize: pageSize, filters: filters, sort: sort, enrollmentId: enrollmentId });
            return resource.query().$promise;
        }
        me.getEnrollmentHistory = function (offeringPeriodId, pageSize, pageNum, filters, sort, enrollmentId) {
            var resource = gatewaySvc
                .createResourceWithParams('/em/api/espp/offeringperiods/:offeringPeriodId/enrollments/:enrollmentId/history',
                    { offeringPeriodId: offeringPeriodId, enrollmentId: enrollmentId, pageNum: pageNum, pageSize: pageSize, filters: filters, sort: sort });
            return resource.query().$promise;
        }
        me.getEnrollmentslist = function (offeringPeriodId, pageSize, pageNum, filters, sort, enrollmentId) {
            var resource = gatewaySvc
                .createResourceWithParams('/em/api/espp/offeringperiods/:offeringPeriodId/enrollmentslist',
                    { offeringPeriodId: offeringPeriodId, pageNum: pageNum, pageSize: pageSize, filters: filters, sort: sort, enrollmentId: enrollmentId });
            return resource.query().$promise;
        }
        me.createEnrollment = function(offeringPeriodId, model) {
            var resource = gatewaySvc
                .createResourceWithParams('/em/api/espp/offeringperiods/:offeringPeriodId/enrollments',
                    { offeringPeriodId: offeringPeriodId });
            return resource.set(model).$promise;
        }

        me.checkForOverlappingOPs = function (offeringPeriodId, enrollmentPeriodId, equityHolderId) {
            var resource = gatewaySvc
                .createResourceWithParams('/em/api/espp/offeringperiods/:offeringPeriodId/enrollments',
                    { offeringPeriodId: offeringPeriodId, enrollmentPeriodId: enrollmentPeriodId, equityHolderId: equityHolderId });
            return resource.query().$promise;
        }

        me.deleteEnrollment = function (offeringPeriodId,enrollmentId) {
            var resource = gatewaySvc.createResourceWithParams("/em/api/espp/offeringperiods/:offeringPeriodId/enrollments",
                {offeringPeriodId: offeringPeriodId, enrollmentId: enrollmentId });
            return resource.delete().$promise;
        }

        me.deleteEnrollments = function (enrollmentIds) {
            var resource = gatewaySvc.createResourceWithParams("/em/api/espp/offeringperiods/delete/enrollments");
            return resource.set(enrollmentIds).$promise;
        }

        me.createMidCycleElection = function (offeringPeriodId, enrollmentId, model, type, isDateChanged) {
            var resource = gatewaySvc
                .createResourceWithParams('/em/api/espp/offeringperiods/:offeringPeriodId/enrollments/:enrollmentId/midcycleelection',
                    { offeringPeriodId: offeringPeriodId, enrollmentId: enrollmentId, type: type, isDateChanged: isDateChanged });
            return resource.set(model).$promise;
        }

        me.getPurchasePeriods = function (offeringPeriodId) {
            var resource = gatewaySvc.createResourceWithParams('/em/api/espp/offeringperiods/:offeringPeriodId/purchaseperiods', { offeringPeriodId: offeringPeriodId });
            return resource.query().$promise;
        }

        me.getPurchasePeriod = function (offeringPeriodId, purchasePeriodId) {
            var resource = gatewaySvc.createResourceWithParams('/em/api/espp/offeringperiods/:offeringPeriodId/purchaseperiods/:purchasePeriodId', { offeringPeriodId: offeringPeriodId, purchasePeriodId: purchasePeriodId });
            return resource.query().$promise;
        }

        me.savePurchasePeriod = function (offeringPeriodId, purchasePeriodId, model) {
            var resource = gatewaySvc.createResourceWithParams('/em/api/espp/offeringperiods/:offeringPeriodId/purchaseperiods/:purchasePeriodId', { offeringPeriodId: offeringPeriodId, purchasePeriodId: purchasePeriodId });
            return resource.update(model).$promise;
        }
        me.saveEnrollmentResidualHandling = function (offeringPeriodId, model) {
            var resource = gatewaySvc.createResourceWithParams('/em/api/espp/offeringperiods/:offeringPeriodId/enrollments', { offeringPeriodId: offeringPeriodId });
            return resource.update(model).$promise;
        }


        me.deleteMidCycleElection = function (offeringPeriodId, enrollmentId, electionDate, electionType) {
            var resource = gatewaySvc
                .createResourceWithParams('/em/api/espp/offeringperiods/:offeringPeriodId/enrollments/:enrollmentId/midcycleelection',
                    { offeringPeriodId: offeringPeriodId, enrollmentId: enrollmentId, electionDate: electionDate, electionType: electionType });
            return resource.delete().$promise;
        }

        me.getContributions = function (offeringPeriodId, purchasePeriodId, pageSize, pageNum, filters, sort) {
            var resource = gatewaySvc.createResourceWithParams('/em/api/espp/offeringperiods/:offeringPeriodId/purchaseperiods/:purchasePeriodId/contributions',
                { offeringPeriodId: offeringPeriodId, purchasePeriodId: purchasePeriodId, pageNum: pageNum, pageSize: pageSize, filters: filters, sort: sort });
            return resource.query().$promise;
        }

        me.deleteContribution = function (offeringPeriodId, purchasePeriodId, contributionId) {
            var resource = gatewaySvc.createResourceWithParams('/em/api/espp/offeringperiods/:offeringPeriodId/purchaseperiods/:purchasePeriodId/contributions/:contributionId',
                { offeringPeriodId: offeringPeriodId, purchasePeriodId: purchasePeriodId, contributionId: contributionId});
            return resource.delete().$promise;
        }

        me.deleteAllContributions = function (purchasePeriodId) {
            var resource = gatewaySvc
                .createResourceWithParams('/em/api/espp/offeringperiods/purchaseperiods/:purchasePeriodId/allcontributions',
                    { purchasePeriodId: purchasePeriodId });
            return resource.delete().$promise;
        }

        me.createOrUpdateContribution = function (offeringPeriodId, purchasePeriodId, model) {
            var resource = gatewaySvc.createResourceWithParams('/em/api/espp/offeringperiods/:offeringPeriodId/purchaseperiods/:purchasePeriodId/contributions',
                { offeringPeriodId: offeringPeriodId, purchasePeriodId: purchasePeriodId });
            return resource.set(model).$promise;
        }

        me.getPurchases = function(offeringPeriodId, purchasePeriodId, includetemptable, pageSize, pageNum, filters, sort) {
            var resource = gatewaySvc.createResourceWithParams('/em/api/espp/offeringperiods/:offeringPeriodId/purchaseperiods/:purchasePeriodId/purchases',
                { offeringPeriodId: offeringPeriodId, purchasePeriodId: purchasePeriodId, includetemptable: includetemptable, pageNum: pageNum, pageSize: pageSize, filters: filters, sort: sort });
            return resource.query().$promise;
        }

        me.getSharesAvailable = function (offeringPeriodId, purchasePeriodId, esppPlanId, purchaseDate) {
            var resource = gatewaySvc.createResourceWithParams('/em/api/espp/offeringperiods/:offeringPeriodId/purchaseperiods/:purchasePeriodId/purchases/validatesharesavailable',
                { offeringPeriodId: offeringPeriodId, purchasePeriodId: purchasePeriodId, esppPlanId: esppPlanId, purchaseDate: purchaseDate }, false);
            return resource.query().$promise;;
        };

        me.residualsUsedInNextPurchase = function (purchasePeriodId) {
            var resource = gatewaySvc.createResourceWithParams('/em/api/espp/offeringperiods/purchaseperiods/:purchasePeriodId/purchases/areResidualsUsedInNextPurchase',
                { purchasePeriodId: purchasePeriodId }, false);
            return resource.query().$promise;
        };


        me.getFiscalCalendarYear = function (offeringPeriodId, purchaseDate) {
            var resource = gatewaySvc.createResourceWithParams('/em/api/espp/offeringperiods/:offeringPeriodId/purchases/validateFiscalCalendarYear',
                { offeringPeriodId: offeringPeriodId, purchaseDate: purchaseDate }, false);
            return resource.query().$promise;;
        };

        me.getEquityHolderForPurchases = function (purchasePeriodId) {

            var resource = gatewaySvc
                .createResourceWithParams('/em/api/equityholder/purchaseperiods/:purchasePeriodId/esppparticipantsforpurchases', { purchasePeriodId: purchasePeriodId });
            return resource.query().$promise;
        }

        me.createOrUpdatePurchases = function (planId, offeringPeriodId, purchasePeriodId, purchaseDate, purchasePrice, isTrial, eIds, settlementDate) {
            var resource = gatewaySvc
                .createResourceWithParams('/em/api/espp/offeringperiods/:offeringPeriodId/purchaseperiods/:purchasePeriodId/purchases',
                    {
                        planId: planId, offeringPeriodId: offeringPeriodId, purchasePeriodId: purchasePeriodId, purchaseDate: purchaseDate,
                        purchasePrice: purchasePrice, isTrial: isTrial, settlementDate: settlementDate
                    });
            return resource.set(eIds).$promise;
        }

        me.PreviewPurchases = function (planId, offeringPeriodId, purchasePeriodId, purchaseDate, purchasePrice, isTrial, settlementDate, availableForSaleDate, pageSize, pageNum) {
            var resource = gatewaySvc
                .createResourceWithParams('/em/api/espp/offeringperiods/:offeringPeriodId/purchaseperiods/:purchasePeriodId/previewpurchases',
                    {
                        planId: planId, offeringPeriodId: offeringPeriodId, purchasePeriodId: purchasePeriodId, purchaseDate: purchaseDate,
                        purchasePrice: purchasePrice, isTrial: isTrial, settlementDate: settlementDate, availableForSaleDate: availableForSaleDate, pageSize: pageSize, pageNum: pageNum
                    });
            return resource.query().$promise;
        }

        me.deletePurchase = function(offeringPeriodId, purchasePeriodId, transactionId) {
            var resource = gatewaySvc
                .createResourceWithParams('/em/api/espp/offeringperiods/:offeringPeriodId/purchaseperiods/:purchasePeriodId/purchases/:transactionId',
                    { offeringPeriodId: offeringPeriodId, purchasePeriodId: purchasePeriodId, transactionId: transactionId });
            return resource.delete().$promise;
        }


        me.deletePurchaseTransactions = function (purchaseTransactionIds) {
            var resource = gatewaySvc.createResourceWithParams("/em/api/espp/offeringperiods/purchaseperiods/purchases/deletePurchaseTransactions");
            return resource.set(purchaseTransactionIds).$promise;
        }

        me.deleteEntirePurchase = function ( purchasePeriodId) {
            var resource = gatewaySvc
                .createResourceWithParams('/em/api/espp/offeringperiods/purchaseperiods/:purchasePeriodId/purchases/entirepurchase',
                    { purchasePeriodId: purchasePeriodId });
            return resource.delete().$promise;
        }

        me.getActiveEnrollmentPeriod = function (offeringPeriodId) {
            var activeEnrollmentPeriod = gatewaySvc.createResourceWithParams('/em/api/espp/offeringperiods/:offeringPeriodId/enrollmentperiods/activeenrollmentperiod', { offeringPeriodId: offeringPeriodId });
            return activeEnrollmentPeriod.query().$promise;
        }
        me.getCanProceedWithPurchase = function (offeringPeriodId, purchasePeriodId) {
            var resource = gatewaySvc.createResourceWithParams('/em/api/espp/offeringperiods/:offeringPeriodId/purchaseperiods/:purchasePeriodId/purchases/canproceedwithpurchase',
                { offeringPeriodId: offeringPeriodId, purchasePeriodId: purchasePeriodId }, false);
            return resource.query().$promise;
        };
        me.getCompensationCurrency = function (equityHolderId) {
            var resource = gatewaySvc.createResourceWithParams('/em/api/espp/offeringperiods/:equityHolderId/getcompensationcurrency',
                { equityHolderId: equityHolderId}, false);
            return resource.query().$promise;
        };

        me.hasActiveLots = function (equityHolderId, sourceId) {
            var resource = gatewaySvc.createResourceWithParams('/em/api/longshares/hasActiveLots',
                { equityholderId: equityHolderId, sourceId: sourceId });
            return resource.query().$promise;
        };

        me.keepAlive = function () {
            var getRecentReportsResource = gatewaySvc.createResource("/EM/api/reports/KeepAlive");
            return getRecentReportsResource.query().$promise;
        };

        me.getCurrencyExchangeRate = function (fromCurrency: string, toCurrency: string, date: Date) {
            var resource = gatewaySvc
                .createResourceWithParams("/em/api/currency/rate",
                    { from: fromCurrency, to: toCurrency, date: date });
            return resource.query().$promise;
        }

        me.getEnrollmentCurrency = function (offeringPeriodId: number, purchasePeriodId: number, equityHolderId: number) {
            var resource = gatewaySvc.createResourceWithParams('/em/api/espp/offeringperiods/:offeringPeriodId/purchaseperiods/:purchasePeriodId/contributions/participantslist/:equityHolderId',
                { offeringPeriodId: offeringPeriodId, purchasePeriodId: purchasePeriodId, equityHolderId: equityHolderId }, false);
            return resource.query().$promise;
        }
    }
})();