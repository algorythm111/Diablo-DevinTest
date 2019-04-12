(function() {
    angular.module('admin.esppNotifications').service('esppNotificationGatewaySvc', svcFn);

    svcFn.$inject = ["$resource", "gatewaySvc", "$q"];
    function svcFn($resource, gatewaySvc, $q) {
        var vm = this;
        
        vm.getProfilePromise = function () {
            var resource = gatewaySvc.createResourceWithParams('/em/api/espp/notifications/profile');
            return resource.query().$promise;
        }

        vm.updateProfilePromise = function (data) {
            var resource = gatewaySvc.createResourceWithParams('/em/api/espp/notifications/profile/save/:id', { id: data.notificationPreferenceId });
            return resource.update(data).$promise;
        }

        vm.getAdministrationPromise = function () {
            var resource = gatewaySvc.createResourceWithParams('/em/api/espp/notifications/administration/list');
            return resource.query().$promise;
        }

        vm.getNotificationOptionsPromise = function () {
            var resource = gatewaySvc.createResourceWithParams('/em/api/espp/notifications/administration/notification/options');
            return resource.query().$promise;
        }

        vm.updateNotificationPromise = function (data) {
            var resource = gatewaySvc.createResourceWithParams('/em/api/espp/notifications/administration/notification/save/:id', { id: data.id });
            return resource.update(data).$promise;
        }

        vm.deleteNotificationPromise = function (id) {
            var resource = gatewaySvc.createResourceWithParams('/em/api/espp/notifications/administration/notification/delete/:id', { id: id });
            return resource.delete().$promise;
        }

        vm.getHistoryPromise = function (pageSize, pageNum, filters, sort) {
            var resource = gatewaySvc.createResourceWithParams('/em/api/espp/notifications/history/list', { page: pageNum, pageSize: pageSize, filters: filters, sort: sort });
            var promise = resource.query().$promise;
            return promise;
        }

    }

})();