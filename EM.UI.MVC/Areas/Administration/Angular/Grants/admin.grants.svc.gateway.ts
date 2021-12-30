namespace admin.grants {
    (() => {
        angular.module('admin.grants').service('grantGateway', svcFn);

        svcFn.$inject = ["$resource", "gatewaySvc", "$q"];
        function svcFn($resource, gatewaySvc: GatewayService, $q: IQService) {
            var vm = this;


            vm.getAllGrantsList = function(pageSize, grantsLoaded, awardsLoaded, asOfDate, filters, sort, loadAll) {
                var grantListResource = gatewaySvc.createResourceWithParams('/em/api/awards', {
                    pageSize: pageSize, grantsLoaded: grantsLoaded, awardsLoaded: awardsLoaded,
                    asOfDate: asOfDate, filters: filters, sort: sort, loadAll: loadAll
                });
                var deferredValue = $q.defer();
                var actualPromise = grantListResource.query().$promise;
                actualPromise.then(function(result) {
                    deferredValue.resolve(result);
                });
                return deferredValue.promise;
            }

            vm.getGrantList = function(pageSize, pageNum, filters, sort) {
                var grantListResource = gatewaySvc.createResourceWithParams('/em/api/award/options', { page: pageNum, pageSize: pageSize, filters: filters, sort: sort });
                var deferredValue = $q.defer();
                var actualPromise = grantListResource.query().$promise;
                actualPromise.then(function(result) {
                    deferredValue.resolve(result);
                });
                return deferredValue.promise;
            }

            vm.getPerformanceGrantList = function(pageSize, pageNum, filters, sort) {
                var grantPerfListResource = gatewaySvc.createResourceWithParams('/em/api/award/perfoptions', { page: pageNum, pageSize: pageSize, filters: filters, sort: sort });
                var deferredValue = $q.defer();
                var actualPromise = grantPerfListResource.query().$promise;
                actualPromise.then(function(result) {
                    deferredValue.resolve(result);
                });
                return deferredValue.promise;
            }

            vm.getRestrictedAwardList = function(pageSize, pageNum, filters, sort) {
                var rsListResource = gatewaySvc.createResourceWithParams('/em/api/award/rs', { page: pageNum, pageSize: pageSize, filters: filters, sort: sort });
                var deferredValue = $q.defer();
                var actualPromise = rsListResource.query().$promise;
                actualPromise.then(function(result) {
                    deferredValue.resolve(result);
                });
                return deferredValue.promise;
            }

            vm.getPerformanceRestrictedAwardList = function(pageSize, pageNum, filters, sort) {
                var perfRsListResource = gatewaySvc.createResourceWithParams('/em/api/award/perfrs', { page: pageNum, pageSize: pageSize, filters: filters, sort: sort });
                var deferredValue = $q.defer();
                var actualPromise = perfRsListResource.query().$promise;
                actualPromise.then(function(result) {
                    deferredValue.resolve(result);
                });
                return deferredValue.promise;
            }

            vm.getGrant = function(grantId) {
                var apiResource = gatewaySvc.createResourceWithParams('/em/api/award/options/:id', { id: grantId });
                var grantPromise = apiResource.query().$promise;
                return grantPromise;
            }

            vm.getPerformanceGrant = function(grantId) {
                var apiResource = gatewaySvc.createResourceWithParams('/em/api/award/perfoptions/:id', { id: grantId });
                var grantPromise = apiResource.query().$promise;
                return grantPromise;
            }

            vm.getAward = function(grantId) {
                var apiResource = gatewaySvc.createResourceWithParams('/em/api/award/rs/:id', { id: grantId });
                var grantPromise = apiResource.query().$promise;
                return grantPromise;
            }

            vm.getPerformanceAward = function(grantId) {
                var apiResource = gatewaySvc.createResourceWithParams('/em/api/award/perfrs/:id', { id: grantId });
                var grantPromise = apiResource.query().$promise;
                return grantPromise;
            }

            vm.getAwardOptions = function() {
                var apiResource = gatewaySvc.createResource('/em/api/award/awardoptions');
                var grantPromise = apiResource.query().$promise;
                return grantPromise;
            }

            vm.getMarketPrice = function(asOfDate, stockOptionPlanId, grantType) {
                var apiResource = gatewaySvc.createResourceWithParams('/em/api/securities/detail/marketprice', { asOfDate: asOfDate, stockOptionPlanId: stockOptionPlanId, grantType: grantType }, false);
                var grantPromise = apiResource.query().$promise;
                return grantPromise;
            };

            vm.getAwardSharesOutstanding = function(awardId, asOfDate) {
                var sharesOutstandingResource = gatewaySvc.createResourceWithParams('/EM/api/award/outstanding/awards/:awardId', { awardId: awardId, asOfDate: asOfDate });
                return sharesOutstandingResource.query().$promise;
            }

            vm.getOptionsSharesOutstanding = function(awardId, asOfDate) {
                var sharesOutstandingResource = gatewaySvc.createResourceWithParams('/EM/api/award/outstanding/options/:awardId', { awardId: awardId, asOfDate: asOfDate });
                return sharesOutstandingResource.query().$promise;
            }

            vm.getPlan = function(planId) {
                var planDetailResource = gatewaySvc.createResourceWithParams('/EM/api/plan/detail/:id', { id: planId });
                return planDetailResource.query().$promise;
            }

            vm.getTaxableEvents = function(awardId) {
                var taxableEventsResource = gatewaySvc.createResourceWithParams('/em/api/award/rs/:id/taxevent', { id: awardId });
                var taxableEventsPromise = taxableEventsResource.query().$promise;
                return taxableEventsPromise;
            };

            vm.getSecurityTransactions = function(awardId) {
                var securityTransactionsResource = gatewaySvc.createResourceWithParams('/em/api/award/rs/:id/securitytransactions', { id: awardId });
                var securityTransactionsPromise = securityTransactionsResource.query().$promise;
                return securityTransactionsPromise;
            }

            vm.getDividendEquivalents = function(awardId) {
                var dividendEquivalentsResource = gatewaySvc.createResourceWithParams('/em/api/award/rs/:id/deu', { id: awardId });
                var dividendEquivalentsPromise = dividendEquivalentsResource.query().$promise;
                return dividendEquivalentsPromise;
            }

            vm.getDividendEquivalentsCashAccrued = function (awardId): ng.IHttpPromise<IDividendEquivalentCashAccruedDTO[]> {
                var dividendEquivalentsCashAccruedResource = gatewaySvc.createResourceWithParams('/em/api/award/rs/:id/deuCashAccrued', { id: awardId });
                var dividendEquivalentsCashAccruedPromise = dividendEquivalentsCashAccruedResource.query().$promise;
                return dividendEquivalentsCashAccruedPromise;
            }

            vm.getPiuRepurchaseEvents = function(awardId): ng.IHttpPromise<IPiuRepurchaseEventDTO[]> {
                var piuRepurchaseEventsResource = gatewaySvc.createResourceWithParams('/em/api/award/rs/:id/piuRepurchaseEvents', { id: awardId });
                return piuRepurchaseEventsResource.query().$promise
                    .then((result: ng.IHttpResponse<IPiuRepurchaseEventDTO[]>) => {
                        result.data.forEach(dto => {
                            dto.processedEventDate = new Date(dto.processedEventDate);
                            dto.repurchaseDate = new Date(dto.repurchaseDate);
                            dto.scheduledDate = new Date(dto.scheduledDate);
                        });
                        return result;
                    });
            }

            vm.getExercises = function(awardId) {
                var exercisesResource = gatewaySvc.createResourceWithParams('/em/api/award/options/:id/exercises', { id: awardId });
                var exercisesPromise = exercisesResource.query().$promise;
                return exercisesPromise;
            }

            vm.iso422Adjust = function(grantId) {
                var isoPromise = gatewaySvc.createResourceWithParams('/em/api/award/options/:id/iso422adjust', { id: grantId });
                return isoPromise.update().$promise;
            }

            vm.validateIso422d = function(grantId) {
                var isValidResource = gatewaySvc.createResourceWithParams('/em/api/award/options/iso/:id/validateIso422d', { id: grantId });
                var isValidPromise = isValidResource.query().$promise;
                return isValidPromise;
            };

            // create (post)
            // create new stock options
            vm.createISO = function(newGrantDTO, isValidateOnly, isCancelReplace, alsoValidateIRC422) {
                var createNewGrantResource = gatewaySvc.createResourceWithParams('/em/api/award/options/iso', { isValidateOnly: isValidateOnly, isCancelReplace: isCancelReplace, alsoValidateIRC422: alsoValidateIRC422 });
                return createNewGrantResource.set(newGrantDTO).$promise;
            }

            vm.createNQSO = function(newGrantDTO, isValidateOnly, isCancelReplace) {
                var createNewGrantResource = gatewaySvc.createResourceWithParams('/em/api/award/options/nqso', { isValidateOnly: isValidateOnly, isCancelReplace: isCancelReplace });
                return createNewGrantResource.set(newGrantDTO).$promise;
            }

            vm.createSSAR = function(newGrantDTO, isValidateOnly, isCancelReplace) {
                var createNewGrantResource = gatewaySvc.createResourceWithParams('/em/api/award/options/ssar', { isValidateOnly: isValidateOnly, isCancelReplace: isCancelReplace });
                return createNewGrantResource.set(newGrantDTO).$promise;
            }

            vm.createCSAR = function(newGrantDTO, isValidateOnly, isCancelReplace) {
                var createNewGrantResource = gatewaySvc.createResourceWithParams('/em/api/award/options/csar', { isValidateOnly: isValidateOnly, isCancelReplace: isCancelReplace });
                return createNewGrantResource.set(newGrantDTO).$promise;
            }

            // create new restricted awards
            vm.createRSU = function(newGrantDTO, isValidateOnly, isCancelReplace) {
                var createNewGrantResource = gatewaySvc.createResourceWithParams('/em/api/award/rs/rsu', { isValidateOnly: isValidateOnly, isCancelReplace: isCancelReplace });
                return createNewGrantResource.set(newGrantDTO).$promise;
            }

            vm.createRSA = function(newGrantDTO, isValidateOnly, isCancelReplace) {
                var createNewGrantResource = gatewaySvc.createResourceWithParams('/em/api/award/rs/rsa', { isValidateOnly: isValidateOnly, isCancelReplace: isCancelReplace });
                return createNewGrantResource.set(newGrantDTO).$promise;
            }

            vm.createRSP = function(newGrantDTO, isValidateOnly, isCancelReplace) {
                var createNewGrantResource = gatewaySvc.createResourceWithParams('/em/api/award/rs/rsp', { isValidateOnly: isValidateOnly, isCancelReplace: isCancelReplace });
                return createNewGrantResource.set(newGrantDTO).$promise;
            }

            vm.createCRSU = function(newGrantDTO, isValidateOnly, isCancelReplace) {
                var createNewGrantResource = gatewaySvc.createResourceWithParams('/em/api/award/rs/crsu', { isValidateOnly: isValidateOnly, isCancelReplace: isCancelReplace });
                return createNewGrantResource.set(newGrantDTO).$promise;
            }

            vm.createPIU = function(newGrantDTO, isValidateOnly, isCancelReplace) {
                var createNewGrantResource = gatewaySvc.createResourceWithParams('/em/api/award/pi/piu', { isValidateOnly: isValidateOnly, isCancelReplace: isCancelReplace });
                return createNewGrantResource.set(newGrantDTO).$promise;
            }

            // create new performance awards
            vm.createCPSUB = function(newGrantDTO, isValidateOnly, isCancelReplace) {
                var createNewGrantResource = gatewaySvc.createResourceWithParams('/em/api/award/perfrs/cpsub', { isValidateOnly: isValidateOnly, isCancelReplace: isCancelReplace });
                return createNewGrantResource.set(newGrantDTO).$promise;
            }

            vm.createCPSUM = function(newGrantDTO, isValidateOnly, isCancelReplace) {
                var createNewGrantResource = gatewaySvc.createResourceWithParams('/em/api/award/perfrs/cpsum', { isValidateOnly: isValidateOnly, isCancelReplace: isCancelReplace });
                return createNewGrantResource.set(newGrantDTO).$promise;
            }

            vm.createPSSB = function(newGrantDTO, isValidateOnly, isCancelReplace) {
                var createNewGrantResource = gatewaySvc.createResourceWithParams('/em/api/award/perfrs/pssb', { isValidateOnly: isValidateOnly, isCancelReplace: isCancelReplace });
                return createNewGrantResource.set(newGrantDTO).$promise;
            }

            vm.createPSSM = function(newGrantDTO, isValidateOnly, isCancelReplace) {
                var createNewGrantResource = gatewaySvc.createResourceWithParams('/em/api/award/perfrs/pssm', { isValidateOnly: isValidateOnly, isCancelReplace: isCancelReplace });
                return createNewGrantResource.set(newGrantDTO).$promise;
            }

            vm.createPSUB = function(newGrantDTO, isValidateOnly, isCancelReplace) {
                var createNewGrantResource = gatewaySvc.createResourceWithParams('/em/api/award/perfrs/psub', { isValidateOnly: isValidateOnly, isCancelReplace: isCancelReplace });
                return createNewGrantResource.set(newGrantDTO).$promise;
            }

            vm.createPSUM = function(newGrantDTO, isValidateOnly, isCancelReplace) {
                var createNewGrantResource = gatewaySvc.createResourceWithParams('/em/api/award/perfrs/psum', { isValidateOnly: isValidateOnly, isCancelReplace: isCancelReplace });
                return createNewGrantResource.set(newGrantDTO).$promise;
            }

            vm.createPPIU = function(newGrantDTO, isValidateOnly, isCancelReplace) {
                var createNewGrantResource = gatewaySvc.createResourceWithParams('/em/api/award/perfpi/piu', { isValidateOnly: isValidateOnly, isCancelReplace: isCancelReplace });
                return createNewGrantResource.set(newGrantDTO).$promise;
            }

            // isodd CRUD
            vm.createISODD = function(awardId, isoddDTO) {
                var isoddResource = gatewaySvc.createResourceWithParams('/em/api/award/options/:id/isodd', { id: awardId });
                var isoddPromise = isoddResource.set(isoddDTO).$promise;
                return isoddPromise;
            }

            vm.getISODDs = function(awardId) {
                var isoddsResource = gatewaySvc.createResourceWithParams('/em/api/award/options/:id/isodd', { id: awardId });
                var isoddsPromise = isoddsResource.query().$promise;
                return isoddsPromise;
            }

            vm.updateISODD = function(awardId, isoddId, isoddDTO) {
                var isoddResource = gatewaySvc.createResourceWithParams('/em/api/award/options/:id/isodd/:isoddid', { id: awardId, isoddid: isoddId });
                var isoddPromise = isoddResource.update(isoddDTO).$promise;
                return isoddPromise;
            }

            vm.deleteISODD = function(awardId, isoddId) {
                var isoddResource = gatewaySvc.createResourceWithParams('/em/api/award/options/:id/isodd/:isoddid', { id: awardId, isoddid: isoddId });
                var isoddPromise = isoddResource.delete().$promise;
                return isoddPromise;
            }


            // delete grants
            vm.deleteOption = function(grantId) {
                var deleteOptionResource = gatewaySvc.createResourceWithParams('/em/api/award/options/:id', { id: grantId });
                return deleteOptionResource.delete().$promise;
            }

            vm.deletePerformanceOption = function(grantId) { //PNQ
                var deleteOptionResource = gatewaySvc.createResourceWithParams('/em/api/award/perfoptions/:id', { id: grantId });
                return deleteOptionResource.delete().$promise;
            }

            vm.deleteRestrictedAward = function(grantId) {
                var deleteOptionResource = gatewaySvc.createResourceWithParams('/em/api/award/rs/:id', { id: grantId });
                return deleteOptionResource.delete().$promise;
            }

            vm.deletePerformanceAward = function(grantId) {
                var deleteOptionResource = gatewaySvc.createResourceWithParams('/em/api/award/perfrs/:id', { id: grantId });
                return deleteOptionResource.delete().$promise;
            }

            vm.deletePiuAward = function(grantId) {
                var deleteOptionResource = gatewaySvc.createResourceWithParams('/em/api/award/pi/:id', { id: grantId });
                return deleteOptionResource.delete().$promise;
            }

            vm.deletePpiuAward = function(grantId) {
                var deleteOptionResource = gatewaySvc.createResourceWithParams('/em/api/award/perfpi/:id', { id: grantId });
                return deleteOptionResource.delete().$promise;
            }

            // update grants
            // performance option
            vm.updatePNQ = function(grantId, pnqObj) {
                var updateResource = gatewaySvc.createResourceWithParams('/em/api/award/perfoptions/pnq/:id', { id: grantId });
                var updatePromise = updateResource.update(pnqObj).$promise;
                return updatePromise;
            }

            // restricted awards
            vm.updateRSU = function(grantId, rsuObj) {
                var updateResource = gatewaySvc.createResourceWithParams('/em/api/award/rs/rsu/:id', { id: grantId });
                var updatePromise = updateResource.update(rsuObj).$promise;
                return updatePromise;
            }

            vm.updateRSA = function(grantId, rsaObj) {
                var updateResource = gatewaySvc.createResourceWithParams('/em/api/award/rs/rsa/:id', { id: grantId });
                var updatePromise = updateResource.update(rsaObj).$promise;
                return updatePromise;
            }

            vm.updateRSP = function(grantId, rspObj) {
                var updateResource = gatewaySvc.createResourceWithParams('/em/api/award/rs/rsp/:id', { id: grantId });
                var updatePromise = updateResource.update(rspObj).$promise;
                return updatePromise;
            }

            vm.updateCRSU = function(grantId, crsuObj) {
                var updateResource = gatewaySvc.createResourceWithParams('/em/api/award/rs/crsu/:id', { id: grantId });
                var updatePromise = updateResource.update(crsuObj).$promise;
                return updatePromise;
            }

            vm.updatePIU = function(grantId, piuObj) {
                var updateResource = gatewaySvc.createResourceWithParams('/em/api/award/pi/piu/:id', { id: grantId });
                var updatePromise = updateResource.update(piuObj).$promise;
                return updatePromise;
            }

            // performance awards
            vm.updateCPSUB = function(grantId, cpsubObj) {
                var updateResource = gatewaySvc.createResourceWithParams('/em/api/award/perfrs/cpsub/:id', { id: grantId });
                var updatePromise = updateResource.update(cpsubObj).$promise;
                return updatePromise;
            }

            vm.updateCPSUM = function(grantId, cpsumObj) {
                var updateResource = gatewaySvc.createResourceWithParams('/em/api/award/perfrs/cpsum/:id', { id: grantId });
                var updatePromise = updateResource.update(cpsumObj).$promise;
                return updatePromise;
            }

            vm.updatePSSB = function(grantId, pssbObj) {
                var updateResource = gatewaySvc.createResourceWithParams('/em/api/award/perfrs/pssb/:id', { id: grantId });
                var updatePromise = updateResource.update(pssbObj).$promise;
                return updatePromise;
            }

            vm.updatePSSM = function(grantId, pssmObj) {
                var updateResource = gatewaySvc.createResourceWithParams('/em/api/award/perfrs/pssm/:id', { id: grantId });
                var updatePromise = updateResource.update(pssmObj).$promise;
                return updatePromise;
            }

            vm.updatePSUB = function(grantId, psubObj) {
                var updateResource = gatewaySvc.createResourceWithParams('/em/api/award/perfrs/psub/:id', { id: grantId });
                var updatePromise = updateResource.update(psubObj).$promise;
                return updatePromise;
            }

            vm.updatePSUM = function(grantId, psumObj) {
                var updateResource = gatewaySvc.createResourceWithParams('/em/api/award/perfrs/psum/:id', { id: grantId });
                var updatePromise = updateResource.update(psumObj).$promise;
                return updatePromise;
            }

            vm.updatePPIU = function(grantId, ppiuObj) {
                var updateResource = gatewaySvc.createResourceWithParams('/em/api/award/perfpi/piu/:id', { id: grantId });
                var updatePromise = updateResource.update(ppiuObj).$promise;
                return updatePromise;
            }

            // options
            vm.updateISO = function(grantId, isoObj) {
                var updateResource = gatewaySvc.createResourceWithParams('/em/api/award/options/iso/:id', { id: grantId });
                var updatePromise = updateResource.update(isoObj).$promise;
                return updatePromise;
            }

            vm.updateNQSO = function(grantId, nqsoObj) {
                var updateResource = gatewaySvc.createResourceWithParams('/em/api/award/options/nqso/:id', { id: grantId });
                var updatePromise = updateResource.update(nqsoObj).$promise;
                return updatePromise;
            }

            vm.updateSSAR = function(grantId, ssarObj) {
                var updateResource = gatewaySvc.createResourceWithParams('/em/api/award/options/ssar/:id', { id: grantId });
                var updatePromise = updateResource.update(ssarObj).$promise;
                return updatePromise;
            }

            vm.updateCSAR = function(grantId, csarObj) {
                var updateResource = gatewaySvc.createResourceWithParams('/em/api/award/options/csar/:id', { id: grantId });
                var updatePromise = updateResource.update(csarObj).$promise;
                return updatePromise;
            }


            // create performance options
            vm.createPNQ = function(newGrantDTO, isValidateOnly, isCancelReplace) {
                var createNewGrantResource = gatewaySvc.createResourceWithParams('/em/api/award/perfoptions/pnq', { isValidateOnly: isValidateOnly, isCancelReplace: isCancelReplace });
                return createNewGrantResource.set(newGrantDTO).$promise;
            }

            vm.getDocuments = function(grantPackageCodeId) {
                var apiResource = gatewaySvc.createResourceWithParams('/em/api/communication/ogc/grantpackagedetails/:id', { id: grantPackageCodeId });
                var getPromise = apiResource.query().$promise;
                return getPromise;
            }

            vm.getDocumentFile = function(documentId, viewGrantPackage, grantId, grantType) {
                var apiResource = gatewaySvc.createResourceWithParams('/em/api/communication/ogc/:documentId/file',
                    { documentId: documentId, viewGrantPackage: viewGrantPackage, grantId: grantId, grantType: grantType }, false, false, true);
                var getPromise = apiResource.query().$promise;
                return getPromise;
            }

            //get participant list promise (speically need this for now)
            vm.getParticipantListPromise = function(pageSize, pageNum, asOfDate, filters, sort) {
                var parsedDate = asOfDate.toJSON().slice(0, 10);
                var participantListResource = gatewaySvc.createResourceWithParams('/em/api/equityholders', { asOfDate: parsedDate, page: pageNum, pageSize: pageSize, filters: filters, sort: sort });
                var deferredValue = $q.defer();
                var actualPromise = participantListResource.query().$promise;
                actualPromise.then(function(result) {
                    deferredValue.resolve(result); // not using .data as we want the metadata
                });
                return deferredValue.promise;
            };

            // cancellations
            vm.cancelOptions = function(grantId, cancellationDate) {
                var cancelOptionsPromise = gatewaySvc.createResourceWithParams('/em/api/award/options/:id/cancel', { id: grantId });
                return cancelOptionsPromise.update(cancellationDate).$promise;
            }

            vm.cancelPerformanceOptions = function(grantId, cancellationDate) {
                var cancelPerfOptionsPromise = gatewaySvc.createResourceWithParams('/em/api/award/perfoptions/:id/cancel', { id: grantId });
                return cancelPerfOptionsPromise.update(cancellationDate).$promise;
            }

            vm.cancelRestrictedAwards = function(grantId, sharesToCancel, cancellationDate) {
                var cancelRestrictedAwardPromise = gatewaySvc
                    .createResourceWithParams('/em/api/award/rs/:id/cancel/:sharesToCancel',
                        { id: grantId, sharesToCancel: sharesToCancel });
                return cancelRestrictedAwardPromise.update(cancellationDate).$promise;
            }

            vm.cancelPerformanceAwards = function(grantId, sharesToCancel, cancellationDate) {
                var cancelPerformanceAwardsPromise = gatewaySvc.createResourceWithParams('/em/api/award/perfrs/:id/cancel/:sharesToCancel', { id: grantId, sharesToCancel: sharesToCancel });
                return cancelPerformanceAwardsPromise.update(cancellationDate).$promise;
            }

            vm.modifyVestingSchedule = function(schedule) {
                var modifyPromise = gatewaySvc.createResource('/em/api/award/vestingschedules/modify');
                return modifyPromise.set(schedule).$promise;
            }

            vm.createNewVestingSchedule = function(schedule) {
                var createNewSchedulePromise = gatewaySvc.createResource('/em/api/award/vestingschedules/add');
                return createNewSchedulePromise.set(schedule).$promise;
            }

            vm.deleteVestingSchedule = function(vestingScheduleid, vestingStart) {
                var deletePromise = gatewaySvc.createResourceWithParams('/em/api/award/vestingschedules/:id/vestingschedule', { id: vestingScheduleid, asOf: vestingStart });
                return deletePromise.delete().$promise;
            }

            // activate RS and Options
            vm.activateAllRS = function() {
                var activatePromise = gatewaySvc.createResource('/em/api/award/rs/activate');
                return activatePromise.set().$promise;
            }

            vm.activateAllOptions = function() {
                var activatePromise = gatewaySvc.createResource('/em/api/award/options/activate');
                return activatePromise.set().$promise;
            }

            vm.activateRS = function(grantId) {
                var activatePromise = gatewaySvc.createResourceWithParams('/em/api/award/rs/:id/activate', { id: grantId });
                return activatePromise.update().$promise;
            }

            vm.activateRsAwards = function (grantIds: number[]) {
                var activatePromise = gatewaySvc.createResourceWithParams('/em/api/award/rs/activate', null, true);
                return activatePromise.update(grantIds).$promise;
            }

            vm.activateOption = function(grantId) {
                var activatePromise = gatewaySvc.createResourceWithParams('/em/api/award/options/:id/activate', { id: grantId });
                return activatePromise.update().$promise;
            }

            // view/process event for RS
            vm.getEventOptionsForRS = function() {
                var apiResource = gatewaySvc.createResource('/em/api/transaction/rsevents/options');
                var getPromise = apiResource.query().$promise;
                return getPromise;
            }

            vm.getAwardsForRS = function(eventFilters) {
                var apiResource = gatewaySvc.createResourceWithParams('/em/api/transaction/rsevents/awards', { eventFilters: eventFilters });
                var getPromise = apiResource.query().$promise;
                return getPromise;
            }

            vm.processAwardsForRS = function(processInterimSelectedAward) {
                var apiResource = gatewaySvc.createResource('/em/api/transaction/rsevents/awards/process');
                var savePromise = apiResource.set(processInterimSelectedAward).$promise;
                return savePromise;
            }

            // view/process event for performance
            vm.getEventTypesForPerf = function() {
                var apiResource = gatewaySvc.createResource('/em/api/transaction/perfevents/options');
                var getPromise = apiResource.query().$promise;
                return getPromise;
            }

            vm.getRecordsForPerfEvents = function(processPerfAwardFilters) {
                var apiResource = gatewaySvc.createResourceWithParams('/em/api/transaction/perfevents/awards', { processPerfAwardFilters: processPerfAwardFilters });
                var getPromise = apiResource.query().$promise;
                return getPromise;
            }

            vm.processPerfEvents = function(processPerformanceAward, performanceEventType, performanceAwardType, performanceFactor) {
                var apiResource = gatewaySvc.createResourceWithParams('/em/api/transaction/perfevents/awards/process',
                    { performanceEventType: performanceEventType, performanceAwardType: performanceAwardType, performanceFactor: performanceFactor });
                var savePromise = apiResource.set(processPerformanceAward).$promise;
                return savePromise;
            }

            // view/process event for piu
            vm.getEventTypesForPiu = () => {
                const apiResource = gatewaySvc.createResource('/em/api/transaction/pievents/options');
                const getPromise = apiResource.query().$promise;
                return getPromise;
            }

            vm.getRecordsForPerfPiuEvents = (processPerfAwardFilters) => {
                const apiResource = gatewaySvc.createResourceWithParams('/em/api/transaction/piperfevents/awards', { processPerfAwardFilters: processPerfAwardFilters });
                const getPromise = apiResource.query().$promise;
                return getPromise;
            }

            vm.processPerfPiuEvents = (processPerformanceAward, performanceEventType, performanceAwardType, performanceFactor) => {
                const apiResource = gatewaySvc.createResourceWithParams('/em/api/transaction/piperfevents/awards/process',
                    { performanceEventType: performanceEventType, performanceAwardType: performanceAwardType, performanceFactor: performanceFactor });
                const savePromise = apiResource.set(processPerformanceAward).$promise;
                return savePromise;
            }

            vm.getRecordsForPiuEvents = (eventFilters) => {
                const apiResource = gatewaySvc.createResourceWithParams('/em/api/transaction/pievents/awards', { eventFilters: eventFilters });
                const getPromise = apiResource.query().$promise;
                return getPromise;
            }

            vm.processPiuEvents = (processInterimSelectedAward) => {
                const apiResource = gatewaySvc.createResource('/em/api/transaction/pievents/awards/process');
                const savePromise = apiResource.set(processInterimSelectedAward).$promise;
                return savePromise;
            }

            vm.getRecordsForPiuRepurchase = (eventFilters) => {
                const apiResource = gatewaySvc.createResourceWithParams('/em/api/transaction/piurepurchases/awards', { eventFilters: eventFilters});
                const getPromise = apiResource.query().$promise;
                return getPromise;
            }

            vm.processPiuRepurchase = (processInterimSelectedAward) => {
                const apiResource = gatewaySvc.createResourceWithParams('/em/api/transaction/piurepurchases/awards/process', null);
                const savePromise = apiResource.set(processInterimSelectedAward).$promise;
                return savePromise;
            }


            vm.deleteTaxableEvents = function(taxableEventId) {
                var apiResource = gatewaySvc.createResourceWithParams('/em/api/transaction/rsevents/delete/:id', { id: taxableEventId });
                return apiResource.delete().$promise;
            }

            vm.deleteExercise = function(exerciseId) {
                var apiResource = gatewaySvc
                    .createResourceWithParams("/em/api/transaction/exercise/:id", { id: exerciseId });
                return apiResource.delete().$promise;
            };

            vm.deletePiuRepurchase = (repurchaseEventId: number): ng.IHttpPromise<any> => {
                let res = gatewaySvc.createResourceWithParams('/em/api/transaction/piurepurchases/delete/:id', { id: repurchaseEventId });
                return res.delete().$promise;
            }

            vm.getPPTOptions = function() {
                var getOptionsResource = gatewaySvc.createResource('/EM/api/equityholder/options');
                return getOptionsResource.query().$promise;
            }

            // grant action status update (used in view grant package)
            vm.updateGrantActionStatusForRs = function(awardId, specialInstructionsCode, statusCode) {
                var apiResource = gatewaySvc.createResourceWithParams('/em/api/communication/ogc/rs/actionStatus/:awardId', { awardId: awardId, statusCode: statusCode });
                return apiResource.update(specialInstructionsCode).$promise;
            }

            vm.updateGrantActionStatusForOption = function(grantId, specialInstructionsCode, statusCode) {
                var apiResource = gatewaySvc.createResourceWithParams('/em/api/communication/ogc/option/actionStatus/:grantId', { grantId: grantId, statusCode: statusCode });
                return apiResource.update(specialInstructionsCode).$promise;
            }

            vm.getResidenceAddressHistory = function(equityHolderId) {
                var getResidenceAddressResource = gatewaySvc.createResourceWithParams('/em/api/equityholder/:id/residenceaddress', { id: equityHolderId });
                return getResidenceAddressResource.query().$promise;
            }

            vm.getGrantPackageResponseForOption = function(grantId) {
                var apiResource = gatewaySvc.createResourceWithParams('/em/api/communication/ogc/option/grantPackageResponse/:grantId', { grantId: grantId });
                return apiResource.query().$promise;
            }

            vm.getGrantPackageResponseForRs = function(awardId) {
                var apiResource = gatewaySvc.createResourceWithParams('/em/api/communication/ogc/rs/grantPackageResponse/:awardId', { awardId: awardId });
                return apiResource.query().$promise;
            }

            vm.getGrantPriceForISO = function(models) {
                var apiResource = gatewaySvc.createResource('/em/api/award/iso/setgrantprice');
                return apiResource.set(models).$promise;
            };

            // deu vesting schedule
            vm.getDEUVestingScheduleDetails = function(divEquivId) {
                var apiResource = gatewaySvc.createResourceWithParams('/em/api/dividends/:id/deuvestingscheduledetails', { id: divEquivId });
                return apiResource.query().$promise;
            }

            vm.getDEVestingSegments = function(divEquivId, asOfDate) {
                var apiResource = gatewaySvc
                    .createResourceWithParams('/em/api/dividends/:id/devestingsegments', { id: divEquivId, asOfDate: asOfDate });
                return apiResource.query().$promise;
            }

            //get deu cancellation details
            vm.getDeuCancellationDetails = function(awardId, asOfDate) {
                var apiResource = gatewaySvc
                    .createResourceWithParams('/em/api/dividends/dividendequivalent/:awardId/cancellation', { awardId: awardId, asOfDate: asOfDate });
                return apiResource.query().$promise;
            }

            vm.updateDEUVestingScheduleDetails = function(deVestingScheduleDetails) {
                var apiResource = gatewaySvc
                    .createResourceWithParams('/em/api/dividends/:id/deuvestingscheduledetails', { id: deVestingScheduleDetails.divEquivId, asOfDate: deVestingScheduleDetails.selectedAsOfDate });
                return apiResource.update(deVestingScheduleDetails).$promise;
            }

            vm.getAvailableSharesToCancelForAwards = function(awardId, cancellationDate) {
                var apiResource = gatewaySvc.createResourceWithParams('/em/api/award/cancellation/availablesharestocancel', { cancellationDate: cancellationDate, awardId: awardId }, false);
                var promise = apiResource.query().$promise;
                return promise;
            };

            vm.getDividendEquivalentOptions = function(planId) {
                var dividendEquivalentOptionsResource =
                    gatewaySvc.createResourceWithParams('/em/api/plan/detail/:id/DividendEquivalentConfigurations',
                        { id: planId });
                var dividendEquivalentOptionsPromise = dividendEquivalentOptionsResource.query().$promise;
                return dividendEquivalentOptionsPromise;
            };

            vm.updateAwardCancellationDetails = function(awardId, simpleCancellationDto) {
                var resource = gatewaySvc.createResourceWithParams('/em/api/award/rs/:id/cancel/detail', { id: awardId });
                return resource.set(simpleCancellationDto).$promise;
            };


            vm.cancelAward = function(awardId, cancellation) {
                var resource = gatewaySvc.createResourceWithParams('/em/api/award/rs/:id/cancel/', { id: awardId });
                return resource.set(cancellation).$promise;
            };


            vm.updatePerformanceRsCancellationDetails = function(awardId, simpleCancellationDto) {
                var resource = gatewaySvc.createResourceWithParams('/em/api/award/perfrs/:id/cancel/detail', { id: awardId });
                return resource.set(simpleCancellationDto).$promise;
            };


            vm.cancelPerformanceAward = function(awardId, cancellation) {
                var resource = gatewaySvc.createResourceWithParams('/em/api/award/perfrs/:id/cancel/', { id: awardId });
                return resource.set(cancellation).$promise;
            };


            vm.updateOptionCancellationDetails = function(grantId, simpleCancellationDto) {
                var resource = gatewaySvc.createResourceWithParams('/em/api/award/option/:id/cancel/detail', { id: grantId });
                return resource.set(simpleCancellationDto).$promise;
            };

            vm.cancelOption = function(grantId, cancellation) {
                var resource = gatewaySvc.createResourceWithParams('/em/api/award/options/:id/cancel', { id: grantId });
                return resource.set(cancellation).$promise;
            };

            vm.cancelPerformanceOption = function(grantId, cancellation) {
                var resource = gatewaySvc.createResourceWithParams('/em/api/award/perfoptions/:id/cancel', { id: grantId });
                return resource.set(cancellation).$promise;
            };

            // Performance Cycle Segment
            vm.updateVestingSchedPromise = function(vestSchedObj, vestingSchedId) {
                var resource =
                    gatewaySvc.createResourceWithParams('/em/api/award/vestingschedules/dateperformancefactor/:id', { id: vestingSchedId });
                return resource.update(vestSchedObj).$promise;
            };

            vm.deleteAwardCancellations = function(awardId, cancellationId) {
                var resource = gatewaySvc.createResourceWithParams('/em/api/award/rs/:id/cancel/:cancellationId', { id: awardId, cancellationId: cancellationId });
                return resource.delete().$promise;
            };

            vm.deletePerformanceAwardCancellations = function(awardId, cancellationId) {
                var resource = gatewaySvc.createResourceWithParams('/em/api/award/perfrs/:id/cancel/:cancellationId', { id: awardId, cancellationId: cancellationId });
                return resource.delete().$promise;
            };

            vm.deleteOptionCancellations = function(grantId, cancellationId) {
                var resource = gatewaySvc.createResourceWithParams('/em/api/award/options/:id/cancel/:cancellationId', { id: grantId, cancellationId: cancellationId });
                return resource.delete().$promise;
            };

        }

    })();
}