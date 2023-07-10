(function () {
    angular.module('dashboard').directive('widgetEsppUploadStatus', dirFn);

    function dirFn() {
        var widgetTemplateLoc = "/em/Areas/Dashboard/Angular/dashboard.tmpl.widget.esppUploadStatus.html";
        var detailUrl = "/EM/Administration/Status/Index#/UploadStatus";

        function controller() {
            this.$onInit = () => {
                var vm = this;
                vm.isLoading = true;
                vm.data = [];

                vm.dataPromise = this.datasourcepromise;
                vm.dataPromise.then(function (result) {

                    result.data.forEach(function (item) {
                        item.url = detailUrl;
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
            };
            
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