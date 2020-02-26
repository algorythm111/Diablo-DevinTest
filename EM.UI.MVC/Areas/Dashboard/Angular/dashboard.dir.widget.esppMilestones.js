"use strict";
(function () {
    angular.module('dashboard').directive('widgetEsppMilestones', dirFn);
    function dirFn() {
        var widgetTemplateLoc = "/em/Areas/Dashboard/Angular/dashboard.tmpl.widget.esppMilestones.html";
        var OPUrl = "/em/Administration/ESPPOfferingPeriods/Detail/";
        function controller() {
            // bindings
            var vm = this;
            vm.isLoading = true;
            vm.data = [];
            vm.dataPromise = this.datasourcepromise;
            vm.dataPromise.then(function (result) {
                result.data.forEach(function (item) {
                    var d = new Date(item.milestoneDate);
                    item.day = d.getDate();
                    item.month = moment(d).format("MMM");
                    if (item.category == 'O')
                        item.url = OPUrl + item.offeringPeriodId + "#/Profile";
                    else if (item.category == 'P')
                        item.url = OPUrl + item.offeringPeriodId + "#/PurchasePeriods/" + item.ppepId + "/Profile";
                    else if (item.category == "E")
                        item.url = OPUrl + item.offeringPeriodId + "#/EnrollmentPeriods";
                });
                vm.data = result.data;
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
//# sourceMappingURL=dashboard.dir.widget.esppMilestones.js.map