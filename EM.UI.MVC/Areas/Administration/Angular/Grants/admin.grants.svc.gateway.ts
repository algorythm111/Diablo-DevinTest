class GrantGateway {

    static readonly $inject = [
        "$resource",
        "gatewaySvc",
        "$q"
    ];

    constructor(
        private readonly $resource: ng.resource.IResourceService,
        private readonly gatewaySvc: GatewayService,
        private readonly $q: IQService
    ) {
    }

    public getAllGrantsList(pageSize, grantsLoaded, awardsLoaded, asOfDate, filters, sort, loadAll) {
        const grantListResource = this.gatewaySvc.createResourceWithParams('/em/api/awards', {
            pageSize: pageSize, grantsLoaded: grantsLoaded, awardsLoaded: awardsLoaded,
            asOfDate: asOfDate, filters: filters, sort: sort, loadAll: loadAll
        });
        const deferredValue = this.$q.defer();
        const actualPromise = grantListResource.query().$promise;
        actualPromise.then((result) => {
            deferredValue.resolve(result);
        });
        return deferredValue.promise;
    }

    public getGrantList(pageSize, pageNum, filters, sort) {
        const grantListResource = this.gatewaySvc.createResourceWithParams('/em/api/award/options', {
            page: pageNum,
            pageSize: pageSize,
            filters: filters,
            sort: sort
        });
        const deferredValue = this.$q.defer();
        const actualPromise = grantListResource.query().$promise;
        actualPromise.then((result) => {
            deferredValue.resolve(result);
        });
        return deferredValue.promise;
    }

    public getPerformanceGrantList(pageSize, pageNum, filters, sort) {
        const grantPerfListResource = this.gatewaySvc.createResourceWithParams('/em/api/award/perfoptions', {
            page: pageNum,
            pageSize: pageSize,
            filters: filters,
            sort: sort
        });
        const deferredValue = this.$q.defer();
        const actualPromise = grantPerfListResource.query().$promise;
        actualPromise.then((result) => {
            deferredValue.resolve(result);
        });
        return deferredValue.promise;
    }

    public getRestrictedAwardList(pageSize, pageNum, filters, sort) {
        const rsListResource = this.gatewaySvc.createResourceWithParams('/em/api/award/rs', {
            page: pageNum,
            pageSize: pageSize,
            filters: filters,
            sort: sort
        });
        const deferredValue = this.$q.defer();
        const actualPromise = rsListResource.query().$promise;
        actualPromise.then((result) => {
            deferredValue.resolve(result);
        });
        return deferredValue.promise;
    }

    public getPerformanceRestrictedAwardList(pageSize, pageNum, filters, sort) {
        const perfRsListResource = this.gatewaySvc.createResourceWithParams('/em/api/award/perfrs', {
            page: pageNum,
            pageSize: pageSize,
            filters: filters,
            sort: sort
        });
        const deferredValue = this.$q.defer();
        const actualPromise = perfRsListResource.query().$promise;
        actualPromise.then((result) => {
            deferredValue.resolve(result);
        });
        return deferredValue.promise;
    }

    public getGrant(grantId) {
        const apiResource = this.gatewaySvc.createResourceWithParams('/em/api/award/options/:id', {id: grantId});
        const grantPromise = apiResource.query().$promise;
        return grantPromise;
    }

    public getGrantAttributesForAutocomplete() {
        const apiResource = this.gatewaySvc.createResourceWithParams('/em/api/GrantAttribute/Autocomplete');
        return apiResource.query().$promise;
    }

    public getPerformanceGrant(grantId) {
        const apiResource = this.gatewaySvc.createResourceWithParams('/em/api/award/perfoptions/:id', {id: grantId});
        const grantPromise = apiResource.query().$promise;
        return grantPromise;
    }

    public getAward(grantId) {
        const apiResource = this.gatewaySvc.createResourceWithParams('/em/api/award/rs/:id', {id: grantId});
        const grantPromise = apiResource.query().$promise;
        return grantPromise;
    }

    public getPerformanceAward(grantId) {
        const apiResource = this.gatewaySvc.createResourceWithParams('/em/api/award/perfrs/:id', {id: grantId});
        const grantPromise = apiResource.query().$promise;
        return grantPromise;
    }

    public getAwardOptions() {
        const apiResource = this.gatewaySvc.createResource('/em/api/award/awardoptions');
        const grantPromise = apiResource.query().$promise;
        return grantPromise;
    }

    public getMobilityTaxItems(grantId, mobilitySetting, isOptionGrant) {
        const apiResource = this.gatewaySvc.createResourceWithParams('/em/api/award/options/:id/mobilitytaxitems', {
            id: grantId,
            mobilitySetting: mobilitySetting,
            isOptionGrant: isOptionGrant
        });
        const grantPromise = apiResource.query().$promise;
        return grantPromise;
    }

    public getMarketPrice(asOfDate, stockOptionPlanId, grantType) {
        const apiResource = this.gatewaySvc.createResourceWithParams('/em/api/securities/detail/marketprice', {
            asOfDate: asOfDate,
            stockOptionPlanId: stockOptionPlanId,
            grantType: grantType
        }, false);
        const grantPromise = apiResource.query().$promise;
        return grantPromise;
    }

    public getCurrencyExchangeRateResourse(from: string, to: string, date: Date) {
        const res = this.$resource<Primitive<number>>('/EM/api/currency/rate', {}, {
            query: { method: 'get', isArray: false, cancellable: true, headers: this.gatewaySvc.defaultCsrfAuth() }
        });

        return res.query({ from: from, to: to, date: date });
    }

    public getAwardSharesOutstanding(awardId, asOfDate) {
        const sharesOutstandingResource = this.gatewaySvc.createResourceWithParams('/EM/api/award/outstanding/awards/:awardId', {
            awardId: awardId,
            asOfDate: asOfDate
        });
        return sharesOutstandingResource.query().$promise;
    }

    public getOptionsSharesOutstanding(awardId, asOfDate) {
        const sharesOutstandingResource = this.gatewaySvc.createResourceWithParams('/EM/api/award/outstanding/options/:awardId', {
            awardId: awardId,
            asOfDate: asOfDate
        });
        return sharesOutstandingResource.query().$promise;
    }

    public getPlan(planId) {
        const planDetailResource = this.gatewaySvc.createResourceWithParams('/EM/api/plan/detail/:id', {id: planId});
        return planDetailResource.query().$promise;
    }

    public getTaxableEvents(awardId) {
        const taxableEventsResource = this.gatewaySvc.createResourceWithParams('/em/api/award/rs/:id/taxevent', {id: awardId});
        const taxableEventsPromise = taxableEventsResource.query().$promise;
        return taxableEventsPromise;
    }

    public getSecurityTransactions(awardId) {
        const securityTransactionsResource = this.gatewaySvc.createResourceWithParams('/em/api/award/rs/:id/securitytransactions', {id: awardId});
        const securityTransactionsPromise = securityTransactionsResource.query().$promise;
        return securityTransactionsPromise;
    }

    public getDividendEquivalents(awardId) {
        const dividendEquivalentsResource = this.gatewaySvc.createResourceWithParams('/em/api/award/rs/:id/deu', {id: awardId});
        const dividendEquivalentsPromise = dividendEquivalentsResource.query().$promise;
        return dividendEquivalentsPromise;
    }

    public getDividendEquivalentsCashAccrued(awardId): ng.IHttpPromise<admin.grants.IDividendEquivalentCashAccruedDTO[]> {
        const dividendEquivalentsCashAccruedResource = this.gatewaySvc.createResourceWithParams('/em/api/award/rs/:id/deuCashAccrued', {id: awardId});
        const dividendEquivalentsCashAccruedPromise = dividendEquivalentsCashAccruedResource.query().$promise;
        return dividendEquivalentsCashAccruedPromise;
    }

    public getPiuRepurchaseEvents(awardId): ng.IHttpPromise<admin.grants.IPiuRepurchaseEventDTO[]> {
        const piuRepurchaseEventsResource = this.gatewaySvc.createResourceWithParams('/em/api/award/rs/:id/piuRepurchaseEvents', {id: awardId});
        return piuRepurchaseEventsResource.query().$promise
            .then((result: ng.IHttpResponse<admin.grants.IPiuRepurchaseEventDTO[]>) => {
                result.data.forEach(dto => {
                    dto.processedEventDate = new Date(dto.processedEventDate);
                    dto.repurchaseDate = new Date(dto.repurchaseDate);
                    dto.scheduledDate = new Date(dto.scheduledDate);
                });
                return result;
            });
    }

    public getExercises(awardId) {
        const exercisesResource = this.gatewaySvc.createResourceWithParams('/em/api/award/options/:id/exercises', {id: awardId});
        const exercisesPromise = exercisesResource.query().$promise;
        return exercisesPromise;
    }

    public iso422Adjust(grantId) {
        const isoPromise = this.gatewaySvc.createResourceWithParams('/em/api/award/options/:id/iso422adjust', {id: grantId});
        return isoPromise.update().$promise;
    }

    public validateIso422d(grantId) {
        const isValidResource = this.gatewaySvc.createResourceWithParams('/em/api/award/options/iso/:id/validateIso422d', {id: grantId});
        const isValidPromise = isValidResource.query().$promise;
        return isValidPromise;
    }

    // create (post)
    // create new stock options
    public createISO(newGrantDTO, isValidateOnly, isCancelReplace, alsoValidateIRC422) {
        const createNewGrantResource = this.gatewaySvc.createResourceWithParams('/em/api/award/options/iso', {
            isValidateOnly: isValidateOnly,
            isCancelReplace: isCancelReplace,
            alsoValidateIRC422: alsoValidateIRC422
        });
        return createNewGrantResource.set(newGrantDTO).$promise;
    }

    public createNQSO(newGrantDTO, isValidateOnly, isCancelReplace) {
        const createNewGrantResource = this.gatewaySvc.createResourceWithParams('/em/api/award/options/nqso', {
            isValidateOnly: isValidateOnly,
            isCancelReplace: isCancelReplace
        });
        return createNewGrantResource.set(newGrantDTO).$promise;
    }

    public createSSAR(newGrantDTO, isValidateOnly, isCancelReplace) {
        const createNewGrantResource = this.gatewaySvc.createResourceWithParams('/em/api/award/options/ssar', {
            isValidateOnly: isValidateOnly,
            isCancelReplace: isCancelReplace
        });
        return createNewGrantResource.set(newGrantDTO).$promise;
    }

    public createCSAR(newGrantDTO, isValidateOnly, isCancelReplace) {
        const createNewGrantResource = this.gatewaySvc.createResourceWithParams('/em/api/award/options/csar', {
            isValidateOnly: isValidateOnly,
            isCancelReplace: isCancelReplace
        });
        return createNewGrantResource.set(newGrantDTO).$promise;
    }

    // create new restricted awards
    public createRSU(newGrantDTO, isValidateOnly, isCancelReplace) {
        const createNewGrantResource = this.gatewaySvc.createResourceWithParams('/em/api/award/rs/rsu', {
            isValidateOnly: isValidateOnly,
            isCancelReplace: isCancelReplace
        });
        return createNewGrantResource.set(newGrantDTO).$promise;
    }

    public createRSA(newGrantDTO, isValidateOnly, isCancelReplace) {
        const createNewGrantResource = this.gatewaySvc.createResourceWithParams('/em/api/award/rs/rsa', {
            isValidateOnly: isValidateOnly,
            isCancelReplace: isCancelReplace
        });
        return createNewGrantResource.set(newGrantDTO).$promise;
    }

    public createRSP(newGrantDTO, isValidateOnly, isCancelReplace) {
        const createNewGrantResource = this.gatewaySvc.createResourceWithParams('/em/api/award/rs/rsp', {
            isValidateOnly: isValidateOnly,
            isCancelReplace: isCancelReplace
        });
        return createNewGrantResource.set(newGrantDTO).$promise;
    }

    public createCRSU(newGrantDTO, isValidateOnly, isCancelReplace) {
        const createNewGrantResource = this.gatewaySvc.createResourceWithParams('/em/api/award/rs/crsu', {
            isValidateOnly: isValidateOnly,
            isCancelReplace: isCancelReplace
        });
        return createNewGrantResource.set(newGrantDTO).$promise;
    }

    public createPIU(newGrantDTO, isValidateOnly, isCancelReplace) {
        const createNewGrantResource = this.gatewaySvc.createResourceWithParams('/em/api/award/pi/piu', {
            isValidateOnly: isValidateOnly,
            isCancelReplace: isCancelReplace
        });
        return createNewGrantResource.set(newGrantDTO).$promise;
    }

    // create new performance awards
    public createCPSUB(newGrantDTO, isValidateOnly, isCancelReplace) {
        const createNewGrantResource = this.gatewaySvc.createResourceWithParams('/em/api/award/perfrs/cpsub', {
            isValidateOnly: isValidateOnly,
            isCancelReplace: isCancelReplace
        });
        return createNewGrantResource.set(newGrantDTO).$promise;
    }

    public createCPSUM(newGrantDTO, isValidateOnly, isCancelReplace) {
        const createNewGrantResource = this.gatewaySvc.createResourceWithParams('/em/api/award/perfrs/cpsum', {
            isValidateOnly: isValidateOnly,
            isCancelReplace: isCancelReplace
        });
        return createNewGrantResource.set(newGrantDTO).$promise;
    }

    public createPSSB(newGrantDTO, isValidateOnly, isCancelReplace) {
        const createNewGrantResource = this.gatewaySvc.createResourceWithParams('/em/api/award/perfrs/pssb', {
            isValidateOnly: isValidateOnly,
            isCancelReplace: isCancelReplace
        });
        return createNewGrantResource.set(newGrantDTO).$promise;
    }

    public createPSSM(newGrantDTO, isValidateOnly, isCancelReplace) {
        const createNewGrantResource = this.gatewaySvc.createResourceWithParams('/em/api/award/perfrs/pssm', {
            isValidateOnly: isValidateOnly,
            isCancelReplace: isCancelReplace
        });
        return createNewGrantResource.set(newGrantDTO).$promise;
    }

    public createPSUB(newGrantDTO, isValidateOnly, isCancelReplace) {
        const createNewGrantResource = this.gatewaySvc.createResourceWithParams('/em/api/award/perfrs/psub', {
            isValidateOnly: isValidateOnly,
            isCancelReplace: isCancelReplace
        });
        return createNewGrantResource.set(newGrantDTO).$promise;
    }

    public createPSUM(newGrantDTO, isValidateOnly, isCancelReplace) {
        const createNewGrantResource = this.gatewaySvc.createResourceWithParams('/em/api/award/perfrs/psum', {
            isValidateOnly: isValidateOnly,
            isCancelReplace: isCancelReplace
        });
        return createNewGrantResource.set(newGrantDTO).$promise;
    }

    public createPPIU(newGrantDTO, isValidateOnly, isCancelReplace) {
        const createNewGrantResource = this.gatewaySvc.createResourceWithParams('/em/api/award/perfpi/piu', {
            isValidateOnly: isValidateOnly,
            isCancelReplace: isCancelReplace
        });
        return createNewGrantResource.set(newGrantDTO).$promise;
    }

    // isodd CRUD
    public createISODD(awardId, isoddDTO) {
        const isoddResource = this.gatewaySvc.createResourceWithParams('/em/api/award/options/:id/isodd', {id: awardId});
        const isoddPromise = isoddResource.set(isoddDTO).$promise;
        return isoddPromise;
    }

    public getISODDs(awardId) {
        const isoddsResource = this.gatewaySvc.createResourceWithParams('/em/api/award/options/:id/isodd', {id: awardId});
        const isoddsPromise = isoddsResource.query().$promise;
        return isoddsPromise;
    }

    public updateISODD(awardId, isoddId, isoddDTO) {
        const isoddResource = this.gatewaySvc.createResourceWithParams('/em/api/award/options/:id/isodd/:isoddid', {
            id: awardId,
            isoddid: isoddId
        });
        const isoddPromise = isoddResource.update(isoddDTO).$promise;
        return isoddPromise;
    }

    public deleteISODD(awardId, isoddId) {
        const isoddResource = this.gatewaySvc.createResourceWithParams('/em/api/award/options/:id/isodd/:isoddid', {
            id: awardId,
            isoddid: isoddId
        });
        const isoddPromise = isoddResource.delete().$promise;
        return isoddPromise;
    }


    // delete grants
    public deleteOption(grantId) {
        const deleteOptionResource = this.gatewaySvc.createResourceWithParams('/em/api/award/options/:id', {id: grantId});
        return deleteOptionResource.delete().$promise;
    }

    public deletePerformanceOption(grantId) { //PNQ
        const deleteOptionResource = this.gatewaySvc.createResourceWithParams('/em/api/award/perfoptions/:id', {id: grantId});
        return deleteOptionResource.delete().$promise;
    }

    public deleteRestrictedAward(grantId) {
        const deleteOptionResource = this.gatewaySvc.createResourceWithParams('/em/api/award/rs/:id', {id: grantId});
        return deleteOptionResource.delete().$promise;
    }

    public deletePerformanceAward(grantId) {
        const deleteOptionResource = this.gatewaySvc.createResourceWithParams('/em/api/award/perfrs/:id', {id: grantId});
        return deleteOptionResource.delete().$promise;
    }

    public deletePiuAward(grantId) {
        const deleteOptionResource = this.gatewaySvc.createResourceWithParams('/em/api/award/pi/:id', {id: grantId});
        return deleteOptionResource.delete().$promise;
    }

    public deletePpiuAward(grantId) {
        const deleteOptionResource = this.gatewaySvc.createResourceWithParams('/em/api/award/perfpi/:id', {id: grantId});
        return deleteOptionResource.delete().$promise;
    }

    // update grants
    // performance option
    public updatePNQ(grantId, pnqObj) {
        const updateResource = this.gatewaySvc.createResourceWithParams('/em/api/award/perfoptions/pnq/:id', {id: grantId});
        const updatePromise = updateResource.update(pnqObj).$promise;
        return updatePromise;
    }

    // restricted awards
    public updateRSU(grantId, rsuObj) {
        const updateResource = this.gatewaySvc.createResourceWithParams('/em/api/award/rs/rsu/:id', {id: grantId});
        const updatePromise = updateResource.update(rsuObj).$promise;
        return updatePromise;
    }

    public updateRSA(grantId, rsaObj) {
        const updateResource = this.gatewaySvc.createResourceWithParams('/em/api/award/rs/rsa/:id', {id: grantId});
        const updatePromise = updateResource.update(rsaObj).$promise;
        return updatePromise;
    }

    public updateRSP(grantId, rspObj) {
        const updateResource = this.gatewaySvc.createResourceWithParams('/em/api/award/rs/rsp/:id', {id: grantId});
        const updatePromise = updateResource.update(rspObj).$promise;
        return updatePromise;
    }

    public updateCRSU(grantId, crsuObj) {
        const updateResource = this.gatewaySvc.createResourceWithParams('/em/api/award/rs/crsu/:id', {id: grantId});
        const updatePromise = updateResource.update(crsuObj).$promise;
        return updatePromise;
    }

    public updatePIU(grantId, piuObj) {
        const updateResource = this.gatewaySvc.createResourceWithParams('/em/api/award/pi/piu/:id', {id: grantId});
        const updatePromise = updateResource.update(piuObj).$promise;
        return updatePromise;
    }

    // performance awards
    public updateCPSUB(grantId, cpsubObj) {
        const updateResource = this.gatewaySvc.createResourceWithParams('/em/api/award/perfrs/cpsub/:id', {id: grantId});
        const updatePromise = updateResource.update(cpsubObj).$promise;
        return updatePromise;
    }

    public updateCPSUM(grantId, cpsumObj) {
        const updateResource = this.gatewaySvc.createResourceWithParams('/em/api/award/perfrs/cpsum/:id', {id: grantId});
        const updatePromise = updateResource.update(cpsumObj).$promise;
        return updatePromise;
    }

    public updatePSSB(grantId, pssbObj) {
        const updateResource = this.gatewaySvc.createResourceWithParams('/em/api/award/perfrs/pssb/:id', {id: grantId});
        const updatePromise = updateResource.update(pssbObj).$promise;
        return updatePromise;
    }

    public updatePSSM(grantId, pssmObj) {
        const updateResource = this.gatewaySvc.createResourceWithParams('/em/api/award/perfrs/pssm/:id', {id: grantId});
        const updatePromise = updateResource.update(pssmObj).$promise;
        return updatePromise;
    }

    public updatePSUB(grantId, psubObj) {
        const updateResource = this.gatewaySvc.createResourceWithParams('/em/api/award/perfrs/psub/:id', {id: grantId});
        const updatePromise = updateResource.update(psubObj).$promise;
        return updatePromise;
    }

    public updatePSUM(grantId, psumObj) {
        const updateResource = this.gatewaySvc.createResourceWithParams('/em/api/award/perfrs/psum/:id', {id: grantId});
        const updatePromise = updateResource.update(psumObj).$promise;
        return updatePromise;
    }

    public updatePPIU(grantId, ppiuObj) {
        const updateResource = this.gatewaySvc.createResourceWithParams('/em/api/award/perfpi/piu/:id', {id: grantId});
        const updatePromise = updateResource.update(ppiuObj).$promise;
        return updatePromise;
    }

    // options
    public updateISO(grantId, isoObj) {
        const updateResource = this.gatewaySvc.createResourceWithParams('/em/api/award/options/iso/:id', {id: grantId});
        const updatePromise = updateResource.update(isoObj).$promise;
        return updatePromise;
    }

    public updateNQSO(grantId, nqsoObj) {
        const updateResource = this.gatewaySvc.createResourceWithParams('/em/api/award/options/nqso/:id', {id: grantId});
        const updatePromise = updateResource.update(nqsoObj).$promise;
        return updatePromise;
    }

    public updateSSAR(grantId, ssarObj) {
        const updateResource = this.gatewaySvc.createResourceWithParams('/em/api/award/options/ssar/:id', {id: grantId});
        const updatePromise = updateResource.update(ssarObj).$promise;
        return updatePromise;
    }

    public updateCSAR(grantId, csarObj) {
        const updateResource = this.gatewaySvc.createResourceWithParams('/em/api/award/options/csar/:id', {id: grantId});
        const updatePromise = updateResource.update(csarObj).$promise;
        return updatePromise;
    }

    // create performance options
    public createPNQ(newGrantDTO, isValidateOnly, isCancelReplace) {
        const createNewGrantResource = this.gatewaySvc.createResourceWithParams('/em/api/award/perfoptions/pnq', {
            isValidateOnly: isValidateOnly,
            isCancelReplace: isCancelReplace
        });
        return createNewGrantResource.set(newGrantDTO).$promise;
    }

    public getDocuments(grantPackageCodeId) {
        const apiResource = this.gatewaySvc.createResourceWithParams('/em/api/communication/ogc/grantpackagedetails/:id', {id: grantPackageCodeId});
        const getPromise = apiResource.query().$promise;
        return getPromise;
    }

    public getDocumentFile(documentId, viewGrantPackage, grantId, grantType) {
        const apiResource = this.gatewaySvc.createResourceWithParams('/em/api/communication/ogc/:documentId/file',
            {
                documentId: documentId,
                viewGrantPackage: viewGrantPackage,
                grantId: grantId,
                grantType: grantType
            }, false, false, true);
        const getPromise = apiResource.query().$promise;
        return getPromise;
    }

    //get participant list promise (speically need this for now)
    public getParticipantListPromise(pageSize, pageNum, asOfDate, filters, sort) {
        const parsedDate = asOfDate.toJSON().slice(0, 10);
        const participantListResource = this.gatewaySvc.createResourceWithParams('/em/api/equityholders', {
            asOfDate: parsedDate,
            page: pageNum,
            pageSize: pageSize,
            filters: filters,
            sort: sort
        });
        const deferredValue = this.$q.defer();
        const actualPromise = participantListResource.query().$promise;
        actualPromise.then((result) => {
            deferredValue.resolve(result); // not using .data as we want the metadata
        });
        return deferredValue.promise;
    }

    // cancellations
    public cancelOptions(grantId, cancellationDate) {
        const cancelOptionsPromise = this.gatewaySvc.createResourceWithParams('/em/api/award/options/:id/cancel', {id: grantId});
        return cancelOptionsPromise.update(cancellationDate).$promise;
    }

    public cancelPerformanceOptions(grantId, cancellationDate) {
        const cancelPerfOptionsPromise = this.gatewaySvc.createResourceWithParams('/em/api/award/perfoptions/:id/cancel', {id: grantId});
        return cancelPerfOptionsPromise.update(cancellationDate).$promise;
    }

    public cancelRestrictedAwards(grantId, sharesToCancel, cancellationDate) {
        const cancelRestrictedAwardPromise = this.gatewaySvc
            .createResourceWithParams('/em/api/award/rs/:id/cancel/:sharesToCancel',
                {id: grantId, sharesToCancel: sharesToCancel});
        return cancelRestrictedAwardPromise.update(cancellationDate).$promise;
    }

    public cancelPerformanceAwards(grantId, sharesToCancel, cancellationDate) {
        const cancelPerformanceAwardsPromise = this.gatewaySvc.createResourceWithParams('/em/api/award/perfrs/:id/cancel/:sharesToCancel', {
            id: grantId,
            sharesToCancel: sharesToCancel
        });
        return cancelPerformanceAwardsPromise.update(cancellationDate).$promise;
    }

    public modifyVestingSchedule(schedule) {
        const modifyPromise = this.gatewaySvc.createResource('/em/api/award/vestingschedules/modify');
        return modifyPromise.set(schedule).$promise;
    }

    public createNewVestingSchedule(schedule) {
        const createNewSchedulePromise = this.gatewaySvc.createResource('/em/api/award/vestingschedules/add');
        return createNewSchedulePromise.set(schedule).$promise;
    }

    public deleteVestingSchedule(vestingScheduleid, vestingStart) {
        const deletePromise = this.gatewaySvc.createResourceWithParams('/em/api/award/vestingschedules/:id/vestingschedule', {
            id: vestingScheduleid,
            asOf: vestingStart
        });
        return deletePromise.delete().$promise;
    }

    // activate RS and Options
    public activateAllRS() {
        const activatePromise = this.gatewaySvc.createResource('/em/api/award/rs/activate');
        return activatePromise.set().$promise;
    }

    public activateAllOptions() {
        const activatePromise = this.gatewaySvc.createResource('/em/api/award/options/activate');
        return activatePromise.set().$promise;
    }

    public activateRS(grantId) {
        const activatePromise = this.gatewaySvc.createResourceWithParams('/em/api/award/rs/:id/activate', {id: grantId});
        return activatePromise.update().$promise;
    }

    public activateRsAwards(grantIds: number[]) {
        const activatePromise = this.gatewaySvc.createResourceWithParams('/em/api/award/rs/activate', null, true);
        return activatePromise.update(grantIds).$promise;
    }

    public activateOption(grantId) {
        const activatePromise = this.gatewaySvc.createResourceWithParams('/em/api/award/options/:id/activate', {id: grantId});
        return activatePromise.update().$promise;
    }

    // view/process event for RS
    public getEventOptionsForRS() {
        const apiResource = this.gatewaySvc.createResource('/em/api/transaction/rsevents/options');
        const getPromise = apiResource.query().$promise;
        return getPromise;
    }

    public getAwardsForRS(eventFilters) {
        const apiResource = this.gatewaySvc.createResourceWithParams('/em/api/transaction/rsevents/awards', {eventFilters: eventFilters});
        const getPromise = apiResource.query().$promise;
        return getPromise;
    }

    public processAwardsForRS(processInterimSelectedAward) {
        const apiResource = this.gatewaySvc.createResource('/em/api/transaction/rsevents/awards/process');
        const savePromise = apiResource.set(processInterimSelectedAward).$promise;
        return savePromise;
    }

    // view/process event for performance
    public getEventTypesForPerf() {
        const apiResource = this.gatewaySvc.createResource('/em/api/transaction/perfevents/options');
        const getPromise = apiResource.query().$promise;
        return getPromise;
    }

    public getRecordsForPerfEvents(processPerfAwardFilters) {
        const apiResource = this.gatewaySvc.createResourceWithParams('/em/api/transaction/perfevents/awards', {processPerfAwardFilters: processPerfAwardFilters});
        const getPromise = apiResource.query().$promise;
        return getPromise;
    }

    public processPerfEvents(processPerformanceAward, performanceEventType, performanceAwardType, performanceFactor, overridecancellationDate) {
        const apiResource = this.gatewaySvc.createResourceWithParams('/em/api/transaction/perfevents/awards/process',
            {
                performanceEventType: performanceEventType,
                performanceAwardType: performanceAwardType,
                performanceFactor: performanceFactor,
                cancellationDate: overridecancellationDate
            });
        const savePromise = apiResource.set(processPerformanceAward).$promise;
        return savePromise;
    }

    // view/process event for piu
    public getEventTypesForPiu() {
        const apiResource = this.gatewaySvc.createResource('/em/api/transaction/pievents/options');
        const getPromise = apiResource.query().$promise;
        return getPromise;
    }

    public getRecordsForPerfPiuEvents(processPerfAwardFilters) {
        const apiResource = this.gatewaySvc.createResourceWithParams('/em/api/transaction/piperfevents/awards', { processPerfAwardFilters: processPerfAwardFilters });
        const getPromise = apiResource.query().$promise;
        return getPromise;
    }

    public processPerfPiuEvents(processPerformanceAward, performanceEventType, performanceAwardType, performanceFactor) {
        const apiResource = this.gatewaySvc.createResourceWithParams('/em/api/transaction/piperfevents/awards/process',
            { performanceEventType: performanceEventType, performanceAwardType: performanceAwardType, performanceFactor: performanceFactor });
        const savePromise = apiResource.set(processPerformanceAward).$promise;
        return savePromise;
    }

    public getRecordsForPiuEvents(eventFilters) {
        const apiResource = this.gatewaySvc.createResourceWithParams('/em/api/transaction/pievents/awards', { eventFilters: eventFilters });
        const getPromise = apiResource.query().$promise;
        return getPromise;
    }

    public processPiuEvents(processInterimSelectedAward) {
        const apiResource = this.gatewaySvc.createResource('/em/api/transaction/pievents/awards/process');
        const savePromise = apiResource.set(processInterimSelectedAward).$promise;
        return savePromise;
    }

    public getRecordsForPiuRepurchase(eventFilters) {
        const apiResource = this.gatewaySvc.createResourceWithParams('/em/api/transaction/piurepurchases/awards', { eventFilters: eventFilters });
        const getPromise = apiResource.query().$promise;
        return getPromise;
    }

    public processPiuRepurchase(processInterimSelectedAward) {
        const apiResource = this.gatewaySvc.createResourceWithParams('/em/api/transaction/piurepurchases/awards/process', null);
        const savePromise = apiResource.set(processInterimSelectedAward).$promise;
        return savePromise;
    }

    public deleteTaxableEvents(taxableEventId) {
        const apiResource = this.gatewaySvc.createResourceWithParams('/em/api/transaction/rsevents/delete/:id', {id: taxableEventId});
        return apiResource.delete().$promise;
    }

    public deleteExercise(exerciseId) {
        const apiResource = this.gatewaySvc
            .createResourceWithParams("/em/api/transaction/exercise/:id", {id: exerciseId});
        return apiResource.delete().$promise;
    }

    public deletePiuRepurchase(repurchaseEventId: number): ng.IHttpPromise<any> {
        let res = this.gatewaySvc.createResourceWithParams('/em/api/transaction/piurepurchases/delete/:id', { id: repurchaseEventId });
        return res.delete().$promise;
    }

    public getPPTOptions() {
        const getOptionsResource = this.gatewaySvc.createResource('/EM/api/equityholder/options');
        return getOptionsResource.query().$promise;
    }

    // grant action status update (used in view grant package)
    public updateGrantActionStatusForRs(awardId, specialInstructionsCode, statusCode) {
        const apiResource = this.gatewaySvc.createResourceWithParams('/em/api/communication/ogc/rs/actionStatus/:awardId', {
            awardId: awardId,
            statusCode: statusCode
        });
        return apiResource.update(specialInstructionsCode).$promise;
    }

    public updateGrantActionStatusForOption(grantId, specialInstructionsCode, statusCode) {
        const apiResource = this.gatewaySvc.createResourceWithParams('/em/api/communication/ogc/option/actionStatus/:grantId', {
            grantId: grantId,
            statusCode: statusCode
        });
        return apiResource.update(specialInstructionsCode).$promise;
    }

    public getResidenceAddressHistory(equityHolderId) {
        const getResidenceAddressResource = this.gatewaySvc.createResourceWithParams('/em/api/equityholder/:id/residenceaddress', {id: equityHolderId});
        return getResidenceAddressResource.query().$promise;
    }

    public getGrantPackageResponseForOption(grantId) {
        const apiResource = this.gatewaySvc.createResourceWithParams('/em/api/communication/ogc/option/grantPackageResponse/:grantId', {grantId: grantId});
        return apiResource.query().$promise;
    }

    public getGrantPackageResponseForRs(awardId) {
        const apiResource = this.gatewaySvc.createResourceWithParams('/em/api/communication/ogc/rs/grantPackageResponse/:awardId', {awardId: awardId});
        return apiResource.query().$promise;
    }

    public getGrantPriceForISO(models) {
        const apiResource = this.gatewaySvc.createResource('/em/api/award/iso/setgrantprice');
        return apiResource.set(models).$promise;
    }

    // deu vesting schedule
    public getDEUVestingScheduleDetails(divEquivId) {
        const apiResource = this.gatewaySvc.createResourceWithParams('/em/api/dividends/:id/deuvestingscheduledetails', {id: divEquivId});
        return apiResource.query().$promise;
    }

    public getDEVestingSegments(divEquivId, asOfDate) {
        const apiResource = this.gatewaySvc
            .createResourceWithParams('/em/api/dividends/:id/devestingsegments', {id: divEquivId, asOfDate: asOfDate});
        return apiResource.query().$promise;
    }

    //get deu cancellation details
    public getDeuCancellationDetails(awardId, asOfDate) {
        const apiResource = this.gatewaySvc
            .createResourceWithParams('/em/api/dividends/dividendequivalent/:awardId/cancellation', {
                awardId: awardId,
                asOfDate: asOfDate
            });
        return apiResource.query().$promise;
    }

    public updateDEUVestingScheduleDetails(deVestingScheduleDetails) {
        const apiResource = this.gatewaySvc
            .createResourceWithParams('/em/api/dividends/:id/deuvestingscheduledetails', {
                id: deVestingScheduleDetails.divEquivId,
                asOfDate: deVestingScheduleDetails.selectedAsOfDate
            });
        return apiResource.update(deVestingScheduleDetails).$promise;
    }

    public getAvailableSharesToCancelForAwards(awardId, cancellationDate) {
        const apiResource = this.gatewaySvc.createResourceWithParams('/em/api/award/cancellation/availablesharestocancel', {
            cancellationDate: cancellationDate,
            awardId: awardId
        }, false);
        const promise = apiResource.query().$promise;
        return promise;
    }

    public getDividendEquivalentOptions(planId) {
        const dividendEquivalentOptionsResource =
            this.gatewaySvc.createResourceWithParams('/em/api/plan/detail/:id/DividendEquivalentConfigurations',
                {id: planId});
        const dividendEquivalentOptionsPromise = dividendEquivalentOptionsResource.query().$promise;
        return dividendEquivalentOptionsPromise;
    }

    public updateAwardCancellationDetails(awardId, simpleCancellationDto) {
        const resource = this.gatewaySvc.createResourceWithParams('/em/api/award/rs/:id/cancel/detail', {id: awardId});
        return resource.set(simpleCancellationDto).$promise;
    }

    public cancelAward(awardId, cancellation) {
        const resource = this.gatewaySvc.createResourceWithParams('/em/api/award/rs/:id/cancel/', {id: awardId});
        return resource.set(cancellation).$promise;
    }


    public updatePerformanceRsCancellationDetails(awardId, simpleCancellationDto) {
        const resource = this.gatewaySvc.createResourceWithParams('/em/api/award/perfrs/:id/cancel/detail', {id: awardId});
        return resource.set(simpleCancellationDto).$promise;
    }

    public cancelPerformanceAward(awardId, cancellation) {
        const resource = this.gatewaySvc.createResourceWithParams('/em/api/award/perfrs/:id/cancel/', {id: awardId});
        return resource.set(cancellation).$promise;
    }


    public updateOptionCancellationDetails(grantId, simpleCancellationDto) {
        const resource = this.gatewaySvc.createResourceWithParams('/em/api/award/option/:id/cancel/detail', {id: grantId});
        return resource.set(simpleCancellationDto).$promise;
    }

    public cancelOption(grantId, cancellation) {
        const resource = this.gatewaySvc.createResourceWithParams('/em/api/award/options/:id/cancel', {id: grantId});
        return resource.set(cancellation).$promise;
    }

    public cancelPerformanceOption(grantId, cancellation) {
        const resource = this.gatewaySvc.createResourceWithParams('/em/api/award/perfoptions/:id/cancel', {id: grantId});
        return resource.set(cancellation).$promise;
    }

    public getOptionsCancellations(grantId) {
        const promise = this.gatewaySvc.createResourceWithParams('/em/api/award/options/:id/cancel', { id: grantId });
        return promise.query().$promise;
    }

    public getPerformanceOptionsCancellations(grantId) {
        const promise = this.gatewaySvc.createResourceWithParams('/em/api/award/perfoptions/:id/cancel', { id: grantId });
        return promise.query().$promise;
    }

    public getRestrictedAwardsCancellations(grantId) {
        const promise = this.gatewaySvc.createResourceWithParams('/em/api/award/rs/:id/cancel', { id: grantId });
        return promise.query().$promise;
    }

    public getPerformanceRestrictedAwardsCancellations(grantId) {
        const promise = this.gatewaySvc.createResourceWithParams('/em/api/award/perfrs/:id/cancel', { id: grantId });
        return promise.query().$promise;
    }


    // Performance Cycle Segment
    public updateVestingSchedPromise(vestSchedObj, vestingSchedId) {
        const resource =
            this.gatewaySvc.createResourceWithParams('/em/api/award/vestingschedules/dateperformancefactor/:id', {id: vestingSchedId});
        return resource.update(vestSchedObj).$promise;
    }

    public deleteAwardCancellations(awardId, cancellationId) {
        const resource = this.gatewaySvc.createResourceWithParams('/em/api/award/rs/:id/cancel/:cancellationId', {
            id: awardId,
            cancellationId: cancellationId
        });
        return resource.delete().$promise;
    }

    public deletePerformanceAwardCancellations(awardId, cancellationId) {
        const resource = this.gatewaySvc.createResourceWithParams('/em/api/award/perfrs/:id/cancel/:cancellationId', {
            id: awardId,
            cancellationId: cancellationId
        });
        return resource.delete().$promise;
    }

    public deleteOptionCancellations(grantId, cancellationId) {
        const resource = this.gatewaySvc.createResourceWithParams('/em/api/award/options/:id/cancel/:cancellationId', {
            id: grantId,
            cancellationId: cancellationId
        });
        return resource.delete().$promise;
    }

    // set RE For Grants
    public setREForGrants(grantRetirementEligibility) {
        const setREForGrantsResource = this.gatewaySvc.createResource('/em/api/RetirementEligibility/rules/setGrantRetirementEligibility');
        return setREForGrantsResource.set(grantRetirementEligibility).$promise;
    }

    // Get RE For Grant
    public getCalculatedGrantREDate(grantRetirementEligibility) {
        const getCalculatedGrantREDateResource = this.gatewaySvc.createResource('/em/api/RetirementEligibility/rules/getCalculatedGrantREDate');
        return getCalculatedGrantREDateResource.set(grantRetirementEligibility).$promise;
    }
    public getVestingSchedules(vestingScheduleIds) {
        const apiResource = this.gatewaySvc.createResourceWithParams('/em/api/award/getvestingschedulesbyid', { vestingScheduleIds: vestingScheduleIds }, true);
        const vsPromise = apiResource.query().$promise;
        return vsPromise;
    }

    public getCreatedChildGrantNumbersPostTransfer(data) {
        const getCreatedChildGrantNumbersPostTransferResource = this.gatewaySvc.createResourceWithParams('/em/api/award/GetChildGrantNumbersPostTransfer');
        return getCreatedChildGrantNumbersPostTransferResource.set(data).$promise;
    }

    public getTransferGrants(awardId) {
        const transferGrantsResource = this.gatewaySvc.createResourceWithParams('/em/api/award/:id/transferGrants', { id: awardId });
        const transferGrantsPromise = transferGrantsResource.query().$promise;
        return transferGrantsPromise;
    }

    public getTransactionIdsForChild(awardId) {
        const transferGrantsResource = this.gatewaySvc.createResourceWithParams('/em/api/award/:id/transfergrants/transactionid', { id: awardId });
        const transferGrantsPromise = transferGrantsResource.query().$promise;
        return transferGrantsPromise;
    }

    public getTransferTransactionId() {
        const transferTransactionIdResource = this.gatewaySvc.createResource('/em/api/award/newtransfertransactionid');
        return transferTransactionIdResource.get().$promise;
    }

    public getDETransferVestingSchedules(awardIds) {
        const apiResource = this.gatewaySvc.createResourceWithParams('/em/api/award/gettransferdeuvestingschedulesbyid', { awardIds: awardIds }, true);
        const promise = apiResource.query().$promise;
        return promise;
    }

    public getLookUpCategoryValues(categoryId: number, searchText?: string, limit?: number) {
        var getLookUpCategoryValuesPromise = this.gatewaySvc.createResourceWithParams('/EM/api/lookup/category/:id', { id: categoryId });
        return getLookUpCategoryValuesPromise.query({ searchText: searchText, limit: limit }).$promise;
    }
}

(() => {
    angular.module('admin.grants').service('grantGateway', GrantGateway);
})();
