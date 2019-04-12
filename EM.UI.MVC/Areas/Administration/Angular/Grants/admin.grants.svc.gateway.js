(function () {
    angular.module('admin.grants').service('grantGateway', svcFn);

    svcFn.$inject = ["$resource", "gatewaySvc", "$q"];
    function svcFn($resource, gatewaySvc, $q) {
        var me = this;


        me.getAllGrantsList = function (pageSize, grantsLoaded, awardsLoaded, asOfDate, filters, sort,loadAll) {
            var grantListResource = gatewaySvc.createResourceWithParams('/em/api/awards', {
                pageSize: pageSize, grantsLoaded: grantsLoaded, awardsLoaded: awardsLoaded,
                asOfDate: asOfDate, filters: filters, sort: sort, loadAll: loadAll
            });
            var deferredValue = $q.defer();
            var actualPromise = grantListResource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result);
            });
            return deferredValue.promise;
        }

        me.getGrantList = function (pageSize, pageNum, filters, sort) {
            var grantListResource = gatewaySvc.createResourceWithParams('/em/api/award/options', { page: pageNum, pageSize: pageSize, filters: filters, sort: sort });
            var deferredValue = $q.defer();
            var actualPromise = grantListResource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result);
            });
            return deferredValue.promise;
        }

        me.getPerformanceGrantList = function (pageSize, pageNum, filters, sort) {
            var grantPerfListResource = gatewaySvc.createResourceWithParams('/em/api/award/perfoptions', { page: pageNum, pageSize: pageSize, filters: filters, sort: sort });
            var deferredValue = $q.defer();
            var actualPromise = grantPerfListResource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result);
            });
            return deferredValue.promise;
        }

        me.getRestrictedAwardList = function (pageSize, pageNum, filters, sort) {
            var rsListResource = gatewaySvc.createResourceWithParams('/em/api/award/rs', { page: pageNum, pageSize: pageSize, filters: filters, sort: sort });
            var deferredValue = $q.defer();
            var actualPromise = rsListResource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result);
            });
            return deferredValue.promise;
        }

        me.getPerformanceRestrictedAwardList = function (pageSize, pageNum, filters, sort) {
            var perfRsListResource = gatewaySvc.createResourceWithParams('/em/api/award/perfrs', { page: pageNum, pageSize: pageSize, filters: filters, sort: sort });
            var deferredValue = $q.defer();
            var actualPromise = perfRsListResource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result);
            });
            return deferredValue.promise;
        }

        me.getGrant = function (grantId) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/award/options/:id', { id: grantId });
            var grantPromise = apiResource.query().$promise;
            return grantPromise;
        }

        me.getPerformanceGrant = function (grantId) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/award/perfoptions/:id', { id: grantId });
            var grantPromise = apiResource.query().$promise;
            return grantPromise;
        }

        me.getAward = function (grantId) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/award/rs/:id', { id: grantId });
            var grantPromise = apiResource.query().$promise;
            return grantPromise;
        }

        me.getPerformanceAward = function (grantId) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/award/perfrs/:id', { id: grantId });
            var grantPromise = apiResource.query().$promise;
            return grantPromise;
        }

        me.getAwardOptions = function () {
            var apiResource = gatewaySvc.createResource('/em/api/award/awardoptions');
            var grantPromise = apiResource.query().$promise;
            return grantPromise;
        }

        me.getMarketPrice = function (asOfDate, stockOptionPlanId, grantType) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/securities/detail/marketprice', { asOfDate: asOfDate, stockOptionPlanId: stockOptionPlanId, grantType: grantType }, false);
            var grantPromise = apiResource.query().$promise;
            return grantPromise;
        };

        me.getAwardSharesOutstanding = function (awardId, asOfDate) {
            var sharesOutstandingResource = gatewaySvc.createResourceWithParams('/EM/api/award/outstanding/awards/:awardId', { awardId: awardId, asOfDate: asOfDate });
            return sharesOutstandingResource.query().$promise;
        }

        me.getOptionsSharesOutstanding = function (awardId, asOfDate) {
            var sharesOutstandingResource = gatewaySvc.createResourceWithParams('/EM/api/award/outstanding/options/:awardId', { awardId: awardId, asOfDate: asOfDate });
            return sharesOutstandingResource.query().$promise;
        }

        me.getPlan = function (planId) {
            var planDetailResource = gatewaySvc.createResourceWithParams('/EM/api/plan/detail/:id', { id: planId });
            return planDetailResource.query().$promise;
        }

        me.getTaxableEvents = function (awardId) {
            var taxableEventsResource = gatewaySvc.createResourceWithParams('/em/api/award/rs/:id/taxevent', { id: awardId });
            var taxableEventsPromise = taxableEventsResource.query().$promise;
            return taxableEventsPromise;
        };

        me.getSecurityTransactions = function (awardId) {
            var securityTransactionsResource = gatewaySvc.createResourceWithParams('/em/api/award/rs/:id/securitytransactions', { id: awardId });
            var securityTransactionsPromise = securityTransactionsResource.query().$promise;
            return securityTransactionsPromise;
        }

        me.getDividendEquivalents = function (awardId) {
            var dividendEquivalentsResource = gatewaySvc.createResourceWithParams('/em/api/award/rs/:id/deu', { id: awardId });
            var dividendEquivalentsPromise = dividendEquivalentsResource.query().$promise;
            return dividendEquivalentsPromise;
        }

        me.getExercises = function (awardId) {
            var exercisesResource = gatewaySvc.createResourceWithParams('/em/api/award/options/:id/exercises', { id: awardId });
            var exercisesPromise = exercisesResource.query().$promise;
            return exercisesPromise;
        }

        me.iso422Adjust = function (grantId) {
            var isoPromise = gatewaySvc.createResourceWithParams('/em/api/award/options/:id/iso422adjust', { id: grantId });
            return isoPromise.update().$promise;
        }

        // create (post)
        // create new stock options
        me.createISO = function (newGrantDTO, isValidateOnly, isCancelReplace, alsoValidateIRC422) {
            var createNewGrantResource = gatewaySvc.createResourceWithParams('/em/api/award/options/iso', { isValidateOnly: isValidateOnly, isCancelReplace: isCancelReplace, alsoValidateIRC422: alsoValidateIRC422 });
            return createNewGrantResource.set(newGrantDTO).$promise;
        }

        me.createNQSO = function (newGrantDTO, isValidateOnly, isCancelReplace) {
            var createNewGrantResource = gatewaySvc.createResourceWithParams('/em/api/award/options/nqso', { isValidateOnly: isValidateOnly, isCancelReplace: isCancelReplace });
            return createNewGrantResource.set(newGrantDTO).$promise;
        }

        me.createSSAR = function (newGrantDTO, isValidateOnly, isCancelReplace) {
            var createNewGrantResource = gatewaySvc.createResourceWithParams('/em/api/award/options/ssar', { isValidateOnly: isValidateOnly, isCancelReplace: isCancelReplace });
            return createNewGrantResource.set(newGrantDTO).$promise;
        }

        me.createCSAR = function (newGrantDTO, isValidateOnly, isCancelReplace) {
            var createNewGrantResource = gatewaySvc.createResourceWithParams('/em/api/award/options/csar', { isValidateOnly: isValidateOnly, isCancelReplace: isCancelReplace });
            return createNewGrantResource.set(newGrantDTO).$promise;
        }

        // create new restricted awards
        me.createRSU = function (newGrantDTO, isValidateOnly, isCancelReplace) {
            var createNewGrantResource = gatewaySvc.createResourceWithParams('/em/api/award/rs/rsu', { isValidateOnly: isValidateOnly, isCancelReplace: isCancelReplace });
            return createNewGrantResource.set(newGrantDTO).$promise;
        }

        me.createRSA = function (newGrantDTO, isValidateOnly, isCancelReplace) {
            var createNewGrantResource = gatewaySvc.createResourceWithParams('/em/api/award/rs/rsa', { isValidateOnly: isValidateOnly, isCancelReplace: isCancelReplace });
            return createNewGrantResource.set(newGrantDTO).$promise;
        }

        me.createRSP = function (newGrantDTO, isValidateOnly, isCancelReplace) {
            var createNewGrantResource = gatewaySvc.createResourceWithParams('/em/api/award/rs/rsp', { isValidateOnly: isValidateOnly, isCancelReplace: isCancelReplace });
            return createNewGrantResource.set(newGrantDTO).$promise;
        }

        me.createCRSU = function (newGrantDTO, isValidateOnly, isCancelReplace) {
            var createNewGrantResource = gatewaySvc.createResourceWithParams('/em/api/award/rs/crsu', { isValidateOnly: isValidateOnly, isCancelReplace: isCancelReplace });
            return createNewGrantResource.set(newGrantDTO).$promise;
        }

        // create new performance awards
        me.createCPSUB = function (newGrantDTO, isValidateOnly, isCancelReplace) {
            var createNewGrantResource = gatewaySvc.createResourceWithParams('/em/api/award/perfrs/cpsub', { isValidateOnly: isValidateOnly, isCancelReplace: isCancelReplace });
            return createNewGrantResource.set(newGrantDTO).$promise;
        }

        me.createCPSUM = function (newGrantDTO, isValidateOnly, isCancelReplace) {
            var createNewGrantResource = gatewaySvc.createResourceWithParams('/em/api/award/perfrs/cpsum', { isValidateOnly: isValidateOnly, isCancelReplace: isCancelReplace });
            return createNewGrantResource.set(newGrantDTO).$promise;
        }

        me.createPSSB = function (newGrantDTO, isValidateOnly, isCancelReplace) {
            var createNewGrantResource = gatewaySvc.createResourceWithParams('/em/api/award/perfrs/pssb', { isValidateOnly: isValidateOnly, isCancelReplace: isCancelReplace });
            return createNewGrantResource.set(newGrantDTO).$promise;
        }

        me.createPSSM = function (newGrantDTO, isValidateOnly, isCancelReplace) {
            var createNewGrantResource = gatewaySvc.createResourceWithParams('/em/api/award/perfrs/pssm', { isValidateOnly: isValidateOnly, isCancelReplace: isCancelReplace });
            return createNewGrantResource.set(newGrantDTO).$promise;
        }

        me.createPSUB = function (newGrantDTO, isValidateOnly, isCancelReplace) {
            var createNewGrantResource = gatewaySvc.createResourceWithParams('/em/api/award/perfrs/psub', { isValidateOnly: isValidateOnly, isCancelReplace: isCancelReplace });
            return createNewGrantResource.set(newGrantDTO).$promise;
        }

        me.createPSUM = function (newGrantDTO, isValidateOnly, isCancelReplace) {
            var createNewGrantResource = gatewaySvc.createResourceWithParams('/em/api/award/perfrs/psum', { isValidateOnly: isValidateOnly, isCancelReplace: isCancelReplace });
            return createNewGrantResource.set(newGrantDTO).$promise;
        }

        // isodd CRUD
        me.createISODD = function (awardId, isoddDTO) {
            var isoddResource = gatewaySvc.createResourceWithParams('/em/api/award/options/:id/isodd', { id: awardId });
            var isoddPromise = isoddResource.set(isoddDTO).$promise;
            return isoddPromise;
        }

        me.getISODDs = function (awardId) {
            var isoddsResource = gatewaySvc.createResourceWithParams('/em/api/award/options/:id/isodd', { id: awardId });
            var isoddsPromise = isoddsResource.query().$promise;
            return isoddsPromise;
        }

        me.updateISODD = function (awardId, isoddId, isoddDTO) {
            var isoddResource = gatewaySvc.createResourceWithParams('/em/api/award/options/:id/isodd/:isoddid', { id: awardId, isoddid: isoddId });
            var isoddPromise = isoddResource.update(isoddDTO).$promise;
            return isoddPromise;
        }

        me.deleteISODD = function (awardId, isoddId) {
            var isoddResource = gatewaySvc.createResourceWithParams('/em/api/award/options/:id/isodd/:isoddid', { id: awardId, isoddid: isoddId });
            var isoddPromise = isoddResource.delete().$promise;
            return isoddPromise;
        }


        // delete grants
        me.deleteOption = function (grantId) {
            var deleteOptionResource = gatewaySvc.createResourceWithParams('/em/api/award/options/:id', { id: grantId });
            return deleteOptionResource.delete().$promise;
        }

        me.deletePerformanceOption = function (grantId) { //PNQ
            var deleteOptionResource = gatewaySvc.createResourceWithParams('/em/api/award/perfoptions/:id', { id: grantId });
            return deleteOptionResource.delete().$promise;
        }

        me.deleteRestrictedAward = function (grantId) {
            var deleteOptionResource = gatewaySvc.createResourceWithParams('/em/api/award/rs/:id', { id: grantId });
            return deleteOptionResource.delete().$promise;
        }

        me.deletePerformanceAward = function (grantId) {
            var deleteOptionResource = gatewaySvc.createResourceWithParams('/em/api/award/perfrs/:id', { id: grantId });
            return deleteOptionResource.delete().$promise;
        }

        // update grants
        // performance option
        me.updatePNQ = function (grantId, pnqObj) {
            var updateResource = gatewaySvc.createResourceWithParams('/em/api/award/perfoptions/pnq/:id', { id: grantId });
            var updatePromise = updateResource.update(pnqObj).$promise;
            return updatePromise;
        }

        // restricted awards
        me.updateRSU = function (grantId, rsuObj) {
            var updateResource = gatewaySvc.createResourceWithParams('/em/api/award/rs/rsu/:id', { id: grantId });
            var updatePromise = updateResource.update(rsuObj).$promise;
            return updatePromise;
        }

        me.updateRSA = function (grantId, rsaObj) {
            var updateResource = gatewaySvc.createResourceWithParams('/em/api/award/rs/rsa/:id', { id: grantId });
            var updatePromise = updateResource.update(rsaObj).$promise;
            return updatePromise;
        }

        me.updateRSP = function (grantId, rspObj) {
            var updateResource = gatewaySvc.createResourceWithParams('/em/api/award/rs/rsp/:id', { id: grantId });
            var updatePromise = updateResource.update(rspObj).$promise;
            return updatePromise;
        }

        me.updateCRSU = function (grantId, crsuObj) {
            var updateResource = gatewaySvc.createResourceWithParams('/em/api/award/rs/crsu/:id', { id: grantId });
            var updatePromise = updateResource.update(crsuObj).$promise;
            return updatePromise;
        }

        // performance awards
        me.updateCPSUB = function (grantId, cpsubObj) {
            var updateResource = gatewaySvc.createResourceWithParams('/em/api/award/perfrs/cpsub/:id', { id: grantId });
            var updatePromise = updateResource.update(cpsubObj).$promise;
            return updatePromise;
        }

        me.updateCPSUM = function (grantId, cpsumObj) {
            var updateResource = gatewaySvc.createResourceWithParams('/em/api/award/perfrs/cpsum/:id', { id: grantId });
            var updatePromise = updateResource.update(cpsumObj).$promise;
            return updatePromise;
        }

        me.updatePSSB = function (grantId, pssbObj) {
            var updateResource = gatewaySvc.createResourceWithParams('/em/api/award/perfrs/pssb/:id', { id: grantId });
            var updatePromise = updateResource.update(pssbObj).$promise;
            return updatePromise;
        }

        me.updatePSSM = function (grantId, pssmObj) {
            var updateResource = gatewaySvc.createResourceWithParams('/em/api/award/perfrs/pssm/:id', { id: grantId });
            var updatePromise = updateResource.update(pssmObj).$promise;
            return updatePromise;
        }

        me.updatePSUB = function (grantId, psubObj) {
            var updateResource = gatewaySvc.createResourceWithParams('/em/api/award/perfrs/psub/:id', { id: grantId });
            var updatePromise = updateResource.update(psubObj).$promise;
            return updatePromise;
        }

        me.updatePSUM = function (grantId, psumObj) {
            var updateResource = gatewaySvc.createResourceWithParams('/em/api/award/perfrs/psum/:id', { id: grantId });
            var updatePromise = updateResource.update(psumObj).$promise;
            return updatePromise;
        }

        // options
        me.updateISO = function (grantId, isoObj) {
            var updateResource = gatewaySvc.createResourceWithParams('/em/api/award/options/iso/:id', { id: grantId });
            var updatePromise = updateResource.update(isoObj).$promise;
            return updatePromise;
        }

        me.updateNQSO = function (grantId, nqsoObj) {
            var updateResource = gatewaySvc.createResourceWithParams('/em/api/award/options/nqso/:id', { id: grantId });
            var updatePromise = updateResource.update(nqsoObj).$promise;
            return updatePromise;
        }

        me.updateSSAR = function (grantId, ssarObj) {
            var updateResource = gatewaySvc.createResourceWithParams('/em/api/award/options/ssar/:id', { id: grantId });
            var updatePromise = updateResource.update(ssarObj).$promise;
            return updatePromise;
        }

        me.updateCSAR = function (grantId, csarObj) {
            var updateResource = gatewaySvc.createResourceWithParams('/em/api/award/options/csar/:id', { id: grantId });
            var updatePromise = updateResource.update(csarObj).$promise;
            return updatePromise;
        }


        // create performance options
        me.createPNQ = function (newGrantDTO, isValidateOnly, isCancelReplace) {
            var createNewGrantResource = gatewaySvc.createResourceWithParams('/em/api/award/perfoptions/pnq', { isValidateOnly: isValidateOnly, isCancelReplace: isCancelReplace });
            return createNewGrantResource.set(newGrantDTO).$promise;
        }

        me.getDocuments = function (grantPackageCodeId) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/communication/ogc/grantpackagedetails/:id', { id: grantPackageCodeId });
            var getPromise = apiResource.query().$promise;
            return getPromise;
        }

        me.getDocumentFile = function (documentId, viewGrantPackage, grantId, grantType) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/communication/ogc/:documentId/file',
                { documentId: documentId, viewGrantPackage: viewGrantPackage, grantId: grantId, grantType: grantType }, false, false, true);
            var getPromise = apiResource.query().$promise;
            return getPromise;
        }

        //get participant list promise (speically need this for now)
        me.getParticipantListPromise = function (pageSize, pageNum, asOfDate, filters, sort) {
            var parsedDate = asOfDate.toJSON().slice(0, 10);
            var participantListResource = gatewaySvc.createResourceWithParams('/em/api/equityholders', { asOfDate: parsedDate, page: pageNum, pageSize: pageSize, filters: filters, sort: sort });
            var deferredValue = $q.defer();
            var actualPromise = participantListResource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result); // not using .data as we want the metadata
            });
            return deferredValue.promise;
        };

        // cancellations
        me.cancelOptions = function (grantId, cancellationDate) {
            var cancelOptionsPromise = gatewaySvc.createResourceWithParams('/em/api/award/options/:id/cancel', { id: grantId });
            return cancelOptionsPromise.update(cancellationDate).$promise;
        }

        me.cancelPerformanceOptions = function (grantId, cancellationDate) {
            var cancelPerfOptionsPromise = gatewaySvc.createResourceWithParams('/em/api/award/perfoptions/:id/cancel', { id: grantId });
            return cancelPerfOptionsPromise.update(cancellationDate).$promise;
        }

        me.cancelRestrictedAwards = function (grantId, sharesToCancel, cancellationDate) {
            var cancelRestrictedAwardPromise = gatewaySvc
                .createResourceWithParams('/em/api/award/rs/:id/cancel/:sharesToCancel',
                { id: grantId, sharesToCancel: sharesToCancel });
            return cancelRestrictedAwardPromise.update(cancellationDate).$promise;
        }

        me.cancelPerformanceAwards = function (grantId, sharesToCancel, cancellationDate) {
            var cancelPerformanceAwardsPromise = gatewaySvc.createResourceWithParams('/em/api/award/perfrs/:id/cancel/:sharesToCancel', { id: grantId, sharesToCancel: sharesToCancel });
            return cancelPerformanceAwardsPromise.update(cancellationDate).$promise;
        }

        me.modifyVestingSchedule = function (schedule) {
            var modifyPromise = gatewaySvc.createResource('/em/api/award/vestingschedules/modify');
            return modifyPromise.set(schedule).$promise;
        }

        me.createNewVestingSchedule = function (schedule) {
            var createNewSchedulePromise = gatewaySvc.createResource('/em/api/award/vestingschedules/add');
            return createNewSchedulePromise.set(schedule).$promise;
        }

        me.deleteVestingSchedule = function (vestingScheduleid, vestingStart) {
            var deletePromise = gatewaySvc.createResourceWithParams('/em/api/award/vestingschedules/:id/vestingschedule', { id: vestingScheduleid, asOf: vestingStart });
            return deletePromise.delete().$promise;
        }

        // activate RS and Options
        me.activateAllRS = function () {
            var activatePromise = gatewaySvc.createResource('/em/api/award/rs/activate');
            return activatePromise.set().$promise;
        }

        me.activateAllOptions = function () {
            var activatePromise = gatewaySvc.createResource('/em/api/award/options/activate');
            return activatePromise.set().$promise;
        }

        me.activateRS = function (grantId) {
            var activatePromise = gatewaySvc.createResourceWithParams('/em/api/award/rs/:id/activate', { id: grantId });
            return activatePromise.update().$promise;
        }

        me.activateOption = function (grantId) {
            var activatePromise = gatewaySvc.createResourceWithParams('/em/api/award/options/:id/activate', { id: grantId });
            return activatePromise.update().$promise;
        }

        // view/process event for RS
        me.getEventOptionsForRS = function () {
            var apiResource = gatewaySvc.createResource('/em/api/transaction/rsevents/options');
            var getPromise = apiResource.query().$promise;
            return getPromise;
        }

        me.getAwardsForRS = function (eventFilters) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/transaction/rsevents/awards', { eventFilters: eventFilters });
            var getPromise = apiResource.query().$promise;
            return getPromise;
        }

        me.processAwardsForRS = function (processInterimSelectedAward) {
            var apiResource = gatewaySvc.createResource('/em/api/transaction/rsevents/awards/process');
            var savePromise = apiResource.set(processInterimSelectedAward).$promise;
            return savePromise;
        }

        // view/process event for performance
        me.getEventTypesForPerf = function () {
            var apiResource = gatewaySvc.createResource('/em/api/transaction/perfevents/options');
            var getPromise = apiResource.query().$promise;
            return getPromise;
        }

        me.getRecordsForPerfEvents = function (processPerfAwardFilters) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/transaction/perfevents/awards', { processPerfAwardFilters: processPerfAwardFilters });
            var getPromise = apiResource.query().$promise;
            return getPromise;
        }

        me.processPerfEvents = function (processPerformanceAward, performanceEventType, performanceAwardType, performanceFactor) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/transaction/perfevents/awards/process',
                    { performanceEventType: performanceEventType, performanceAwardType: performanceAwardType, performanceFactor: performanceFactor });
            var savePromise = apiResource.set(processPerformanceAward).$promise;
            return savePromise;
        }

        me.deleteTaxableEvents = function (taxableEventId) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/transaction/rsevents/delete/:id', { id: taxableEventId });
            return apiResource.delete().$promise;
        }

        me.deleteExercise = function (exerciseId) {
            var apiResource = gatewaySvc
                .createResourceWithParams("/em/api/transaction/exercise/:id", { id: exerciseId });
            return apiResource.delete().$promise;
        };

        me.getPPTOptions = function () {
            var getOptionsResource = gatewaySvc.createResource('/EM/api/equityholder/options');
            return getOptionsResource.query().$promise;
        }

        // grant action status update (used in view grant package)
        me.updateGrantActionStatusForRs = function (awardId, specialInstructionsCode, statusCode) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/communication/ogc/rs/actionStatus/:awardId', { awardId: awardId, statusCode: statusCode });
            return apiResource.update(specialInstructionsCode).$promise;
        }

        me.updateGrantActionStatusForOption = function (grantId, specialInstructionsCode, statusCode) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/communication/ogc/option/actionStatus/:grantId', { grantId: grantId, statusCode: statusCode });
            return apiResource.update(specialInstructionsCode).$promise;
        }

        me.getResidenceAddressHistory = function (equityHolderId) {
            var getResidenceAddressResource = gatewaySvc.createResourceWithParams('/em/api/equityholder/:id/residenceaddress', { id: equityHolderId });
            return getResidenceAddressResource.query().$promise;
        }

        me.getGrantPackageResponseForOption = function (grantId) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/communication/ogc/option/grantPackageResponse/:grantId', { grantId: grantId });
            return apiResource.query().$promise;
        }

        me.getGrantPackageResponseForRs = function (awardId) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/communication/ogc/rs/grantPackageResponse/:awardId', { awardId: awardId });
            return apiResource.query().$promise;
        }

        me.getGrantPriceForISO = function (models) {
            var apiResource = gatewaySvc.createResource('/em/api/award/iso/setgrantprice');
            return apiResource.set(models).$promise;
        };

        // deu vesting schedule
        me.getDEUVestingScheduleDetails = function (divEquivId) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/dividends/:id/deuvestingscheduledetails', { id: divEquivId });
            return apiResource.query().$promise;
        }

        me.getDEVestingSegments = function (divEquivId, asOfDate) {
            var apiResource = gatewaySvc
                .createResourceWithParams('/em/api/dividends/:id/devestingsegments', { id: divEquivId, asOfDate: asOfDate });
            return apiResource.query().$promise;
        }

        //get deu cancellation details
        me.getDeuCancellationDetails = function(awardId, asOfDate) {
            var apiResource = gatewaySvc
                .createResourceWithParams('/em/api/dividends/dividendequivalent/:awardId/cancellation', { awardId: awardId, asOfDate: asOfDate });
            return apiResource.query().$promise;
        }

        me.updateDEVestingSegments = function(divEquivId, asOfDate, deVestingSegments) {
            var apiResource = gatewaySvc
                .createResourceWithParams('/em/api/dividends/:id/devestingsegments', { id: divEquivId, asOfDate: asOfDate });
            return apiResource.update(deVestingSegments).$promise;
        }

        me.getAvailableSharesToCancelForAwards = function (awardId, cancellationDate) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/award/cancellation/availablesharestocancel', { cancellationDate: cancellationDate, awardId: awardId }, false);
            var promise = apiResource.query().$promise;
            return promise;
        };

        me.getDividendEquivalentOptions = function (planId) {
            var dividendEquivalentOptionsResource = gatewaySvc.createResourceWithParams('/em/api/plan/detail/:id/DividendEquivalentConfigurations', { id: planId });
            var dividendEquivalentOptionsPromise = dividendEquivalentOptionsResource.query().$promise;
            return dividendEquivalentOptionsPromise;
        }


        me.cancelAward = function(awardId, cancellation) {
            var resource = gatewaySvc.createResourceWithParams('/em/api/award/rs/:id/cancel/', { id: awardId });
            return resource.set(cancellation).$promise;
        };


        me.cancelPerformanceAward = function(awardId, cancellation) {
            var resource = gatewaySvc.createResourceWithParams('/em/api/award/perfrs/:id/cancel/', { id: awardId });
            return resource.set(cancellation).$promise;
        };

        me.cancelOption = function(grantId, cancellation) {
            var resource = gatewaySvc.createResourceWithParams('/em/api/award/options/:id/cancel', { id: grantId });
            return resource.set(cancellation).$promise;
        };

        me.cancelPerformanceOption = function (grantId, cancellation) {
            var resource = gatewaySvc.createResourceWithParams('/em/api/award/perfoptions/:id/cancel', { id: grantId });
            return resource.set(cancellation).$promise;
        };
    };

})();