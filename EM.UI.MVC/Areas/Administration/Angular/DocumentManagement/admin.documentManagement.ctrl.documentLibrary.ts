namespace admin.documentManagement {
    (function () {
        'use strict';

        angular.module('admin.documentManagement').controller('adminDocumentLibraryController', [
            "$scope",
            "$state", ($scope, $state) => new DocumentLibraryController($scope, $state)]);

        interface IDocumentLibraryControllerScope extends ng.IScope {

        }

        class DocumentLibraryController implements ng.IController {

            constructor(private $scope: IDocumentLibraryControllerScope,
                $state: any) {
                currentContext.set("ADMINISTRATION.DOCUMENTMANAGEMENT.DOCUMENTLIBRARY");
            }
        }

    })();
}