(function () {
    'use strict';

    angular.module('admin.documentManagement').controller('adminDocumentLibraryController', ctrlFn);

    ctrlFn.$inject = ["$scope", "$localStorage", "$state","$q"];
    function ctrlFn($scope, $localStorage, $state,$q) {

        //setting currentcontext as below,  otherwise "SETTINGS.ACCOUNTING" context is always getting set.
        currentContext.set("ADMINISTRATION.DOCUMENTMANAGEMENT.DOCUMENTLIBRARY");

        var me = this;

        me.pageName = "Document Library";
        me.columnDefs = [
            { field: "documentCode", displayName: "DOCUMENT CODE", visible: true, enableColumnMenu: false },
            { field: "category.category", displayName: "CATEGORY", visible: true, enableColumnMenu: false },
            { field: "documentName", displayName: "DOCUMENT NAME", visible: true, enableColumnMenu: false },
            { field: "fileName", displayName: "FILE NAME", visible: true, enableColumnMenu: false },
            { field: "effectiveDate", displayName: "EFFECTIVE DATE", visible: true, enableColumnMenu: false, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: "linkedTo", displayName: "LINKED TO", visible: true, enableColumnMenu: false, maxWidth: 200, cellTemplate: '<div popover-class="comms-doc-linkedTo-popover" class="top-buffer5" uib-popover="{{grid.getCellValue(row, col)}}" popover-placement="auto left" popover-append-to-body="true" popover-trigger="mouseenter">{{grid.getCellValue(row, col) | removeHTMLTags | limitTo: 25 }}<span ng-if="grid.getCellValue(row, col).length > 48">&hellip;</span></div>' }, // html tag is 23 characters, 48 - 23 = 25
            { field: "lastModified", displayName: "LAST MODIFIED", visible: true, enableColumnMenu: false, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' }
        ];

        //TODO(Dheeraj): This is a placeholder. will be resolved in following stories
        me.getDocList = function () {
            return $q.resolve("1");
        };

        me.actionList = [
        ];

        var dataPromise = me.getDocList();
        me.datasourcePromise = dataPromise;
    }
})();