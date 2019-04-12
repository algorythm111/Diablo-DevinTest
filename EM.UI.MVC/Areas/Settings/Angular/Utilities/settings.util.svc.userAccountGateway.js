(function () {
    angular.module("settings.util")
    .service("userAccountGatewaySvc", svcFn);

    svcFn.$inject = ["$resource", "gatewaySvc", "$q"];
    function svcFn($resource, gatewaySvc, $q) {
        var me = this;

        //get user account details - gateway
        me.getuserAccountDetailListPromise = function (pageSize, pageNum, filters, sort) {
            var userAccountListResource = gatewaySvc.createResourceWithParams('/em/api/useraccounts', { pageSize: pageSize, page: pageNum, filters: filters, sort: sort });
            var deferredValue = $q.defer();
            var promise = userAccountListResource.query().$promise;
            promise.then(function (result) {
                deferredValue.resolve(result); // not using .data as we want the metadata
            });
            return deferredValue.promise;
        };

        //update user account details - gateway
        me.updateUserAccountPromise = function (dto) {
            var promise = gatewaySvc.createResource('/em/api/useraccounts');
            return promise.set(dto).$promise;
        }

        //update user account details - gateway
        me.resetUserAccountPasswordPromise = function (dto) {
            var promise = gatewaySvc.createResource('/em/api/useraccounts/reset');
            return promise.set(dto).$promise;
        }

        //get user accounts options - gateway
        me.getOptions = function () {
            var getOptionsResource = gatewaySvc.createResource('/EM/api/useraccounts/options');
            return getOptionsResource.query().$promise;
            //var deferredValue = $q.defer();
            //var promise = getOptionsResource.query().$promise;
            //promise.then(function (result) {
            //    deferredValue.resolve(result); // not using .data as we want the metadata
            //});
            //return deferredValue.promise;
        }

        //send notification
        me.sendNotification = function(dto) {
            var promise = gatewaySvc.createResource('/em/api/useraccounts/notification');
            return promise.set(dto).$promise;
        }

    };

})();