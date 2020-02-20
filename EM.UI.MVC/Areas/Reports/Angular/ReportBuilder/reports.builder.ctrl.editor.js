(function () {

    angular.module("reports.builder").controller("reportBuilderEditorController", ctrlFn);

    ctrlFn.$inject = [];
    function ctrlFn() {
        var vm = this;


        
        //region ActionList

        vm.actionList = [
            {
                displayName: "Create Participant Report"
            },
            {
                displayName: "Create Grants Report"
            }
        ];

        //endregion ActionList

    }

})();
