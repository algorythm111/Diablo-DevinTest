(function () {
    angular.module('dashboard').directive('widgetAnnouncement', dirFn);

    function dirFn() {
        var widgetTemplateLoc = "/em/Areas/Dashboard/Angular/dashboard.tmpl.widget.announcement.html";

        function controller($scope) {
            
            this.$onInit = () : void => {
                // this.messages = this.messages;
                this.widgetImageAnn = this.image;
                this.widgetImageAnnBaml = this.image;
            };
            
            // bindings
            var vm = this;
            
            if (!vm.widgetImageAnn) {
                vm.widgetImageAnn = "../Content/Certent/vector_409_11_64.png";
            } else {
                vm.widgetImageAnn = "data:image/png;base64," + vm.widgetImageAnn;
            }

            if (!vm.widgetImageAnnBaml) {
                vm.widgetImageAnnBaml = "../Content/assets/baml/core_icon.png";
            } else {
                vm.widgetImageAnnBaml = "data:image/png;base64," + vm.widgetImageAnnBaml;
            }
        }

        return {
            restrict: 'EA',
            scope:
            {
                messages: "=",
                image: "="
            },
            controller: controller,
            controllerAs: 'vm',
            bindToController: true,
            templateUrl: widgetTemplateLoc
        }

    }


})();