(function () {
    'use strict';

    angular.module('admin.documentManagement').controller('adminDocumentPackagesController', ctrlFn);

    ctrlFn.$inject = ["$scope","$localStorage", "$state"];
    function ctrlFn( $scope, $localStorage, $state) {

        currentContext.set("ADMINISTRATION.DOCUMENTMANAGEMENT.DOCUMENTPACKAGES");

        var me = this;
    }
})();