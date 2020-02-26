"use strict";
(function () {
    angular.module('dashboard').directive('widgetShareBalance', dirFn);
    dirFn.$inject = ["dashboardSvc"];
    function dirFn(dashboardSvc) {
        var widgetTemplateLoc = "/em/Areas/Dashboard/Angular/dashboard.tmpl.widget.shareBalance.html";
        var basePlanUrl = "/em/Settings/Plan/Detail/";
        function controller() {
            // bindings
            var vm = this;
            vm.dashboardService = dashboardSvc;
            vm.isLoading = true;
            vm.data = [];
            vm.dataPromise = this.datasourcepromise;
            vm.dataPromise.then(function (result) {
                result.forEach(function (item) {
                    item.url = basePlanUrl + item.id;
                });
                vm.data = result;
            });
            vm.dataPromise.catch(function (err) {
                vm.isLoading = false;
                console.log("Encountered a problem getting data:" + JSON.stringify(err));
            });
            vm.dataPromise.finally(function () {
                vm.isLoading = false;
            });
        }
        return {
            restrict: 'EA',
            scope: {
                // array of data that will be displayed in the grid
                datasourcepromise: '=datasourcepromise'
            },
            controller: controller,
            controllerAs: 'vm',
            bindToController: true,
            templateUrl: widgetTemplateLoc
        };
    }
})();
//# sourceMappingURL=dashboard.dir.widget.shareBalance.js.map