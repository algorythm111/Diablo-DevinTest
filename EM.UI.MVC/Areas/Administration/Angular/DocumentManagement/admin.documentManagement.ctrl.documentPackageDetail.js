(function () {
    'use strict';

    angular.module('admin.documentManagement').controller('adminDocumentPackageDetailController', ctrlFn);

    ctrlFn.$inject = ["$scope", "$localStorage", "$state"];
    function ctrlFn($scope, $localStorage, $state) {

        currentContext.set("ADMINISTRATION.DOCUMENTMANAGEMENT.DOCUMENTPACKAGES.DETAIL");

        var me = this;

        $scope.document = { name: "", file: null, mergeTypeDocument: false };

        me.acceptedTypes = { types: [] };

        $scope.items = [];
        $scope.items.push({ name: "One", file: null });
        $scope.items.push({ name: "Two", file: null });
        $scope.items.push({ name: "Three", file: null });

        $scope.sortingLog = [];

        $scope.packageTypes = [
            { Id: "1", type: "Grant Acceptance Pacakge" },
            { Id: "2", type: "Exercise Acceptance Package" },
            { Id: "3", type: "Document Signature Pacakge" },
            { Id: "4", type: "Document Distribution Package" }
        ];


        $scope.sortableOptions = {
            update: function (e, ui) {
                var logEntry = $scope.items.map(function (i) {
                    return i.name;
                }).join(', ');
                $scope.sortingLog.push('Update: ' + logEntry);
            },
            stop: function (e, ui) {
                // this callback has the changed model
                var logEntry = $scope.items.map(function (i) {
                    return i.name;
                }).join(', ');
                $scope.sortingLog.push('Stop: ' + logEntry);
            }
        };


    }
})();