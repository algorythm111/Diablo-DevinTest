(function () {
    angular.module("admin.esppDispositions").service("adminEsppDispositionsGateway", svcFn);

    svcFn.$inject = ["gatewaySvc", "$q"];

    function svcFn(gatewaySvc, $q) {
        var me = this;
       
        me.getEsppDispositionsPromise = function (pageSize, pageNum, filters, sort) {
            var resource = gatewaySvc.createResourceWithParams("/em/api/espp/dispositions", { page: pageNum, pageSize: pageSize, filters: filters, sort: sort });
            return resource.query().$promise;
        }

        me.getDispositionDetailPromise = function (id) {
            var resource = gatewaySvc
                .createResourceWithParams("/em/api/espp/dispositions/:dispositionId", { dispositionId: id });
            return resource.query().$promise;
        }

        me.getparticipantsPromise = function (searchTerm) {
            var filters = {};
            filters["searchEquityholder"] = [searchTerm];
            var participantResource = gatewaySvc
                .createResourceWithParams('/EM/api/esppParticipantsForDisp',
                    {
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


        me.getParticipant = function (equityHolderId) {
            var asOfDate = new Date();
            var parsedDate = asOfDate.toJSON().slice(0, 10);
            var getParticipantResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id', { id: equityHolderId, asOfDate: parsedDate }, false);
            return getParticipantResource.query().$promise;
        }


        me.createDisposition = function (disposition) {
            var createEsppDisposition = gatewaySvc.createResource('/em/api/espp/dispositions');
            return createEsppDisposition.set(disposition).$promise;
        }

        me.ExportAllDispositions = function (responseAsByteArray) {
            var resource = gatewaySvc
                .createResourceWithParams("/em/api/espp/dispositions/exportalldispositions",
                { }, null, false, responseAsByteArray);
            return resource.set().$promise;
        }

        me.updateDisposition = function (disposition, dispositionId) {
            var updateEsppDispositionResource =
                gatewaySvc.createResourceWithParams('/em/api/espp/dispositions/:dispositionId', { dispositionId: dispositionId }, false);
            return updateEsppDispositionResource.update(disposition).$promise;
        }

        me.getDispositionLotsPromise = function (eqhId, dispositionDt, dispositionId) {
            var resource = gatewaySvc
                .createResourceWithParams("/em/api/espp/dispositionLots", { eqhId: eqhId, dispositionDt: dispositionDt, dispositionId: dispositionId });
            var deferredValue = $q.defer();
            var actualPromise = resource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise; //return resource.query().$promise;
        }

        me.deleteDisposition = function (dispositionId) {
            var deleteEsppDispositionResource =
                gatewaySvc.createResourceWithParams('/em/api/espp/dispositions/:dispositionId', { dispositionId: dispositionId }, false);
            return deleteEsppDispositionResource.delete().$promise;
        }
    }
})();