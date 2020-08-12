(function() {

    angular.module("admin.status").controller("statusPreclearanceController", headerControlFunction);

    headerControlFunction.$inject = ["$scope", "statusGateway", "uiAlertsService", "$q", "$state", "$localStorage"];
    function headerControlFunction($scope, statusGateway, uiAlertsService, $q, $state, $localStorage) {
        var me = this;
        me.gateway = statusGateway;
        me.spinner = {
            active: true
        };
        // name of the page to be passed into the list page directive
        me.pageName = "Exercise Approvals";

        me.actionList = [
        ];

        $scope.selectedEvents = [];

        me.columnDefs = [
        ];
    }
})();
