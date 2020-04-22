(function () {
    'use strict';

    angular.module('admin.documentManagement').controller('adminDocumentPackageDetailController', ctrlFn);

    ctrlFn.$inject = ["$scope", "$localStorage", "$state"];
    function ctrlFn($scope, $localStorage, $state) {

        currentContext.set("ADMINISTRATION.DOCUMENTMANAGEMENT.DOCUMENTPACKAGES.DETAIL");

        var me = this;

        me.acceptedTypes = { types: [] };

        me.sortingLog = [];

        me.packageTypes = [
            { Id: "1", type: "Grant Acceptance Pacakge" },
            { Id: "2", type: "Exercise Acceptance Package" },
            { Id: "3", type: "Document Signature Pacakge" },
            { Id: "4", type: "Document Distribution Package" }
        ];

        me.filesList = [];

        me.files = [];

        me.deleteFile = function (file) {
            var index = me.filesList.indexOf(file);
            me.filesList.splice(index, 1);
        }

        me.sortableOptions = {
            update: function (e, ui) {
                var logEntry = me.filesList.map(function (i) {
                    return i.name;
                }).join(', ');
                me.sortingLog.push('Update: ' + logEntry);
            },
            stop: function (e, ui) {
                // this callback has the changed model
                var logEntry = me.filesList.map(function (i) {
                    return i.name;
                }).join(', ');
                me.sortingLog.push('Stop: ' + logEntry);
            }
        };

        $scope.$on('filesLoaded', function (event, values) {
            for (var i = 0; i < values.length; i++) {
                me.newFile = angular.copy(values[i]);
                me.filesList.push(me.newFile);
            }
            $scope.$apply();
        });


    }
})();