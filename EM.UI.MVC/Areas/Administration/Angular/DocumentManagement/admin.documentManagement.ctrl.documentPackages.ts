namespace admin.documentManagement {
    (function () {
        'use strict';

        angular.module('admin.documentManagement').controller('adminDocumentPackagesController', [
            "$scope",
            "$state", ($scope, $state) => new DocumentPackagesController($scope, $state)]);

        interface IDocumentPackagesControllerScope extends ng.IScope {

        }

        class DocumentPackagesController implements ng.IController {

            constructor(private $scope: IDocumentPackagesControllerScope,
                $state: any) {
                currentContext.set("ADMINISTRATION.DOCUMENTMANAGEMENT.DOCUMENTPACKAGES");
            }
        }
    })();
}