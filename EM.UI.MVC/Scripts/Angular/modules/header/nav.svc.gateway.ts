(function () {
    angular.module('nav').service('searchGatewaySvc', svcFn);

    svcFn.$inject = ["$resource", "gatewaySvc"];
    function svcFn($resource, gatewaySvc) {
        var vm = this;

        vm.getSearchRSPromise = function (text) {
            var searchResource = gatewaySvc.createResourceWithParams("/em/api/search/awards/rs", { searchText: text });
            return searchResource.query().$promise;
        }

        vm.getSearchOptionPromise = function (text) {
            var searchResource = gatewaySvc.createResourceWithParams("/em/api/search/awards/option", { searchText: text });
            return searchResource.query().$promise;
        }

        vm.getSearchEquityholderPromise = function (text) {
            var searchResource = gatewaySvc.createResourceWithParams("/em/api/search/equityholders", { searchText: text });
            return searchResource.query().$promise;
        }

        vm.getSearchReportPromise = function (text) {
            var searchResource = gatewaySvc.createResourceWithParams("/em/api/search/reports", { searchText: text });
            return searchResource.query().$promise;
        }

        vm.getSearchAnalyticsReportPromise = function (text) {
            var searchResource = gatewaySvc.createResourceWithParams("/em/api/search/analyticsreports", { searchText: text });
            return searchResource.query().$promise;
        }

        vm.getPendingExerciseApprovals = function () {
            var exerRsc = gatewaySvc.createResource('/em/api/transaction/exercise/approval');
            return exerRsc.query().$promise;
        }

        vm.changePassword = function (changePasswordDto) {
            var searchResource = gatewaySvc.createResourceWithParams("/em/api/account/password");
            return searchResource.update(changePasswordDto).$promise;
        }

    }
})();