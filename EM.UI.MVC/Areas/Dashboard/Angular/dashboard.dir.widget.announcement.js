(function () {
    angular.module('dashboard').directive('widgetAnnouncement', dirFn);

    function dirFn() {
        var widgetTemplateLoc = "/em/Areas/Dashboard/Angular/dashboard.tmpl.widget.announcement.html";

        function controller($scope) {
            // bindings
            var vm = this;
            vm.messages = this.messages;
        }

        return {
            restrict: 'EA',
            scope:
            {
                messages : "="
            },
            controller: controller,
            controllerAs: 'vm',
            bindToController: true,
            templateUrl: widgetTemplateLoc
        }

    }


})();