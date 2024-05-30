(function() {
    angular.module('dashboard').directive('widgetText', dirFn);

    function dirFn() {
        var widgetTemplateLoc = "/em/Areas/Dashboard/Angular/dashboard.tmpl.widget.text.html";
        
        function controller() {
            this.$onInit = () => {
                // bindings
                var vm = this;
                vm.headerText = this.header;
                vm.templateName = this.templateName;
                vm.iconClass = this.iconClass;
                vm.messages = this.messages;
                vm.getTemplate = function () {
                    var templateLoc = "/em/Areas/Dashboard/Angular/dashboard.tmpl." + vm.templateName + ".html";
                    return templateLoc;
                }
            };
        }

        return {
            restrict: 'EA',
            scope:
            {
                // name to display on the top of the widget
                header: '@',
                // type of chart
                templateName: '@',
                iconClass: '@',
                messages: '='
            },
            controller: controller,
            controllerAs: 'vm',
            bindToController: true,
            templateUrl: widgetTemplateLoc
        }

    }


})();