(function () {
    'use strict';

    angular.module('admin.documentManagement').controller('adminDocumentLibraryController', ctrlFn);

    ctrlFn.$inject = ["$scope", "$localStorage", "$state"];
    function ctrlFn($scope, $localStorage, $state) {

        //setting currentcontext as below,  otherwise "SETTINGS.ACCOUNTING" context is always getting set.
        currentContext.set("ADMINISTRATION.DOCUMENTMANAGEMENT.DOCUMENTLIBRARY");

        var me = this;
    }
})();