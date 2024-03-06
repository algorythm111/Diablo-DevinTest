(function() {
    angular.module('dashboard').directive('widgetShareBalance', dirFn);

    dirFn.$inject = ["dashboardSvc"];

    function dirFn(dashboardSvc) {
        var widgetTemplateLoc = "/em/Areas/Dashboard/Angular/dashboard.tmpl.widget.shareBalance.html";
        var basePlanUrl = "/em/Settings/Plan/Detail/";

        function controller() { // bindings
            this.$onInit = () => {

                const vm = this;

                this.dashboardService = dashboardSvc;
                this.isLoading = true;
                this.data = [];

                this.dataPromise = this.datasourcepromise;
                this.dataPromise.then(function (result) {
                    result.forEach(function(item) {
                        item.url = basePlanUrl + item.id;
                    });
                    vm.data = result;
                });
                this.dataPromise.catch(function (err) {
                    vm.isLoading = false;
                    console.log("Encountered a problem getting data:" + JSON.stringify(err));
                });
                this.dataPromise.finally(function () {
                    vm.isLoading = false;
                });
            };

            //var vm = this;

            //vm.dashboardService = dashboardSvc;
            //vm.isLoading = true;
            //vm.data = [];

            //vm.dataPromise = this.datasourcepromise;
            //vm.dataPromise.then(function (result) {
                
            //    result.forEach(function(item) {
            //        item.url = basePlanUrl + item.id;
            //    });
            //    vm.data = result;
            //});
            //vm.dataPromise.catch(function (err) {
            //    vm.isLoading = false;
            //    console.log("Encountered a problem getting data:" + JSON.stringify(err));
            //});
            //vm.dataPromise.finally(function () {
            //    vm.isLoading = false;
            //});
            
        }

        return {
            restrict: 'EA',
            scope:
            {
                // array of data that will be displayed in the grid
                datasourcepromise: '=datasourcepromise'
            },
            controller: controller,
            controllerAs: 'vm',
            bindToController: true,
            templateUrl: widgetTemplateLoc
        }

    }


})();


























// declare var dundas: any;

// (function() {
//     angular.module('dashboard').directive('widgetShareBalance', ['dashboardSvc', '$window', function(dashboardSvc, $window) {
//         return {
//             restrict: 'E',
//             link: function(scope, element, attrs) {
//                 // Assuming the Dundas BI embedding script is loaded
                
//                 var dundasBIUrl = 'https://emdevfea1.certent.com/PocInstance/';
//                 var dashboardId = 'f8e66433-2081-470d-ada1-9f3e257943a8'; // dashboard ID
                
//                 document.addEventListener("DOMContentLoaded", function() {
//                     var parameters = []; 
//                     var embedOptions = {
//                         dundasBIUrl: dundasBIUrl,
//                         controllerType: dundas.embed.ControllerType.DASHBOARD,
//                         fileSystemId: dashboardId,
//                         viewOptions: dundas.embed.ViewOptions.VIEW_ONLY,
//                         parameterValues: parameters
//                     };
                    
//                     var dundasDashboard = dundas.embed.create(document.getElementById('dundasBIContainer'), embedOptions);
//                     dundasDashboard.load();
//                 });
//             }
//         };
//     }]);
// })();



