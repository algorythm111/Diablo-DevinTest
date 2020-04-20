(function () {
    'use strict';

    angular.module('admin.documentManagement').controller('adminDocumentLibraryController', ctrlFn);

    ctrlFn.$inject = ["$scope", "$localStorage", "$state"];
    function ctrlFn($scope, $localStorage, $state) {

        currentContext.set("ADMINISTRATION.DOCUMENTMANAGEMENT.DOCUMENTLIBRARY");

        var me = this;
    }
})();