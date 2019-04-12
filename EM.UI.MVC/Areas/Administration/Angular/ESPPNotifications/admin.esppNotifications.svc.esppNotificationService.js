(function() {
    angular.module('admin.esppNotifications').service('esppNotificationSvc', svcFn);

    svcFn.$inject = ["esppNotificationGatewaySvc"];
    function svcFn(esppNotificationGatewaySvc) {
        var vm = this;

        vm.getProfile = function () {
            var profilePromise = esppNotificationGatewaySvc.getProfilePromise();
            return profilePromise;
        }

        vm.updateProfile = function (data) {
            var updatePromise = esppNotificationGatewaySvc.updateProfilePromise(data);
            return updatePromise;
        }

        vm.getAdministration = function () {
            var administrationPromise = esppNotificationGatewaySvc.getAdministrationPromise();
            return administrationPromise;
        }

        vm.getNotificationOptions = function () {
            var optionsPromise = esppNotificationGatewaySvc.getNotificationOptionsPromise();
            return optionsPromise;
        }
        
        vm.updateNotification = function (data) {
            var updatePromise = esppNotificationGatewaySvc.updateNotificationPromise(data);
            return updatePromise;
        }

        vm.deleteNotification = function(id) {
            var deletePromise = esppNotificationGatewaySvc.deleteNotificationPromise(id);
            return deletePromise;
        }

        vm.getHistory = function (pageSize, pageNum, filters, sort) {
            var historyPromise = esppNotificationGatewaySvc.getHistoryPromise(pageSize, pageNum, filters, sort);
            return historyPromise;
        }
        
    }

})();