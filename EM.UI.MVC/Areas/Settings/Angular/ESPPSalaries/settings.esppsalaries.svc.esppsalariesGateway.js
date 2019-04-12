(function () {
    angular.module("settings.esppSalaries").service("settingsEsppSalariesGateway", svcFn);

    svcFn.$inject = ["gatewaySvc", "$q"];

    function svcFn(gatewaySvc, $q) {
        var me = this;

        me.getEsppSalariesListPromise = function (pageSize, pageNum,  filters, sort) {
            var resource = gatewaySvc.createResourceWithParams("/em/api/espp/salaries", { page: pageNum, pageSize: pageSize, filters: filters, sort: sort });
            return resource.query().$promise;
        }
        me.deleteEsppSalaryPromise = function (payrollDataId) {
            var resource = gatewaySvc.createResourceWithParams("/em/api/espp/salaries/:payrollDataId", { payrollDataId: payrollDataId });
            return resource.delete().$promise;
        }

        me.updateEsppSalaryPromise = function (salary,payrollDataId) {
            var resource = gatewaySvc.createResourceWithParams('/EM/api/espp/salaries/detail/:payrollDataId', { payrollDataId: payrollDataId });
            return resource.update(salary).$promise;
        }
        me.getEsppSalaryPromise = function (payrollDataId) {
            var resource = gatewaySvc.createResourceWithParams('/EM/api/espp/salaries/detail/:payrollDataId', { payrollDataId: payrollDataId });
            return resource.query().$promise;
        }

        me.createEsppSalaryPromise = function (salary) {
            var resource = gatewaySvc.createResource('/EM/api/espp/salaries/detail');
            return resource.set(salary).$promise;
        }

        me.getparticipantsPromise = function (searchTerm) {
            //var resource = gatewaySvc.createResourceWithParams('/em/api/espp/salariesparticipants', { ID: Id });
            //return resource.query().$promise;
            //var deferredValue = $q.defer();
            //var actualPromise = resource.query().$promise;
            //actualPromise.then(function (result) {
            //    deferredValue.resolve(result.data);
            //});
            //return deferredValue.promise;

           
            var participantResource = gatewaySvc
                .createResourceWithParams('/EM/api/espp/salariesparticipants',
                    {
                   //     asOfDate: new Date(),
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

    }
})();